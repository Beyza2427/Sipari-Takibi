using System;
using System.Collections.Generic;

namespace SiparisTakibi.Models;

public partial class Sipari
{
    public int SiparisId { get; set; }

    public string Durumu { get; set; } = null!;

    public string IslemNo { get; set; } = null!;

    public DateTime IslemTarih { get; set; }

    public int MusteriId { get; set; }

    public string? SiparisAdresi { get; set; }

    public string? Aciklama { get; set; }

    public string ParaBirimi { get; set; } = null!;

    public decimal Tutar { get; set; }

    public virtual Musteri Musteri { get; set; } = null!;

    public virtual ICollection<SiparisDetay> SiparisDetays { get; set; } = new List<SiparisDetay>();
}
