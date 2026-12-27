using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Project1
{
    public class Cool
    {
        static Dictionary<string, int> vars = new Dictionary<string, int>();
        static Dictionary<string, string> texts = new Dictionary<string, string>();
        static Dictionary<string, bool> bools = new Dictionary<string, bool>();
        public static void Start()
        {
            //this is the first version i am trying to make !
            Console.WriteLine("Welcome to this version!");
            while (true)
            {
                Console.Write("Prax->");
                string line = Console.ReadLine() ?? "";
                string spaced = line.Replace("=", " = ")
                      .Replace("+", " + ")
                      .Replace("-", " - ")
                      .Replace("*", " * ")
                      .Replace("/", " / ");
                string[] words = spaced.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                //if there is the words are not there skip the shit!
                if (words.Length == 0) continue;
                if (words[0] == "exit") return; //stops my Praxy Lang 
                //getting a say command that will help to print the string 

                if (words[0] == "say")
                {
                
                    Console.WriteLine(line.Trim().Substring(3).Trim());
                    continue;
                }

                //adding some small functions

                //let-> 0 1 2 3
                if (words[0] == "let" && words.Length >= 4 && words[2] == "=")
                {
                    string name = words[1]; 
                    string right = line.Substring(line.IndexOf('=') + 1).Trim();
                    vars.Remove(name); texts.Remove(name); bools.Remove(name);
                    if (right.Length >= 2 && right[0] == '"' && right[right.Length - 1] == '"')
                        texts[name] = right.Substring(1, right.Length - 2);
                    else if (right == "true" || right == "false")
                        bools[name] = right == "true";
                    else if (Solve(words, 3, out int val))
                        vars[name] = val;
                }
                else if (words[0] == "print" && words.Length >= 2)
                {
                    if (texts.ContainsKey(words[1])) Console.WriteLine(texts[words[1]]);
                    else if (bools.ContainsKey(words[1])) Console.WriteLine(bools[words[1]] ? "true" : "false");
                    else if (Solve(words, 1, out int value)) Console.WriteLine(value);
                }
                else if (words[0] == "whoami")
                {
                    Console.WriteLine("I am a programming lang that will be running in this OS");
                }
                else if (words[0] == "len" && words.Length >= 2)
                {
                    //finds the length of the string that i am thinking!
                    string val = line.Trim().Substring(3).Trim();
                    Console.WriteLine(val.Length);
                }
                //Get the type of the Values!
                else if (words[0] == "type" && words.Length >= 3)
                {
                    //get the name of the type 
                    string val_what = line.Trim().Substring(4).Trim();
                    if (texts.ContainsKey(val_what) || (val_what.Length >= 2 && val_what[0] == '"' && val_what[val_what.Length - 1] == '"')) Console.WriteLine("String");
                    else if (bools.ContainsKey(val_what) || val_what == "true" || val_what == "false")
                    {
                        Console.WriteLine("Boolean");
                    }
                    else if (vars.ContainsKey(val_what) || int.TryParse(val_what, out _))
                        Console.WriteLine("Integer");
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
