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
            Console.WriteLine("Audio command started and it will be working!");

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
            if (!AudioManager.IsEnabled)
            {
                Console.WriteLine("Audio is compiled :)");
            } //taking from the cosmos OS direc

            AudioDevice? device = AudioManager.Primary;
            if (device == null)
            {
                Console.WriteLine("No device is being found :) !");

            }
            Console.WriteLine("Output:  " + output.Name + " (" + output.DriverName + ")");
            Console.WriteLine("Node:    " + output.NodePath);
            Console.WriteLine("Format:  " + output.SampleRate + " Hz, " + output.Format.Channels + " ch, "
                + (output.Format.ChannelSize * 8) + "-bit");

            Console.WriteLine("Sound card: " + output.Name);
            Console.Beep(800, 2000);   // long 2-second beep
            Console.WriteLine("Beep finished");

            //maing a tone that i am trying :)
            int[] notes = { 262, 294, 330, 349, 392, 440, 494, 523 };
            foreach(int note in notes)
            {
                Console.Beep(note,250);
            }

        }
    }
}
