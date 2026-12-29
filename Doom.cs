
using System;
using System.Drawing;
using System.Threading;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;
using Cosmos.Kernel.System.Input;

namespace Project1
{
    public static class Doom
    {
        static Canvas canvas;

        static int[,] map =
        {
            {1,1,1,1,1,1,1},
            {1,0,0,0,0,0,1},
            {1,0,1,1,1,0,1},
            {1,0,0,0,0,0,1},
            {1,0,1,1,1,0,1},
            {1,0,0,0,0,0,1},
            {1,1,1,1,1,1,1}
        };

        static float playerX = 1.5f;
        static float playerY = 1.5f;
        static float angle = 0;

        static float enemyX = 4.5f;
        static float enemyY = 1.5f;

        static int enemyHealth = 3;
        static int playerHealth = 100;

        static int damageTimer = 0;

        static bool running;
        static bool won;
        static bool dead;

        const float FOV = 1.0472f;

        public static void Show()
        {
            canvas = Canvas.GetFullScreen();

            playerX = 1.5f;
            playerY = 1.5f;
            angle = 0;

            enemyHealth = 3;
            playerHealth = 100;
            damageTimer = 0;

            won = false;
            dead = false;
            running = true;

            while (running)
            {
                while (KeyboardManager.TryReadKey(out KeyEvent? key))
                {
                    if (key == null)
                        continue;

                    switch (key.Key)
                    {
                        case Key.W:
                            Move(0.35f);
                            break;

                        case Key.S:
                            Move(-0.35f);
                            break;

                        case Key.A:
                            angle -= 0.2f;
                            break;

                        case Key.D:
                            angle += 0.2f;
                            break;

                        case Key.E:
                            Shoot();
                            break;

                        case Key.Escape:
                            running = false;
                            break;
                    }
                }

                UpdateGame();
                Render();

                Thread.Sleep(16);
            }
        }

        static void Move(float amount)
        {
            float nx = playerX + (float)Math.Cos(angle) * amount;
            float ny = playerY + (float)Math.Sin(angle) * amount;

            if (!IsWall(nx, playerY))
                playerX = nx;

            if (!IsWall(playerX, ny))
                playerY = ny;
        }

        static bool IsWall(float x, float y)
        {
            int mx = (int)x;
            int my = (int)y;

            if (mx < 0 || my < 0 ||
                mx >= 7 || my >= 7)
                return true;

            return map[my, mx] == 1;
        }

        static void Shoot()
        {
            if (enemyHealth <= 0)
                return;

            float dx = enemyX - playerX;
            float dy = enemyY - playerY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);
            float targetAngle = (float)Math.Atan2(dy, dx);

            float difference = targetAngle - angle;

            while (difference > Math.PI)
                difference -= (float)(Math.PI * 2);

            while (difference < -Math.PI)
                difference += (float)(Math.PI * 2);

            if (Math.Abs(difference) < 0.15f &&
                distance < 5 &&
                HasLineOfSight(enemyX, enemyY))
            {
                enemyHealth--;
            }
        }

        static bool HasLineOfSight(float tx, float ty)
        {
            float dx = tx - playerX;
            float dy = ty - playerY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            int steps = (int)(distance * 20);

            for (int i = 1; i < steps; i++)
            {
                float x = playerX + dx * i / steps;
                float y = playerY + dy * i / steps;

                if (IsWall(x, y))
                    return false;
            }

            return true;
        }

        static void UpdateGame()
        {
            if (won || dead)
                return;

            if (enemyHealth > 0)
            {
                float dx = enemyX - playerX;
                float dy = enemyY - playerY;

                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance < 1.5f)
                {
                    damageTimer++;

                    if (damageTimer >= 30)
                    {
                        playerHealth -= 10;
                        damageTimer = 0;
                    }
                }
                else
                {
                    damageTimer = 0;
                }
            }

            if (playerHealth <= 0)
                dead = true;

            if (enemyHealth <= 0 &&
                Math.Abs(playerX - 5.5f) < 0.5f &&
                Math.Abs(playerY - 5.5f) < 0.5f)
            {
                won = true;
            }
        }

        static void Render()
        {
            canvas.Clear(Color.Black);

            int w = canvas.Width;
            int h = canvas.Height;

            canvas.DrawFilledRectangle(
                Color.DarkSlateGray, 0, 0, w, h / 2);

            canvas.DrawFilledRectangle(
                Color.SaddleBrown, 0, h / 2, w, h / 2);

            for (int x = 0; x < w; x += 2)
            {
                float rayAngle = angle +
                    ((float)x / w - 0.5f) * FOV;

                float rayX = (float)Math.Cos(rayAngle);
                float rayY = (float)Math.Sin(rayAngle);

                float distance = 0;

                while (distance < 10)
                {
                    distance += 0.04f;

                    float rx = playerX + rayX * distance;
                    float ry = playerY + rayY * distance;

                    if (IsWall(rx, ry))
                        break;
                }

                float correctedDistance =
                    distance * (float)Math.Cos(rayAngle - angle);

                if (correctedDistance < 0.1f)
                    correctedDistance = 0.1f;

                int wallHeight = (int)(
                    h / correctedDistance);

                if (wallHeight > h)
                    wallHeight = h;

                int top = (h - wallHeight) / 2;

                Color wallColor =
                    correctedDistance < 2
                    ? Color.OrangeRed
                    : correctedDistance < 4
                    ? Color.Peru
                    : Color.SaddleBrown;

                canvas.DrawFilledRectangle(
                    wallColor, x, top, 2, wallHeight);
            }

            DrawEnemy();
            DrawHUD();

            if (won)
            {
                canvas.DrawString(
                    "YOU WIN!",
                    PCScreenFont.DefaultFont,
                    Color.Lime,
                    w / 2 - 30,
                    h / 2);
            }

            if (dead)
            {
                canvas.DrawString(
                    "GAME OVER",
                    PCScreenFont.DefaultFont,
                    Color.Red,
                    w / 2 - 40,
                    h / 2);
            }

            canvas.Display();
        }

        static void DrawEnemy()
        {
            if (enemyHealth <= 0)
                return;

            if (!HasLineOfSight(enemyX, enemyY))
                return;

            float dx = enemyX - playerX;
            float dy = enemyY - playerY;

            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            float targetAngle = (float)Math.Atan2(dy, dx);
            float difference = targetAngle - angle;

            while (difference > Math.PI)
                difference -= (float)(Math.PI * 2);

            while (difference < -Math.PI)
                difference += (float)(Math.PI * 2);

            if (Math.Abs(difference) > FOV / 2)
                return;

            int screenX = (int)(
                canvas.Width / 2 +
                difference / FOV * canvas.Width);

            int size = (int)(canvas.Height / distance * 0.5f);

            if (size < 5)
                return;

            canvas.DrawFilledRectangle(
                Color.DarkRed,
                screenX - size / 4,
                canvas.Height / 2 - size / 2,
                size / 2,
                size);
        }

        static void DrawHUD()
        {
            canvas.DrawFilledRectangle(
                Color.DarkRed, 10, 10, 104, 12);

            canvas.DrawFilledRectangle(
                Color.LimeGreen, 12, 12,
                playerHealth, 8);

            canvas.DrawFilledRectangle(
                Color.Gray, 10, 28, 64, 8);

            if (enemyHealth > 0)
            {
                canvas.DrawFilledRectangle(
                    Color.Red, 12, 30,
                    enemyHealth * 20, 4);
            }

            canvas.DrawString(
                "PRAX DOOM",
                PCScreenFont.DefaultFont,
                Color.White, 10, 45);
        }
    }
}
