using LinksRoom.Interfaces;
using LinksRoom.Models;
using Microsoft.AspNetCore.Mvc;

namespace LinksRoom.Controllers
{
    [Route("api/[controller]")]
    public class ImagesController : Controller
    {

        private readonly IFileStorage _fileStorage;
        private readonly LinksRoomContext _context;

        public ImagesController(IFileStorage fileStorage, LinksRoomContext context)
            {
                _fileStorage = fileStorage;
                _context = context;
            }


        [HttpGet("{fileName}")]
        public async Task<ActionResult<ImageInput>> Get(string fileName)
        {
            string data_url = await _fileStorage.Get(fileName);
            int id = 0;
            try
            {
                id = _context.Images.First(x => x.File == fileName).Id;
            }
            catch
            {
                id = 0;
            }
            return new ImageInput{Id = id, Data_url = data_url};
        }
    }
}
