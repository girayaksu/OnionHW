using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.AppUserProfileCommands
{
    public class UpdateAppUserProfileCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Ad zorunludur")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Soyad zorunludur")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "KullanÄ±cÄ± ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "KullanÄ±cÄ± ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int AppUserId { get; set; }
    }
}