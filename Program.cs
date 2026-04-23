using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FileHandlingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Step 1: Define the file paths
            string filepath = "sample.txt";
            string copyPath = "copy.txt";

            try
            {
                // Step 2: Create file
                Console.WriteLine("Creating a file...");
                File.Create(filepath).Close(); 

                // Step 3: Write data to the file
                Console.WriteLine("Writing to a file...");
                File.WriteAllText(filepath, "Hello, this is First program based on c#...!!");

                // Step 4: Append data to file
                Console.WriteLine("Appending data to the file...!!");
                File.AppendAllText(filepath, "\nThis data is appended to the text");

                // Step 5: Read and Copy file
                Console.WriteLine("Reading file content...");
                string content = File.ReadAllText(filepath);
                Console.WriteLine("File Content:\n" + content);

                Console.WriteLine("Copying file...");
                File.Copy(filepath, copyPath, true);
                Console.WriteLine("File copied successfully!");

                Console.WriteLine("Deleting file...");

                if (File.Exists(filepath))
                {
                    File.Delete(filepath);
                    Console.WriteLine("File deleted successfully");
                }
                else
                {
                    Console.WriteLine("File not found");
                }

                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}
