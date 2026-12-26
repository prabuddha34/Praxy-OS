using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Project1
{
    public class Prax
    {
        static Dictionary<string, int> vars = new Dictionary<string, int>();
        public static void Start()
        {
            //this is the first version i am trying to make !
            Console.WriteLine("Welcome to this version!");
            while (true)
            {
                Console.Write("Prax->");
                string line = Console.ReadLine() ?? "";
                string[] words = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                //if there is the words are not there skip the shit!
                if (words.Length == 0) continue;
                if (words[0] == "exit") return; //stops my Praxy Lang 

                //let-> 0 1 2 3
                if (words[0] == "let" && words.Length >= 4 && words[2] == "=")
                {
                    if (Solve(words, 3, out int val)) vars[words[1]] = val;
                }
                else if (words[0] == "print" && words.Length >= 2)
                {
                    if (Solve(words, 1, out int value)) Console.WriteLine(value);
                }
                else
                {
                    Console.WriteLine("I don't get it !");
                }
            }
        }
        public static bool Solve(string[] w, int start, out int result)
        {
            //if there is no good vals then it is an error from the user!
            if (!Value(w[start], out result)) return false;
            for (int i = start + 1; i < w.Length; i += 2)
            {
                if (i + 1 >= w.Length)
                {
                    Console.WriteLine("Something is missing."); return false;
                }
                if (!Value(w[i + 1], out int next)) return false;

                if (w[i] == "+") result += next;
                else if (w[i] == "-") result -= next;
                else if (w[i] == "*") result *= next;
                else if (w[i] == "/" && next != 0) result /= next;
                else
                {
                    Console.WriteLine("Bad operator or divide by 0."); return false;

                }
            }
            return true;
        }
        public static bool Value(string word, out int number)
        {
            if (int.TryParse(word, out number)) return true;
            if (vars.TryGetValue(word, out number)) return true;

            Console.WriteLine("Unknown name: " + word);
            return false;
        }

    }
}
