using Api.Data;
using InvoiceApp.Application.Models;
using InvoiceApp.Application.Models.DTO;
using InvoiceApp.Application.Services.Mappings;
using InvoiceApp.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[Route("api/invoices")]
[ApiController]
public class InvoiceController(ApplicationDbContext db) : ControllerBase
{
    private readonly ApplicationDbContext _db = db;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<InvoiceDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<ApiResponse<IEnumerable<InvoiceDto>>>> GetInvoices()
    {
        try
        {
            var invoices = await _db.Invoices
                .Include(i => i.InvoiceItems)
                .ToListAsync();

            var invoicesResponse = ApiResponse<IEnumerable<InvoiceDto>>.Ok("Invoices retrieved successfully",
                InvoiceMapper.MapToInvoiceDtos(invoices));

            return Ok(invoicesResponse);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while retrieving the invoices", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<ApiResponse<InvoiceDto>>> GetInvoiceById(Guid? id)
    {
        try
        {
            if (id == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request"));
            }

            var invoice = await _db.Invoices
                .Include(i => i.InvoiceItems)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null)
            {
                return NotFound(ApiResponse<object>.NotFound("Invoice not found"));
            }

            var response = ApiResponse<InvoiceDto>.Ok("Invoice retrieved successfully",
                InvoiceMapper.MapToInvoiceDto(invoice));

            return Ok(response);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while retrieving the invoices", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<InvoiceDto>> CreateInvoice(
        [FromBody] InvoiceCreateRequestDto? createRequestDto)
    {
        try
        {
            if (createRequestDto == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request"));
            }

            var invoice = InvoiceMapper.MapToInvoice<InvoiceCreateRequestDto>(createRequestDto);

            if (invoice == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Unable to create invoice"));
            }
            
            invoice.Status = InvoiceStatus.Pending;

            await _db.Invoices.AddAsync(invoice);
            await _db.SaveChangesAsync();
            var response = ApiResponse<InvoiceDto>.CreatedAt("Invoice created successfully", InvoiceMapper.MapToInvoiceDto(invoice));
            return CreatedAtAction(nameof(GetInvoiceById), new { id = invoice.Id },
                response);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while creating invoice", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }
    
    [HttpPost]
    [Route("/api/draft")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<InvoiceUpdateRequestDto>> CreateDraftInvoice(
        [FromBody] InvoiceCreateDraftRequestDto? createDraftRequestDto)
    {
        try
        {
            if (createDraftRequestDto == null)
            {
                return BadRequest("Invalid request");
            }

            var invoice = InvoiceMapper.MapToInvoice<InvoiceCreateDraftRequestDto>(createDraftRequestDto);
            
            if (invoice == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Unable to create draft invoice"));
            }
            invoice.Status = InvoiceStatus.Draft;

            await _db.Invoices.AddAsync(invoice);
            await _db.SaveChangesAsync();
            var response = ApiResponse<InvoiceDto>.CreatedAt("Invoice draft created successfully", InvoiceMapper.MapToInvoiceDto(invoice));
            return CreatedAtAction(nameof(GetInvoiceById), new { id = invoice.Id },
                response);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while create draft", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }


    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<InvoiceDto>> UpdateInvoice(Guid id,
        [FromBody] InvoiceUpdateRequestDto? updateRequestDto)
    {
        try
        {
            if (updateRequestDto == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request"));
            }

            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
            {
                return NotFound(ApiResponse<object>.NotFound("Invoice not found"));
            }

            if (invoice.Status == InvoiceStatus.Draft)
            {
                invoice.Status = InvoiceStatus.Pending;
            }

            InvoiceMapper.ApplyUpdate(invoice, updateRequestDto);

            await _db.Set<InvoiceItem>()
                .Where(item => item.InvoiceId == invoice.Id)
                .ExecuteDeleteAsync();

            var updatedItems = InvoiceMapper.MapToInvoiceItems(updateRequestDto.InvoiceItems, invoice.Id);
            if (updatedItems.Count > 0)
            {
                await _db.Set<InvoiceItem>().AddRangeAsync(updatedItems);
            }

            invoice.Total = updatedItems.Sum(item => item.Total);
            await _db.SaveChangesAsync();

            var updatedInvoice = await _db.Invoices
                .Include(i => i.InvoiceItems)
                .FirstAsync(i => i.Id == id);

            var response = ApiResponse<InvoiceDto>.Ok("Invoice updated successfully",
                InvoiceMapper.MapToInvoiceDto(updatedInvoice));
            return Ok(response);
        }
        catch (DbUpdateConcurrencyException)
        {
            var conflictResponse = ApiResponse<object>.Error(StatusCodes.Status409Conflict,
                "Invoice update conflict. The invoice was changed or deleted by another operation.");
            return StatusCode(StatusCodes.Status409Conflict, conflictResponse);
        }
        catch (Exception ex)
        {
              var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while updating invoice", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult> DeleteInvoice(Guid? id)
    {
        try
        {
            if (id == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request"));
            }

            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null)
            {
                return NotFound(ApiResponse<object>.NotFound("Invoice not found"));
            }

            _db.Invoices.Remove(invoice);
            await _db.SaveChangesAsync();
            var response = ApiResponse<InvoiceDto>.NoContent("Invoice deleted successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while deleting invoice", ex.Message);
            return StatusCode(500, errorResponse);
        }
    }

    [HttpPut("{id:guid}/mark-paid")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<ActionResult<InvoiceDto>> MarkAsPaid(Guid? id)
    {
        try
        {
            if (id == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Invalid request"));
            }
            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.Id == id);
            if (invoice == null)
            {
                return NotFound(ApiResponse<object>.NotFound("Invoice not found"));
            }

            if (invoice.Status != InvoiceStatus.Paid)
            {
                invoice.Status = InvoiceStatus.Paid;
            }

            InvoiceMapper.MapToInvoiceDto(invoice);
            await _db.SaveChangesAsync();
            var response = ApiResponse<InvoiceDto>.NoContent("Invoice status mark as paid successfully");
            return Ok(response);
        }
        catch (Exception ex)
        {
            var errorResponse = ApiResponse<object>.Error(StatusCodes.Status500InternalServerError,
                "An error occurred while marking invoice as paid", ex.Message);
            return StatusCode(500, errorResponse);
        }
       
        
    }
}