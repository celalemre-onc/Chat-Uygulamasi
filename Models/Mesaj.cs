namespace Proje_455.Models
{
    public class Mesaj
    {
        public int Id { get; set; }

        public int GonderenId { get; set; }
        public Kullanici Gonderen { get; set; } = null!;

        public int AliciId { get; set; }
        public Kullanici Alici { get; set; } = null!;

        public string Icerik { get; set; } = string.Empty;

        public DateTime GonderilmeTarihi { get; set; } = DateTime.Now;
        public string? Imza { get; set; }

        public bool OkunduMu { get; set; } = false;
    }
}
