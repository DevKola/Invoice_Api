using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceItemCreateDraftDto
{
    public string? Name { get; set; }
    public int Quantity { get; set; } = default;
    public decimal Price { get; set; } =  default;
}