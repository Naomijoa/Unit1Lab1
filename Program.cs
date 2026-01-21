using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Task 3: Reading from a Text File ===");

        string filePath = "text.txt";

        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);
            Console.WriteLine("\nContents of text.txt:\n");
            Console.WriteLine(content);
        }
        else
        {
            Console.WriteLine("File not found: " + filePath);
        }
    }
}
