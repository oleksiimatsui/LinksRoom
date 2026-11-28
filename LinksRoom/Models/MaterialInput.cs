using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LinksRoom.Models;
public partial class MaterialInput
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public IFormFile? ColorMap { get; set; }
    public IFormFile? NormalMap { get; set; }
    public IFormFile? RoughnessMap { get; set; }
}
