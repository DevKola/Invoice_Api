using System.ComponentModel.DataAnnotations;
using InvoiceApp.Domain.Enums;

namespace InvoiceApp.Application.Models.DTO;

public interface IInvoiceRequest
{
    public DateTime PaymentDueDate { get; set; }
    public int PaymentTermsDays { get; set; }
    public InvoiceStatus Status { get; set; }
    // Sender
    public SenderAddress? SenderAddress { get; set; } 
    // Client
    public ClientAddress? ClientAddress { get; set; }
    [MaxLength(50)]
    public string? Description { get; set; }
    public ICollection<InvoiceItemCreateDto>? InvoiceItems { get; set; }
}