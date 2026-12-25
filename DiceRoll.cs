using Cosmos.Kernel.System.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;
using Cosmos.Kernel.System.Graphics.Rendering3D;
using System.Drawing;  
using System.Threading;

namespace Project1
{
    public static class DiceRoll
    {
        //this is the gui for the os
        public static void Show()
        {
            Canvas canvas = Canvas.GetFullScreen();
            Font font = PCScreenFont.DefaultFont;
            Random random = new Random();
            bool wasDown = false;
            while (true)
            {
                int x = (int)MouseManager.X;
                int y = (int)MouseManager.Y;
                bool down = MouseManager.LeftButton;
                //get the edge case 
                if (down && wasDown && x >= 20 && x <= 220)
                {
                    if (y >= 80 && y <= 130) //rooling place
                    {
                        int user = random.Next(1, 7);
                        int computer = random.Next(1, 7);
                        if (user > computer)
                        {
                            canvas.Clear(Color.Green);
                            canvas.DrawString("You rolled " + user + " and the computer rolled " + computer + ". You win!", font, Color.White, 20, 20);
                        }
                        if (user < computer)
                        {
                            canvas.Clear(Color.Red);
                            canvas.DrawString("You rolled " + user + " and the computer rolled " + computer + ". You lose!", font, Color.White, 20, 20);

                        }
                        if (user == computer)
                        {
                            canvas.Clear(Color.Yellow);
                            canvas.DrawString("You rolled " + user + " and the computer rolled " + computer + ". It's a tie!", font, Color.White, 20, 20);
                        }
                        canvas.Display();
                        Thread.Sleep(2000);
                    }
                    if (y >= 150 && y <= 200) return;

                }
                wasDown = down;
                canvas.Clear(Color.Yellow);
                canvas.DrawFilledRectangle(Color.Green, 20, 80, 200, 50);
                canvas.DrawString("Roll", font, Color.White, 40, 89);
                canvas.DrawFilledRectangle(Color.Red, 20, 150, 200, 50);
                canvas.DrawString("Exit", font, Color.White, 40, 159);
                canvas.DrawFilledCircle(Color.White, x, y, 6);
                canvas.Display();
                Thread.Sleep(16);
            }
        }
    }
}
