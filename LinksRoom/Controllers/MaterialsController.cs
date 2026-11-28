using LinksRoom.Interfaces;
using LinksRoom.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;

namespace LinksRoom.Controllers
{
    [Route("api/[controller]")]
    public class MaterialsController : Controller
    {
        private readonly LinksRoomContext _context;
        private readonly IFileStorage _fileStorage;


        public MaterialsController(LinksRoomContext context, UserManager<User> userManager, IFileStorage fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        [HttpGet]
        public async Task<ActionResult<List<Material>>> Get()
        {
            var materials = _context.Materials.ToList();
            return materials;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Material>> Get(int id)
        {
            var material = _context.Materials.First(x => x.Id == id);
            return material;
        }


        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            var material = _context.Materials.First(x => x.Id == id);
            if (material.NormalMap != "") await _fileStorage.Delete(material.NormalMap);
            if (material.RoughnessMap != "") await _fileStorage.Delete(material.RoughnessMap);
            if (material.ColorMap != "") await _fileStorage.Delete(material.ColorMap);
            _context.Materials.Remove(material);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {

            }
        }

        [HttpGet]
        [Route("GetByUser")]
        public async Task<ActionResult<List<Material>>> GetByUser()
        {
            if (User.Identity.IsAuthenticated == false) throw new Exception();
            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);
            var materials = _context.Materials.Where(x => x.UserId == user.Id).ToList();
            return materials;
        }

        private async Task<string> postTexture(IFormFile? file)
        {
            if (file == null) return "";
            long milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
            string name = "Sn" + milliseconds.ToString() + ".jpg";
            await _fileStorage.Upload(file, name);
            return name;
        }
        private bool isUniqueName(MaterialInput material)
        {
            Material? m = _context.Materials.FirstOrDefault(x => x.Name == material.Name);
            if (m == null) return true;
            if (m.Id == material.Id) return true;
            return false;
        }

        [HttpPost]
        public async Task<String> Post([FromForm] MaterialInput material)
        {

            if (!ModelState.IsValid) return "Некоректні дані";
            if (User.Identity.IsAuthenticated == false) return "Ви не увійшли";
            var user = _context.Users.FirstOrDefault(x => x.UserName == User.Identity.Name);
            if (!isUniqueName(material)) return "Дане ім'я вже використовується :(";
            try
            {
                
                string colorMap = await postTexture(material.ColorMap);
                string normalMap = await postTexture(material.NormalMap);
                string roughnessMap = await postTexture(material.NormalMap);
                _context.Materials.Add(new Material { Name = material.Name, ColorMap = colorMap, NormalMap = normalMap, RoughnessMap = roughnessMap, User = user });
            }
            catch (Exception ex)
            {
                return "Не вдалось завантажити файли";
            }

            try
            {
                int a = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return "Виникла помилка";
            }
            return "Успіх.";
        }
         
        [HttpPut("{id}")]
        public async Task<String> Put([FromForm] MaterialInput material, int id)
        {
            if (!ModelState.IsValid) return "Некоректні дані";
            if (User.Identity.IsAuthenticated == false) return "Ви не увійшли";
            try
            {
                string colorMap = await postTexture(material.ColorMap);
                string normalMap = await postTexture(material.NormalMap);
                string roughnessMap = await postTexture(material.NormalMap);
                var _material = _context.Materials.First(x => x.Id == id);
                if (colorMap != "") await _fileStorage.Delete(_material.ColorMap.ToString());
                if (normalMap != "") await _fileStorage.Delete(_material.NormalMap.ToString());
                if (roughnessMap != "") await _fileStorage.Delete(_material.RoughnessMap.ToString());
                if (!isUniqueName(material)) return "Дане ім'я вже використовується :(";
                _material.Name = material.Name;
                if (colorMap != "") _material.ColorMap = colorMap;
                if (normalMap != "") _material.NormalMap = normalMap;
                if (roughnessMap != "") _material.RoughnessMap = roughnessMap;
            }
            catch (Exception ex)
            {
                return "Не вдалось завантажити файли";
            }

            try
            {
                int a = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return "Виникла помилка";
            }
            return "Успіх.";
        }


    }
}