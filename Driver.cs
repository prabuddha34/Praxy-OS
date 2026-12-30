using Cosmos.Kernel.System.Diagnostics;
using System;

namespace Project1
{
    public static class Driver
    {
        public static void show() // check the mouse :)
        {
            bool isMouseThere = false;

            for (int i = 0; i < DriverDiagnostics.NodeCount; i++)
            {
                if (DriverDiagnostics.TryGetNode(i, out var node)
                    && node.Path.StartsWith("usb:")
                    && node.DriverName != null
                    && node.DriverName.ToLower().Contains("mouse")
                    && node.State.ToString() == "Bound")
                {
                    isMouseThere = true;
                }
            }

            if (isMouseThere)
            {
                Console.WriteLine("YAY mousey :)");
            }
            else
            {
                Console.WriteLine("No USB mouse, baby :(");
            }
        }
    }
}