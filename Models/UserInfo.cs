using System.ComponentModel.DataAnnotations;

namespace MeetingApp.Models
{
    //UserInfo'daki property'lerle Apply kısmındaki formdaki elemanlarla ilişkilendiriyoruz.
    public class UserInfo()
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunlu")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Telefon alanı zorunlu")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Email alanı zorunlu")]
        [EmailAddress(ErrorMessage = "Hatalı email formatı lütfen @ işareti kullanarak deneyiniz.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Lütfen katılım durumunuzu belirtiniz.")]

        public bool WillAttend { get; set; }
    }
}