using System;
using System.Collections.Generic;
using System.IO;

namespace Project1
{

    public static class PraxLang
    { //So i am thinking to add my custom lang to this OS but my HyLang can't be added here as i don't know how to do it so FUCK Sake i have to make it again in c#fuck me !

        public static void Run(string code)
        {
            // Split the code into lines
            string[] lines = code.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            foreach (string line in lines)
            {
                // Trim whitespace from the line
                string trimmedLine = line.Trim();
                // Check if the line is a comment or empty
                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("//"))
                {
                    continue; // Skip comments and empty lines
                }
                // Process the line of code (for demonstration, we'll just print it)
                Console.WriteLine($"Executing: {trimmedLine}");
            }
        }
    }   
}