using System.ComponentModel.DataAnnotations;
using InvoiceApp.Domain.Enums;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceDto
{
    public Guid Id { get; set; }
    public required string InvoiceCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime PaymentDueDate { get; set; }
    public int PaymentTermsDays { get; set; }
    public decimal Total { get; set; }
    public InvoiceStatus Status { get; set; }
    public SenderAddress? SenderAddress { get; set; } 
    public ClientAddress? ClientAddress { get; set; }
    public string? Description { get; set; }
    public ICollection<InvoiceItemDto>? InvoiceItems { get; set; }
}