
IEnumerable<string> allFilesInAllFolders = Directory.EnumerateFiles("stores", "sales.json", SearchOption.AllDirectories);

foreach (var file in allFilesInAllFolders)
{
    Console.WriteLine(file);
}