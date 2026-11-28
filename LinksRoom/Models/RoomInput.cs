using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models;

public partial class RoomInput
{
    public int Id { get; set; }
    [Required(ErrorMessage ="Ім'я - обов'язкове")]
    public string Name { get; set; } = null!;
    [Required(ErrorMessage = "Посилання - обов'язкове")]
    [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "Посилання кімнати містить неприпустимі символи")]
    public string Link { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<Exit>? Exits { get; set; }
    public List<ImageInput>? Images { get; set; }
    public string? UserId { get; set; }
    public int? WallsId { get; set; }
    public int? FloorId { get; set; }
}
