using System;
using Sys = Cosmos.Kernel.System;

namespace Project1
{
    public class Kernel : Sys.Kernel
    {
        protected override void BeforeRun()
        {
            Console.Clear();
            Console.WriteLine("------------------------------------Praxy0S------------------------------------------");
            Console.WriteLine("Booting OS...");
            Console.WriteLine("--------------------------------------------------------------------------------------");
        }

        protected override void Run()
        {
            Console.Write(":)->-<(: ");


            string input = Console.ReadLine();

            if (input.Equals("help", StringComparison.OrdinalIgnoreCase))
            {


                // this is the place the users would get the help to how to use this system!
                // this is the version of it !
                Console.WriteLine("Welcome to this help section!");
                Console.WriteLine("Commands till now:");
                Console.WriteLine("About-> Shows the version and the direction of this project!");
                Console.WriteLine("Contact-> Shows my actual Email Address that you can use to contact me !");
                Console.WriteLine("Clear-> Which clears the screen!");
                Console.WriteLine("Version-> shows the version of this OS");
                Console.WriteLine("Exit->Stops the Entire OS and shuts it down!");
                Console.WriteLine("echo-> function to print the vals");
                Console.WriteLine("Date->shows the date ");
                Console.WriteLine("Calc-> Helps to do +,-,*,/ operations in this !");
            }

            else if (input.Equals("About", StringComparison.OrdinalIgnoreCase))
            {

                Console.WriteLine("PraxyOS v11.45");
                Console.WriteLine("This is a student lead project to understand the ways our system interacts with others!");
                Console.WriteLine("It is a passion project for me and I hope I can make something out of it :)");
            }
            else if (input.Equals("Contact", StringComparison.OrdinalIgnoreCase))
            {

                Console.WriteLine("Contact Me");
                Console.WriteLine("palprabuddhaofficial@gmail.com");
                Console.WriteLine("No spam please 😢");
            }
            else if (input.Equals("Clear", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear(); //helps to clear the screen window for us !
            }

            else if (input.Equals("Version", StringComparison.OrdinalIgnoreCase))
            {
                const string version = "v11.45";
                Console.WriteLine("The current version is " + version);
            }
            else if (input.Equals("Exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("-----------System closing--------");
                Sys.Power.Shutdown();
            }
            else if (input.StartsWith("echo ", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("The output will be :" + input.Substring(5).Trim());
            }
            else if (input.StartsWith("date", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Current Date: " + DateTime.Now.ToString("dd-MM-yyyy"));
                Console.WriteLine("Current Time: " + DateTime.Now.ToString("HH:mm:ss"));
            }
            else if (input.StartsWith("Calc",StringComparison.OrdinalIgnoreCase)) {
                //here [10]+[+]+[20]=30 this is the logic i am thinkign to do it !
                //load the expressionS
                string expresssions = input.Substring(5).Trim();
                //split in the parts

                string[] parts = expresssions.Split(' ');

                int num1 = int.Parse(parts[0]);
                int num2 = int.Parse(parts[1]);

               

                //now the +,-,*,/ goes here 

                char choice = Console.ReadKey().KeyChar;
                float result = 0.0f;

                switch (choice)
                {
                    case '+':
                        result = (float)num1+(float)num2;
                        break;
                    case '-':
                        result= (float)num1-(float)num2; break;

                    case '*':
                        result=(float)num1*(float)num2;break;

                    case '/':
                        if(num2 == 0)
                        {
                            Console.WriteLine("Cannot divide by 0 ");
                            Environment.Exit(56);
                        }
                        result=(float)num1/(float)num2;
                        break;
                    default:
                        Console.WriteLine("Invalid operator!");
                        break;
                        

                }
            }
            else
            {
                Console.WriteLine("Unknown Command!");
            }
             }


        }
    }
