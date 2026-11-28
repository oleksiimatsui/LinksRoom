using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models;

public partial class Room
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public Material? Walls { get; set; }
    public int? WallsId;
    public Material? Floor { get; set; }
    public int? FloorId;
    public string Link { get; set; } 
    public string Description { get; set; } 
    public List<Exit>? Exits { get; set; }
    public List<Image>? Images { get; set; }
    public User? User { get; set; }
    public string UserId { get; set; }
}
