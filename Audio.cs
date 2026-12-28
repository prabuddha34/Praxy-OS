using System.IO;
using Cosmos.Kernel.HAL.Devices.Audio;   // AudioFormat, for the sound you generate (COSMOS0003)
using Cosmos.Kernel.System.Audio;
using Cosmos.Kernel.System.FileSystem;
using Cosmos.Kernel.System.Timers;

using System;

namespace Project1
{
    public static class AudioCommands
    {
        public static void AudioCommand(string input)
        {
            Console.WriteLine("Audio command started");

            if (!Cosmos.Kernel.System.Audio.AudioManager.IsEnabled)
            {
                Console.WriteLine("Audio is turned off in .csproj");
                return;
            }

            var output = Cosmos.Kernel.System.Audio.AudioManager.Primary;

            if (output == null)
            {
                Console.WriteLine("No sound card found");
                return;
            }

            Console.WriteLine("Sound card: " + output.Name);
            Console.Beep(800, 2000);   // long 2-second beep
            Console.WriteLine("Beep finished");
        }
    }
}
