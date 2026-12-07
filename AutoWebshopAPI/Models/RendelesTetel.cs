using System;
using System.Collections.Generic;

namespace AutoWebshopAPI.Models;

public partial class RendelesTetel
{
    public int TetelId { get; set; }

    public int RendelesFk { get; set; }

    public int AlkatreszFk { get; set; }

    public int Mennyiseg { get; set; }
}
