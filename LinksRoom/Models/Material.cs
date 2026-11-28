using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models;


public partial class Material
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string ColorMap { get; set; }
    public string NormalMap { get; set; }
    public string RoughnessMap { get; set; }
    public List<Room>? WallsRooms { get; set; }
    public List<Room>? FloorRooms { get; set; }
    public User? User { get; set; }
    public string? UserId { get; set; } = string.Empty;
}