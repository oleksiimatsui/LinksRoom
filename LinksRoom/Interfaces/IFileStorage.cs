namespace LinksRoom.Interfaces
{
    public interface IFileStorage
    {
        public Task<bool> Upload(string image, string fileName);
        public Task<bool> Upload(IFormFile image, string fileName);
        public Task<bool> Delete(string fileName);
        public Task<string> Get(string fileName);
    }
}