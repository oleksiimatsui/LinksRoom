using System;
using System.Collections.Generic;

namespace LinksRoom.Models;

public partial class Image
{
    public int Id { get; set; }
    public string File { get; set; }
    public int RoomId { get; set; }
    public Room? Room { get; set; }
}
