using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace InvoiceApp.Application.Models;

public class InvoiceItem
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [ForeignKey(nameof(Invoice))]
    public Guid InvoiceId { get; set; }
    [JsonIgnore]
    public Invoice? Invoice { get; set; }
    public string? Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Total {get; set;}

}