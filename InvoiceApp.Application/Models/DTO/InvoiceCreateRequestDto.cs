using System.ComponentModel.DataAnnotations;
using InvoiceApp.Domain.Enums;

namespace InvoiceApp.Application.Models.DTO;

public class InvoiceCreateRequestDto: IInvoiceRequest
{
    [Required]
    public required DateTime PaymentDueDate { get; set; }
    [Required]
    public required int PaymentTermsDays { get; set; }
    [Required]
    public required InvoiceStatus Status { get; set; }
    // Sender
    [Required]
    public required SenderAddress? SenderAddress { get; set; } 
    // Client
    [Required]
    public required ClientAddress? ClientAddress { get; set; }
    [MaxLength(50)]
    [Required]
    public required string? Description { get; set; }
    [Required]
    public required ICollection<InvoiceItemCreateDto>? InvoiceItems { get; set; }
}