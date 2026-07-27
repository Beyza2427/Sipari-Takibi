using System;
using System.Collections.Generic;

namespace SiparisTakibi.Models;

public partial class Musteri
{
    public int MusteriId { get; set; }

    public string MusteriKodu { get; set; } = null!;

    public string MusteriAdi { get; set; } = null!;

    public string? Telefon { get; set; }

    public decimal ToplamBakiye { get; set; }

    public virtual ICollection<Sipari> Siparis { get; set; } = new List<Sipari>();
}
