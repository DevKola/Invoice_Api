using System.ComponentModel.DataAnnotations;
using InvoiceApp.Domain.Enums;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceCreateDraftRequestDto:  IInvoiceRequest
{
    public DateTime PaymentDueDate { get; set; } = DateTime.Today;
    public int PaymentTermsDays { get; set; } = default;
    public InvoiceStatus Status { get; set; }
    // Sender
    public SenderAddress? SenderAddress { get; set; } 
    // Client
    public ClientAddress? ClientAddress { get; set; }
    [MaxLength(50)]
    public string? Description { get; set; }
    public ICollection<InvoiceItemCreateDto>? InvoiceItems { get; set; }
}