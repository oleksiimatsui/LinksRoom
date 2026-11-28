using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using LinksRoom.Interfaces;
using System.Text.RegularExpressions;
using System;
using System.Threading.Tasks;
using Amazon.Runtime;
using System.Drawing;
using System.Drawing.Imaging;

namespace LinksRoom.Services
{
    public class ServerStorage : IFileStorage
    {
        private readonly IWebHostEnvironment _webhost;
        private readonly string folder = "/images/";
        private readonly string url = "/images/";
        public ServerStorage(IWebHostEnvironment webhost)
        {
            _webhost = webhost;
        }

        public async Task<bool> Upload(IFormFile image, string fileName)
        {
            try
            {
                using FileStream stream = new FileStream(Path.Combine(_webhost.WebRootPath + folder, fileName), FileMode.Create);
                await image.CopyToAsync(stream);
            }
            catch
            {
                throw new Exception("ouch");
            }
            return true;
        }
        public async Task<bool> Upload(string image, string fileName)
        {
           
            try
            {
                string base64Data = Regex.Match(image, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
                byte[] byteArray = Convert.FromBase64String(base64Data);
                using var imageStream = new MemoryStream(byteArray);
                string type = image.Substring(image.IndexOf(":") + 1, image.IndexOf(";"));
                using FileStream stream = new FileStream(Path.Combine(_webhost.WebRootPath + folder, fileName), FileMode.Create);
                await imageStream.CopyToAsync(stream);
            }
            catch(Exception e)
            {
                throw new Exception("ouch");
            }
            return true;
        }

        public async Task<bool> Delete(string fileName)
        {
            if (fileName == "") return false;
            try
            {
                System.IO.File.Delete(_webhost.WebRootPath + folder + fileName);
            }
            catch
            {
                throw new Exception();
            }
            return true;
        }

        public async Task<string> Get(string fileName)
        {
            try
            {
                return url + fileName;
            }
            catch (Exception e)
            {
                throw new Exception("ouch");
            }
            
        }
    }
}
