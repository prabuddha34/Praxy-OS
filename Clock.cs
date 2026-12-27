using System;
using System.Drawing;
using System.Threading;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace Project1
{
    public static class Clock
    {
        // which of the 7 bars light up for 0-9
        // order: top, top-right, bottom-right, bottom, bottom-left, top-left, middle
        static string[] digits =
        {
            "1111110", "0110000", "1101101", "1111001", "0110011",
            "1011011", "1011111", "1110000", "1111111", "1111011"
        };

        public static void Show()
        {
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            bool wasDown = true;

            while (true)
            {
                bool down = MouseManager.LeftButton;
                if (down && !wasDown) break; // click anywhere to go back
                wasDown = down;

                string time = DateTime.Now.ToString("HH:mm:ss");

                canvas.Clear(Color.Black);
                int x = 40;
                foreach (char c in time)
                {
                    if (c == ':')
                    {
                        canvas.DrawFilledRectangle(Color.Lime, x + 5, 130, 10, 10);
                        canvas.DrawFilledRectangle(Color.Lime, x + 5, 170, 10, 10);
                        x += 35;
                    }
                    else
                    {
                        DrawDigit(canvas, c - '0', x, 100);
                        x += 70;
                    }
                }
                canvas.DrawString("Click to go back", font, Color.Gray, 40, 240);
                canvas.Display();
                Thread.Sleep(100);
            }

            Console.Clear();
        }

        static void DrawDigit(Canvas canvas, int n, int x, int y)
        {
            string on = digits[n];
            if (on[0] == '1') canvas.DrawFilledRectangle(Color.Lime, x + 10, y, 30, 10);
            if (on[1] == '1') canvas.DrawFilledRectangle(Color.Lime, x + 40, y + 10, 10, 40);
            if (on[2] == '1') canvas.DrawFilledRectangle(Color.Lime, x + 40, y + 60, 10, 40);
            if (on[3] == '1') canvas.DrawFilledRectangle(Color.Lime, x + 10, y + 100, 30, 10);
            if (on[4] == '1') canvas.DrawFilledRectangle(Color.Lime, x, y + 60, 10, 40);
            if (on[5] == '1') canvas.DrawFilledRectangle(Color.Lime, x, y + 10, 10, 40);
            if (on[6] == '1') canvas.DrawFilledRectangle(Color.Lime, x + 10, y + 50, 30, 10);
        }
    }
}