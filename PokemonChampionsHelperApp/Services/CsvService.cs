using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace PokemonChampionsHelperApp.Services
{
    public class CsvService
    {
        private readonly IJSRuntime _js;

        public CsvService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task ProcessCsvToSessionStorage(string filePath, string storageKey)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            var csvContent = await File.ReadAllTextAsync(filePath);

            var json = ConvertCsvToJson(csvContent);

            await _js.InvokeVoidAsync("sessionStorageHelper.setItem", storageKey, json);
        }

        private string ConvertCsvToJson(string csvContent) {
            var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length < 2)
            {
                return "[]";
            }

            var headers = lines[0].Split(',');
            var data = new List<Dictionary<string, string>>();

            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');

                var obj = new Dictionary<string, string>();

                for (int j = 0; j < headers.Length; j++)
                {
                    var header = headers[j].Trim();
                    var value = j < values.Length ? values[j].Trim() : "";

                    obj[header] = value;
                }
                data.Add(obj);
            }

            return JsonSerializer.Serialize(data);
        }
    }
}
