using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceApp.Application.Models;

public class ClientAddress
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? StreetAddress { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
}