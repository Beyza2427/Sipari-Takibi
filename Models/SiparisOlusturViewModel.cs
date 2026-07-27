namespace SiparisTakibi.Models
{
    public class SiparisOlusturViewModel
    {
        public int MusteriId { get; set; }
        public List<SiparisKalemViewModel> Kalemler { get; set; } = new List<SiparisKalemViewModel>();
    }

    public class SiparisKalemViewModel
    {
        public int UrunId { get; set; }
        public int Adet { get; set; }
    }
}