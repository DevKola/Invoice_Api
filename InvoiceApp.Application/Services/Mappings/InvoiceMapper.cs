using InvoiceApp.Application.Models;
using InvoiceApp.Application.Models.DTO;

namespace InvoiceApp.Application.Services.Mappings;

public class InvoiceMapper
{
    private static InvoiceItem MapToInvoiceItem(InvoiceItemCreateDto item, Guid invoiceId)
    {
        var invoice = new InvoiceItem
        {
            Id = Guid.NewGuid(),
            InvoiceId = invoiceId,
            Name = item.Name,
            Quantity = item.Quantity,
            Price = item.Price,
        };
        invoice.Total = item.Quantity * item.Price;
        
        return invoice;
    } 
    
    public static Invoice MapToInvoice<T>(T request) where T: IInvoiceRequest
    {
        var invoiceId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var invoiceCode = GenerateInvoiceCode.GetCode();

        var items = request.InvoiceItems?
            .Select(item => MapToInvoiceItem(item, invoiceId))
            .ToList() ?? new List<InvoiceItem>();

        return new Invoice
        {
            Id = invoiceId,
            InvoiceCode = invoiceCode,
            CreatedAt = createdAt,
            PaymentTermsDays = request.PaymentTermsDays,
            PaymentDueDate = createdAt.AddDays(request.PaymentTermsDays),
            Total = items.Sum(i => i.Total),
            Status = request.Status,
            SenderAddress = request.SenderAddress is null
                ? null
                : new SenderAddress
                {
                    StreetAddress = request.SenderAddress.StreetAddress,
                    City = request.SenderAddress.City,
                    PostalCode = request.SenderAddress.PostalCode,
                    Country = request.SenderAddress.Country,
                },
            ClientAddress = request.ClientAddress is null
                ? null
                : new ClientAddress
                {
                    Name = request.ClientAddress.Name,
                    Email = request.ClientAddress.Email,
                    StreetAddress = request.ClientAddress.StreetAddress,
                    City = request.ClientAddress.City,
                    PostalCode = request.ClientAddress.PostalCode,
                    Country = request.ClientAddress.Country,
                },
            Description = request.Description,
            InvoiceItems = items,
        };

    }

    private static InvoiceItemDto MapToInvoiceItemDto(InvoiceItem item)
    {
        return new InvoiceItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Quantity = item.Quantity,
            Price = item.Price,
            Total = item.Total,
        };
    }

    public static InvoiceDto MapToInvoiceDto(Invoice invoice)
    {
        return new InvoiceDto
        {
            Id = invoice.Id,
            InvoiceCode = invoice.InvoiceCode,
            CreatedAt = invoice.CreatedAt,
            PaymentDueDate = invoice.PaymentDueDate,
            PaymentTermsDays = invoice.PaymentTermsDays,
            Total = invoice.Total,
            Status = invoice.Status,
            SenderAddress = invoice.SenderAddress,
            ClientAddress = invoice.ClientAddress,
            Description = invoice.Description,
            InvoiceItems = invoice.InvoiceItems?.Select(MapToInvoiceItemDto).ToList() ?? new List<InvoiceItemDto>(),
        };
    }

    public static List<InvoiceDto> MapToInvoiceDtos(IEnumerable<Invoice> invoices)
    {
        return invoices.Select(MapToInvoiceDto).ToList();
    }

    public static void ApplyUpdate(Invoice existingInvoice, InvoiceUpdateRequestDto updateRequest)
    {
        existingInvoice.PaymentTermsDays = updateRequest.PaymentTermsDays;
        existingInvoice.PaymentDueDate = existingInvoice.CreatedAt.AddDays(updateRequest.PaymentTermsDays);
        existingInvoice.Status = updateRequest.Status;
        existingInvoice.Description = updateRequest.Description;

        existingInvoice.SenderAddress = updateRequest.SenderAddress is null
            ? null
            : new SenderAddress
            {
                StreetAddress = updateRequest.SenderAddress.StreetAddress,
                City = updateRequest.SenderAddress.City,
                PostalCode = updateRequest.SenderAddress.PostalCode,
                Country = updateRequest.SenderAddress.Country,
            };

        existingInvoice.ClientAddress = updateRequest.ClientAddress is null
            ? null
            : new ClientAddress
            {
                Name = updateRequest.ClientAddress.Name,
                Email = updateRequest.ClientAddress.Email,
                StreetAddress = updateRequest.ClientAddress.StreetAddress,
                City = updateRequest.ClientAddress.City,
                PostalCode = updateRequest.ClientAddress.PostalCode,
                Country = updateRequest.ClientAddress.Country,
            };

        var updatedItems = updateRequest.InvoiceItems?
            .Select(item => MapToInvoiceItem(item, existingInvoice.Id))
            .ToList() ?? new List<InvoiceItem>();
        existingInvoice.InvoiceItems = updatedItems;
        existingInvoice.Total = updatedItems.Sum(i => i.Total);
    }
}