using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceItemCreateDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public int Quantity { get; set; }
    [Required]
    public decimal Price { get; set; }
}