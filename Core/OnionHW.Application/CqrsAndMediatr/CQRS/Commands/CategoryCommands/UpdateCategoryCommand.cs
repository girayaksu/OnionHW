using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.CategoryCommands
{
    public class UpdateCategoryCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Kategori adÄ± zorunludur")]
        [StringLength(100, ErrorMessage = "Kategori adÄ± en fazla 100 karakter olabilir")]
        public string CategoryName { get; set; }
        [StringLength(500, ErrorMessage = "AÃ§Ä±klama en fazla 500 karakter olabilir")]
        public string Description { get; set; }
    }
}