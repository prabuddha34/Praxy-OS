
using System;
using System.Drawing;
using System.IO;
using System.Text;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;

namespace Project1
{
    public static class Notepad
    {
        public static void Show()
        {
            Console.WriteLine("File name:");
            string fileName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                Console.WriteLine("Invalid file name");
                return;
            }

            string path = "/mnt/" + fileName;
            StringBuilder text = new StringBuilder();

            if (File.Exists(path))
                text.Append(File.ReadAllText(path).Replace("\r", ""));

            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;

            while (true)
            {
                canvas.Clear(Color.White);
                canvas.DrawFilledRectangle(Color.Navy, 0, 0, canvas.Width, 45);
                canvas.DrawString(fileName + "  (ESC = Save)", font, Color.White, 20, 6);

                string[] lines = text.ToString().Split('\n');
                int rows = (canvas.Height - 60) / font.Height;

                int first = Math.Max(0, lines.Length - rows);

                for (int i = first; i < lines.Length; i++)
                {
                    canvas.DrawString(
                        lines[i],
                        font,
                        Color.Black,
                        20,
                        55 + (i - first) * font.Height
                    );
                }

                canvas.Display();

                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Escape || key.KeyChar == (char)27)
                    break;

                if (key.Key == ConsoleKey.Enter)
                    text.Append('\n');
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (text.Length > 0)
                        text.Length--;
                }
                else if (key.KeyChar >= ' ' && key.KeyChar <= '~')
                    text.Append(key.KeyChar);
            }

            File.WriteAllText(path, text.ToString());

            Console.Clear();
            Console.WriteLine("Saved: " + fileName);
        }
    }
}
