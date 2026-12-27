using System;
using System.Drawing;
using System.Threading;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace Project1
{
    public static class Gui
    {
        // the games menu
        public static void Show()
        {
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            MouseManager.SetScreenSize(canvas.Width, canvas.Height);
            string[] names = { "Catch the Box", "RPS", "Treasure", "Dice Duel", "Snake", "Digital Clocl","Back" };
            bool wasDown = true;

            while (true)
            {
                int x = (int)MouseManager.X;
                int y = (int)MouseManager.Y;
                bool down = MouseManager.LeftButton;
                bool clicked = down && !wasDown;
                wasDown = down;

                canvas.Clear(Color.MidnightBlue);
                int picked = -1;

                for (int i = 0; i < names.Length; i++)
                {
                    int top = 30 + i * 70;
                    canvas.DrawFilledRectangle(Color.Navy, 50, top, 200, 50);
                    canvas.DrawString(names[i], font, Color.White, 60, top + 9);
                    if (clicked && x >= 50 && x <= 250 && y >= top && y <= top + 50) picked = i;
                }

                canvas.DrawFilledCircle(Color.White, x, y, 6);
                canvas.Display();

                if (picked == 0) { CatchBox.Show(); wasDown = true; }
                if (picked == 1) { RPS.Show(); wasDown = true; }
                if (picked == 2) { Treasure.Show(); wasDown = true; }
                if (picked == 3) { DiceRoll.Show(); wasDown = true; }
                if (picked == 4) { SnakeGame.Show(); wasDown = true; }
                if (picked == 5) { Clock.Show();wasDown = true; }
                if(picked == 6) { return;  }

                Thread.Sleep(16);
            }
        }
    }
}