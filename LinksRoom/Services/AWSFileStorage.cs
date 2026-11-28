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
    public class AWSFileStorage : IFileStorage
    {
        private readonly AmazonS3Client _s3Client;
        private readonly string bucketName = "linksroom.images";
        private readonly string s3Url = "https://s3.eu-north-1.amazonaws.com/linksroom.images/";
        public AWSFileStorage(AmazonS3Client s3Client)
        {
            _s3Client = s3Client;
        }

        public async Task<bool> Upload(IFormFile image, string fileName)
        {
            try
            {
                var request = new PutObjectRequest()
                {
                    BucketName = bucketName,
                    Key = fileName,
                    InputStream = image.OpenReadStream()
                };
                request.Metadata.Add("Content-Type", image.ContentType);
                var a = await _s3Client.PutObjectAsync(request);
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
                using var stream = new MemoryStream(byteArray);
                string type = image.Substring(image.IndexOf(":") + 1, image.IndexOf(";"));
                var request = new PutObjectRequest()
                {
                    BucketName = bucketName,
                    Key = fileName,
                    InputStream = stream
                };
                request.Metadata.Add("Content-Type", type);
                var a = await _s3Client.PutObjectAsync(request);
            }
            catch(Exception e)
            {
                throw new Exception("ouch");
            }
            return true;
        }

        public async Task<bool> Delete(string fileName)
        {
            try
            {
                await _s3Client.DeleteObjectAsync(bucketName, fileName);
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
                return s3Url + fileName;
                //var s3Object = await _s3Client.GetObjectAsync(bucketName, fileName);
                //byte[] b;
                //MemoryStream ms = new MemoryStream();
                //s3Object.ResponseStream.CopyTo(ms);
                //b = ms.ToArray();
                //var type = fileName.Substring(fileName.LastIndexOf('.') + 1);
                //var data = "data:image/" + type.ToLower() + ";base64," + Convert.ToBase64String(b);
                //return data;
            }
            catch (Exception e)
            {
                throw new Exception("ouch");
            }
            
        }
    }
}
