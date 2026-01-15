using System.Runtime.InteropServices.Marshalling;
using Newtonsoft.Json; 

var currentDirectory = Directory.GetCurrentDirectory();
var storesDirectory = Path.Combine(currentDirectory, "stores");

var salesTotalDir = Path.Combine(currentDirectory, "salesTotalDir");
Directory.CreateDirectory(salesTotalDir);   

var salesFiles = FindFiles(storesDirectory);

var salesTotal = CalculateSalesTotal(salesFiles);

File.WriteAllText(Path.Combine(salesTotalDir, "totals.txt"), $"{salesTotal}{Environment.NewLine}");

IEnumerable<string> FindFiles(string folderName)
{
    List<string> salesFiles = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "sales.json", SearchOption.AllDirectories);

    foreach (var file in foundFiles)
    {
        var extension = Path.GetExtension(file);
        if (extension == ".json")
        {
            salesFiles.Add(file);
        }
    }

    return salesFiles;
}

string CalculateSalesTotal(IEnumerable<string> salesFiles)
{
    double salesTotal = 0;
    string details = "";
    string total = "Sales Summary\n";
    total += "----------------------------\n";
    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        salesTotal += data?.Total ?? 0;
        string relFile = file.Substring(file.IndexOf("/stores/") + 1);
        details += $"  {relFile}: ${data?.Total ?? 0}\n";
    }

    total += $" Total Sales: ${salesTotal}\n\n";
    total += " Detauls\n";
    total += details;
    
    return total;
}

record SalesData (double Total);