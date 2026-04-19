using Microsoft.AspNetCore.Http;

namespace InvoiceApp.Application.Models;

public class ApiResponse<TData>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public TData Data { get; set; }
    public object? Errors { get; set; }
    public DateTime Timestamp { get; set; } =  DateTime.UtcNow;
    
    private static ApiResponse<TData> Create(bool success, int statusCode, string message, TData? data = default, object? errors = null) 
    {
        return new ApiResponse<TData>
        {
            Success = success,
            StatusCode = statusCode,
            Message = message,
            Data = data,
            Errors = errors,
            Timestamp = DateTime.UtcNow
        };
    }
    
    public static ApiResponse<TData> Ok(string message,  TData? data ) => 
        Create(true, StatusCodes.Status200OK, message, data);
    
    public static ApiResponse<TData> CreatedAt(string message,  TData? data ) => 
        Create(true, StatusCodes.Status201Created, message,  data);
    
    public static ApiResponse<TData> NoContent(string message = "Operation completed successfully") => 
        Create(true, StatusCodes.Status204NoContent, message);
    
    public static ApiResponse<TData> NotFound(string message = "Resource not found") => 
        Create(false, StatusCodes.Status404NotFound, message);
    
    public static ApiResponse<TData> BadRequest(string message, object? errors = null) => 
        Create(false, StatusCodes.Status400BadRequest, message, errors:  errors);
    
    public static ApiResponse<TData> Conflict(string message) => 
        Create(false, StatusCodes.Status409Conflict, message);
    
    public static ApiResponse<TData> Error(int status, string message, object? errors = null) => 
        Create(false, status, message, errors: errors);
}