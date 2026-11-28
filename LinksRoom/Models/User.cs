using Microsoft.AspNetCore.Identity;

namespace LinksRoom.Models;
public class User : IdentityUser
{
    public List<Room> Rooms { get; set; }
    public List<Material> Materials { get; set; }

}
