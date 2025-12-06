using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.AppUserCommands
{
    public class CreateAppUserCommand : IRequest<int>
    {
        [Required(ErrorMessage = "KullanÄ±cÄ± adÄ± zorunludur")]
        [StringLength(50, ErrorMessage = "KullanÄ±cÄ± adÄ± en fazla 50 karakter olabilir")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Åifre zorunludur")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Åifre 6-100 karakter arasÄ±nda olmalÄ±dÄ±r")]
        public string Password { get; set; }
    }
}