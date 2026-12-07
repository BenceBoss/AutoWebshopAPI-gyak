using System;
using System.Collections.Generic;

namespace AutoWebshopAPI.Models;

public partial class Alkatresz
{
    public int AlkatreszId { get; set; }

    public string Cikkszam { get; set; } = null!;

    public string Nev { get; set; } = null!;

    public string Gyarto { get; set; } = null!;

    public int Ar { get; set; }

    public int KategoriaFk { get; set; }
}
