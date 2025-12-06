using MediatR;
using System.ComponentModel.DataAnnotations;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Commands.ProductCommands
{
    public class UpdateProductCommand : IRequest
    {
        [Required(ErrorMessage = "ID zorunludur")]
        [Range(1, int.MaxValue, ErrorMessage = "ID 1'den bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public int Id { get; set; }
        [Required(ErrorMessage = "ÃœrÃ¼n adÄ± zorunludur")]
        [StringLength(200, ErrorMessage = "ÃœrÃ¼n adÄ± en fazla 200 karakter olabilir")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Birim fiyat zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Birim fiyat 0'dan bÃ¼yÃ¼k olmalÄ±dÄ±r")]
        public decimal UnitPrice { get; set; }
        public int? CategoryId { get; set; }
    }
}