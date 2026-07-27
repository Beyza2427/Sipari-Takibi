using System;
using System.Collections.Generic;

namespace SiparisTakibi.Models;

public partial class Urun
{
    public int UrunId { get; set; }

    public string UrunKodu { get; set; } = null!;

    public string UrunAdi { get; set; } = null!;

    public string? Marka { get; set; }

    public int Kalan { get; set; }

    public decimal Fiyat { get; set; }

    public virtual ICollection<SiparisDetay> SiparisDetays { get; set; } = new List<SiparisDetay>();
}
