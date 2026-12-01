string rootFolder = @"C:\Users\Solus\source\repos\Br.Bibliography\Br.Bibliography.Handle\Handlers\";

if (!Directory.Exists(rootFolder))
{
    Console.WriteLine("Root folder not found.");
    return;
}

// Enumerate all files in the root folder and all subdirectories
foreach (string filePath in Directory.EnumerateFiles(rootFolder, "*.*", SearchOption.AllDirectories))
{
    try
    {
        string directory = Path.GetDirectoryName(filePath)!;
        string fileName = Path.GetFileName(filePath);
        string parentFolderName = new DirectoryInfo(directory).Name;

        string newFileName = fileName.Replace("Controller", "Handler");
        string newFilePath = Path.Combine(directory, newFileName);

        // Rename the file (overwrite: false prevents accidental data loss)
        // File.Move(filePath, newFilePath, overwrite: false);
        Console.WriteLine($"Renamed: {fileName} -> {newFileName}");
    }
    catch (IOException ex)
    {
        Console.WriteLine($"Skipped {filePath}: {ex.Message}");
    }
}

Console.WriteLine("Batch rename complete.");