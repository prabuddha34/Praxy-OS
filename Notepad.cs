using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using System.Drawing;
using System.IO;
namespace Project1
{
    public static class Notepad
    {
        public static void Show()
        {
            Console.WriteLine("File name");
            string fileName = Console.ReadLine();

            //check if the file exists
            if(fileName == null || fileName == "")
            {
                Console.WriteLine("File name cannot be empty");
                return;
            }
            string filePath = @"0:\" + fileName;
            string text = File.Exists(filePath) ? File.ReadAllText(filePath) : "";
            Canvas canvas = new VBECanvas(
      new Mode(640, 480, ColorDepth.ColorDepth32));
        }
    }
}
