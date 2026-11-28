using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LinksRoom.Models;
using Microsoft.AspNetCore.Identity;
using System.Net;
using UnidecodeSharpFork;
using System.Text.RegularExpressions;
using Azure.Storage.Blobs;
using LinksRoom.Interfaces;

namespace LinksRoom.Controllers
{
    [Route("api/[controller]")]
    public class RoomsController : Controller
    {
        private readonly LinksRoomContext _context;
        private readonly IFileStorage _fileStorage;

        public RoomsController(LinksRoomContext context, IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        [Route("Get")]
        [HttpGet]
        public async Task<ActionResult<Object>> Get()
        {
            if (User.Identity.IsAuthenticated == false) throw new Exception();
            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);
            var rooms = _context.Rooms.Where(x => x.UserId == user.Id).Include(x => x.Exits).Include(x => x.Images);
            return await rooms.ToListAsync();
        }

        [HttpGet("get/{id}")]
        public async Task<ActionResult<Object>> Get(int id)
        {
            Room room;
            try
            {
                room = _context.Rooms.Include(x => x.Exits).Include(x => x.Images).Include(x => x.Walls).Include(x => x.Floor).First(x => x.Id == id);
            }
            catch(Exception ex)
            {
                throw new Exception("");
            }
            return room;

        }

        [HttpGet("{link}")]
        public async Task<ActionResult<Object>> Get(string link)
        {
            var room = await _context.Rooms.Include(x => x.Exits).Include(x => x.Images).Include(x => x.Walls).Include(x => x.Floor).FirstOrDefaultAsync(x => x.Link == link);
            return room;
        }

        [Route("Post")]
        [HttpPost]
        public async Task<ActionResult<Object>> Post([FromBody] Room room)
        {
            if (User.Identity.IsAuthenticated == false) throw new Exception("Ви не увійшли");
            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);
            room.User = user;
            if (room.Description == null) room.Description = "";
            room.Link = room.Name.Unidecode();
            while (!isUnique(room))
            {
                room.Link = room.Link + "1";
            }
            room.Floor = _context.Materials.First();
            room.Walls = _context.Materials.First();
            _context.Rooms.Add(room);
            int a = await _context.SaveChangesAsync();
            return room;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<Object>> Delete(int id)
        {
            List<string> errors = new List<string>();
            if (User.Identity.IsAuthenticated == false) errors.Add("Ви не увійшли");
            var room = _context.Rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
            {
                errors.Add("Такої кімнати не існує");
            }
            foreach (var image in _context.Images.Where(x => x.RoomId == room.Id))
            {
                _fileStorage.Delete(image.File);
                _context.Images.Remove(image);
            }
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return errors;
        }

        private bool isUnique(Room room)
        {
            var r = _context.Rooms.FirstOrDefault(x => x.Link == room.Link && x.Id != room.Id);
            if (r == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private List<string> saveImages(RoomInput room)
        {
            List<string> errors = new List<string>();

            foreach (var image in room.Images)
            {
                if (image.Id > 0)
                {
                    Image _image = _context.Images.Where(e => e.Id == image.Id).First();
                    _image.Id = image.Id;
                }
                else   //якщо кімната нова
                {
                    try
                    {
                        long milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
                        string name = "Sn" + milliseconds.ToString() + ".jpg";
                        _fileStorage.Upload(image.Data_url, name);
                        _context.Images.Add(new Image { RoomId = room.Id, File = name });
                    }
                    catch
                    {
                        errors.Add("Не вдалось додати нові зображення");
                    }
                }
            }
            foreach (var image in _context.Images.Where(x => x.RoomId == room.Id))
            {
                if (imageDeleted(image, room))
                {
                    try
                    {
                        _fileStorage.Delete(image.File);
                        _context.Images.Remove(image);
                    }
                    catch
                    {
                        errors.Add("Не вдалось видалити деякі зображення");
                    }
                }
            }
            return errors;
        }
        private bool exitDeleted(Exit exit, RoomInput room)
        {
            foreach (Exit e in room.Exits)
            {
                if (e.Id == exit.Id)
                {
                    return false;
                }
            }
            return true;
        }

        private bool imageDeleted(Image image, RoomInput room)
        {
            foreach (ImageInput e in room.Images)
            {
                if (e.Id == image.Id)
                {
                   return false;
                }
            }
            return true;
        }

        private void saveExits(RoomInput room)
        {
            List<string> errors = new List<string>();

            foreach (var exit in room.Exits)
            {
                if (exit.Id > 0)
                {
                    Exit _exit = _context.Exits.Where(e => e.Id == exit.Id).FirstOrDefault();
                    _exit.Link = exit.Link;
                    _exit.Name = exit.Name;
                    _exit.Id = exit.Id;
                }
                else   //якщо кімната нова
                {
                    _context.Exits.Add(new Exit { RoomId = room.Id, Link = exit.Link, Name = exit.Name });
                }
            }
            foreach (var exit in _context.Exits.Where(x => x.RoomId == room.Id))
            {
                if (exitDeleted(exit, room))
                {
                    _context.Exits.Remove(exit);
                }
            }
        }
        private List<string> saveLink(RoomInput room)
        {
            List<string> errors = new List<string>();
            var _room = _context.Rooms.FirstOrDefault(x => x.Id == room.Id);
            _room.Link = room.Link;
            if (!isUnique(_room))
            {
                errors.Add("На жаль, це посилання кімнати вже зайнято");
            }
            return errors;
        }


        [Route("Put")]
        [HttpPut]
        public async Task<ActionResult<Object>> Put([FromBody] RoomInput room)
        {
            List<string> errors = new List<string>();
            
            if (ModelState.IsValid)
            {
                errors.AddRange(saveLink(room));
                if (errors.Count == 0)
                {
                    Room _room = _context.Rooms.Where(x => x.Id == room.Id).First();
                    _room.Name = room.Name;
                    _room.Description = room.Description;
                    _room.WallsId = room.WallsId;
                    _room.FloorId = room.FloorId;
                    saveExits(room);
                    errors.AddRange(saveImages(room));
                }
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch
                {
                    errors.Add("Не вийшло зберегти зміни");
                }
            }
            else
            {
                if (room == null)
                {
                    errors.Add("некоректний вхід");
                    return errors;
                }
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
            }

            return errors;
        }
    }
}
