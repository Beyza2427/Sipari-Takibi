using System;
using System.Collections.Generic;

namespace SiparisTakibi.Models;

public partial class SiparisDetay
{
    public int SiparisDetayId { get; set; }

    public int SiparisId { get; set; }

    public int UrunId { get; set; }

    public string ParaBirimi { get; set; } = null!;

    public int Miktar { get; set; }

    public decimal Fiyat { get; set; }

    public virtual Sipari Siparis { get; set; } = null!;

    public virtual Urun Urun { get; set; } = null!;
}
