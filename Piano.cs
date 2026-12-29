using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading;
namespace Project1
{
    public static class Piano
    {
        public static void Show()
        {

            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            MouseManager.SetScreenSize(canvas.Width, canvas.Height);
            string[] names = { "C", "D", "E", "F", "G", "A", "B", "C" };
            int[] notes = { 262, 294, 330, 349, 392, 440, 494, 523 };
            bool wasDown = true;
            while (true)
            {
                int x = (int)MouseManager.X;
                int y = (int)MouseManager.Y;
                bool down = MouseManager.LeftButton;
                bool clicked = down && !wasDown;
                wasDown = down;
                int pressed = -1;

                canvas.Clear();
                canvas.DrawString("Praxy-OS Piano",font,Color.White,40,34);
                for(int i = 0; i < 8; i++)
                {
                    int left = 40 + i * 70;
                    bool over = x >= left && x < left + 66 && y >= 80 && y < 300;
                    canvas.DrawFilledRectangle(over && down ? Color.Silver : Color.White, left, 80, 66, 220);
                    canvas.DrawString(names[i], font, Color.Black, left + 28, 260);

                    if (over && clicked) pressed = i;
                }
                canvas.DrawFilledRectangle(Color.Green, 40, 330, 120, 50);
                canvas.DrawString("Exit", font, Color.White, 80, 339);
                canvas.DrawFilledCircle(Color.Orange, x, y, 6);
                canvas.Display();
                if (pressed >= 0) Console.Beep(notes[pressed], 300); 
                if (clicked && x >= 40 && x <= 160 && y >= 330 && y <= 380) break;

                Thread.Sleep(16);
            }

        }
    }
}