using System.ComponentModel.DataAnnotations;

namespace Proje_455.Models
{
    public enum Rol
    {
        Kullanici = 0,
        Admin = 1
    }
    public class Kullanici
    {
        public int Id { get; set; }

        [Required]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;

        public Rol Rol { get; set; } = Rol.Kullanici;
        public string? ProfilResmi { get; set; }
        public ICollection<Mesaj> GonderilenMesajlar { get; set; } = new List<Mesaj>();
        public ICollection<Mesaj> AlinanMesajlar { get; set; } = new List<Mesaj>();
    }
}
