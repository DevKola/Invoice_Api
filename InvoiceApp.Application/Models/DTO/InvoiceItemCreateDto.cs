using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceItemCreateDto
{
    public string? Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
