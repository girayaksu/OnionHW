using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.CategoryCommands
{
    public class RemoveCategoryCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        public RemoveCategoryCommand(int id)
        {
            Id = id;
        }
    }
}