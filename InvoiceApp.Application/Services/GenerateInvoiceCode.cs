namespace InvoiceApp.Application.Services;

public static class GenerateInvoiceCode
{
    public static string GetCode()
    {
        var random = new Random();

        var letters = new string(Enumerable.Range(0, 2)
            .Select(_ => (char)random.Next('A', 'Z' + 1))
            .ToArray());

        var numbers = random.Next(1000, 9999);

        return $"{letters}{numbers}";
    }
}