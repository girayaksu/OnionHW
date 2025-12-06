using MediatR;
using System.ComponentModel.DataAnnotations;

namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.AppUserProfileCommands
{
    public class CreateAppUserProfileCommand : IRequest<int>
    {
        [Required(ErrorMessage = "Ad zorunludur")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Soyad zorunludur")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Kullanıcı ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "Kullanıcı ID 1'den büyük olmalıdır")]
        public int AppUserId { get; set; }
    }
}
