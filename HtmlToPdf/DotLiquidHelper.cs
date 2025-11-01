using System.Text.Json;
using DotLiquid;

namespace HtmlToPdf;

public static class DotLiquidHelper
{
    public static string Render(string jsonModel, string templateContent)
    {
        using var doc = JsonDocument.Parse(jsonModel);
        var dataDict = ConvertJsonElement(doc.RootElement) as Dictionary<string, object>;
        var hash = Hash.FromDictionary(dataDict);
        var template = Template.Parse(templateContent);
        var renderedHtml = template.Render(hash);
        return renderedHtml;
    }

    private static object ConvertJsonElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var dict = new Dictionary<string, object>();
                foreach (var property in element.EnumerateObject())
                {
                    dict[property.Name] = ConvertJsonElement(property.Value);
                }

                return dict;

            case JsonValueKind.Array:
                var list = element.EnumerateArray().Select(ConvertJsonElement).ToList();
                return list;

            case JsonValueKind.String:
                return element.GetString() ?? string.Empty;

            case JsonValueKind.Number:
                if (element.TryGetInt32(out var intValue))
                    return intValue;
                if (element.TryGetInt64(out var longValue))
                    return longValue;
                if (element.TryGetDouble(out var doubleValue))
                    return doubleValue;
                return element.GetDecimal();

            case JsonValueKind.True:
                return true;

            case JsonValueKind.False:
                return false;

            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
            default:
                return string.Empty;
        }
    }
}