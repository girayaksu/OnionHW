using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.OrderCommands
{
    public class RemoveOrderCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        public RemoveOrderCommand(int id)
        {
            Id = id;
        }
    }
}