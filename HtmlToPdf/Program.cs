using DotLiquid;

namespace HtmlToPdf;

class Program
{
    static async Task Main(string[] args)
    {
        // Simple
        var pdfService = new PdfService();
        var bytes = await pdfService.GenerateAsync("<h1>Hello World</h1>");

        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePath = Path.Combine(desktopPath, "test.pdf");

        await File.WriteAllBytesAsync(filePath, bytes);
        
        // DotLiquid
        var text = "Hello, {{ name }}! Welcome to {{ location }}.";
        var template = Template.Parse(text);
        var anonymousObj = new
        {
            name = "Awesome",
            location = "HamedFathiTech"
        };
        var data = Hash.FromAnonymousObject(anonymousObj);
        var result = template.Render(data);

        var text2 = """
                    User Information:
                    Name: {{ name }}
                    Email: {{ email }}
                    Role: {{ role }}
                    """;
        var template2 = Template.Parse(text2);

        var dictionary = new Dictionary<string, object>
        {
            { "name", "Hamed Fathi" },
            { "email", "hf@example.com" },
            { "role", ".NET Developer" }
        };
        
        var data2 = Hash.FromDictionary(dictionary);
        var result2 = template2.Render(data2);
        
        // Complex
        var renderedHtml = DotLiquidHelper.Render(Constants.JsonModel, Constants.ComplexHtml);
        var bytesComplex = await pdfService.GenerateAsync(renderedHtml);

        var desktopPathComplex = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePathComplex = Path.Combine(desktopPathComplex, "complex_test.pdf");
        await File.WriteAllBytesAsync(filePathComplex, bytesComplex);
    }
}