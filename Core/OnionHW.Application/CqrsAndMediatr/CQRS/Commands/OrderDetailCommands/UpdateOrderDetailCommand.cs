using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.OrderDetailCommands
{
    public class UpdateOrderDetailCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        [Required(ErrorMessage = "SipariÅŸ ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "SipariÅŸ ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int OrderId { get; set; }
        [Required(ErrorMessage = "ÃœrÃ¼n ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ÃœrÃ¼n ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int ProductId { get; set; }
    }
}