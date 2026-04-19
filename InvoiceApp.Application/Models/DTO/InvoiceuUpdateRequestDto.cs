using InvoiceApp.Application.Models;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceUpdateRequestDto
{
    public int PaymentTermsDays { get; set; }
    public InvoiceApp.Domain.Enums.InvoiceStatus Status { get; set; }
    public SenderAddress? SenderAddress { get; set; }
    public ClientAddress? ClientAddress { get; set; }
    public string? Description { get; set; }
    public ICollection<InvoiceItemCreateDto>? InvoiceItems { get; set; }
}