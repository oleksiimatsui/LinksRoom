using System;
using System.Collections.Generic;

namespace LinksRoom.Models;

public partial class Exit
{
    
    public int Id { get; set; }

    public string Link { get; set; }

    public string Name { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }
}
