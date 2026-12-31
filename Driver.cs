
using Cosmos.Kernel.System.Diagnostics;
using System;
using System.Threading;

namespace Project1
{
    public static class Driver
    {
        public static void show()
        {
            Console.WriteLine("====== PRAXYOS MOUSE MONITOR ======");
            Console.WriteLine("Monitoring for 10 seconds...");
            bool? prev = null;
            int cnt = 0;
            //count it for the number of seconds we will do
            for(int cnt1 = 0; cnt1 < 20; cnt1++)
            {
                bool mouseIsConnected = false;
                for (int i = 0; i < DriverDiagnostics.NodeCount; i++)
                {
                    if (!DriverDiagnostics.TryGetNode(i, out DeviceNodeInfo node))
                        continue;
                    if ((node.DriverName ?? "").Contains(
        "mouse", StringComparison.OrdinalIgnoreCase))
                    {
                        mouseIsConnected = true;
                        break;
                    }
                }
                if (prev != mouseIsConnected)
                {
                    Console.WriteLine(mouseIsConnected
                        ? " Mouse Connected!"
                        : " Mouse Disconnected!");

                    prev = mouseIsConnected;
                }
                Thread.Sleep(500); //this is the delay of the time interval :)
            }
           


        }
    }
}
