using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
namespace Project1
{
    using System;
    using System.Threading;
    using Cosmos.Kernel.System.Diagnostics;

    namespace Project1
    {
        public static class TaskManager
        {
            public static void Show()
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("       PRAXYOS TASK MANAGER       ");
                Console.WriteLine("==================================");

                Console.WriteLine();
                while (true)
                {
                    //Physical shit :)
                    ulong total_ram = MemoryDiagnostics.RamSizeBytes;
                    ulong free_Ram = MemoryDiagnostics.FreePages * MemoryDiagnostics.PageSizeBytes;
                    ulong used_ram = total_ram - free_Ram;

                    ulong totalRAMMB = total_ram / (1024 * 1024);
                    ulong usedRAMMB = used_ram / (1024 * 1024);
                    ulong freeRAMMB = free_Ram / (1024 * 1024);

                    Console.WriteLine("PHYSICAL MEMORY");

                    Console.WriteLine("Total RAM: " + totalRAMMB + " MB");
                    Console.WriteLine("Used RAM: " + usedRAMMB + " MB");
                    Console.WriteLine("Free RAM: " + freeRAMMB + " MB");
                    long memory = GC.GetTotalMemory(false);

                    Console.WriteLine("SYSTEM INFORMATION");

                    Console.WriteLine("Detected Devices: " +
                        DriverDiagnostics.NodeCount);

                    int processorCount = Environment.ProcessorCount;

                    Console.WriteLine("Logical Processors: " + processorCount);

                    long memoryKB = memory / 1024;
                    long memoryMB = memory / (1024 * 1024);

                    Console.WriteLine("Managed Memory: " + memoryKB + " KB");
                    Console.WriteLine("Managed Memory: " + memoryMB + " MB");


                    Console.WriteLine("Refreshing every second...");

                 

                    Console.WriteLine();
                    Console.WriteLine("==================================");
                  

                    Thread.Sleep(1000);
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo key = Console.ReadKey(true);

                        if (key.Key == ConsoleKey.Escape) //this is the escpae one !
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}
