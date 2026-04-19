using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InvoiceApp.Domain.Enums;

namespace InvoiceApp.Application.Models;

public class Invoice
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [MaxLength(6)]
    public required string InvoiceCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime PaymentDueDate { get; set; }
    public int PaymentTermsDays { get; set; }
    public decimal Total { get; set; }
    public InvoiceStatus Status { get; set; }
    // Sender
    public SenderAddress? SenderAddress { get; set; } 
    // Client
    public ClientAddress? ClientAddress { get; set; }
    [MaxLength(50)]
    public string? Description { get; set; }
    public ICollection<InvoiceItem>? InvoiceItems { get; set; }
}