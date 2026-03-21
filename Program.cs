using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Threading;
using static System.Console;

namespace poePart1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Program gv = new Program();
            gv.PlayVoice();

        }
       
            private string recordPath;

            public Program()
            {
                // Get the base directory where the program runs
                string path_directory = AppDomain.CurrentDomain.BaseDirectory;
                WriteLine($"Base directory: {path_directory}");

              
                string projectPath = path_directory.Replace("C:\\Users\\27623\\source\\repos\\poePart1\\WhatsApp voice recording poe 2026-03-15 at 18.41.03 (online-audio-converter.com).wav", "");

                // Combine with the actual file name
                recordPath = Path.Combine(projectPath, "testing.wav");
                WriteLine($"Audio file path: {recordPath}");
            }

        public void PlayVoice()
        {
            try
            {
                using (SoundPlayer speechObj = new SoundPlayer(recordPath))
                {
                    speechObj.PlaySync(); // Play once, wait until finished
                }
            }
            catch (Exception error)
            {
                WriteLine($"Error. Could'nt play audio: {error.Message}");
            }
            }
            public void Ascii()
            {
                WriteLine(@"

  |`-._/\_.-`|
  |    ||    |
  |___o()o___|
  |__((<>))__|
  \   o\/o   /
   \   ||   /
    \  ||  /
jgs  '.||.'
       ``

    ___              _      _   __          __   
   /   | ___  ____ _(_)____/ | / /___  ____/ /__ 
  / /| |/ _ \/ __ `/ / ___/  |/ / __ \/ __  / _ \
 / ___ /  __/ /_/ / (__  ) /|  / /_/ / /_/ /  __/
/_/  |_\___/\__, /_/____/_/ |_/\____/\__,_/\___/ 
           /____/                                  ");

            }

            /* static void TypeWriter(string message, int delay = 50)
            {
                foreach (char c in message)
                {
                    Console.Write(c);
                    Thread.Sleep(delay); // Delay in milliseconds
                }
                Console.WriteLine(); // Move to the next line after the message is printed*/

        }

    public void GetName(){

            WriteLine("Please Enter Your Name");
            string name = ReadLine();

            while (true)
            {
                if (String.IsNullOrWhiteSpace(name)) //this string is a class and after the . is a method
                {
                    WriteLine("This field for username cannot be empty");
                    name = ReadLine();
                    continue;
                }

                if (name.Length < 4)
                {
                    WriteLine("Name should be more than two characters long");
                    name = ReadLine();
                    continue;
                }

                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$")) //remember @ is a vipertin and helps pass special charaters. This tells the user to add only letters and no numbers 
                {
                    WriteLine("Name cannot have numbers or special  characters. Please use alphabets");
                    name = ReadLine();
                    continue;
                }
                break;
            }

            //getting current time using DateTime.

            int currentHour = DateTime.Now.Hour;
            string greeting; // global variable so its accessible outside the statements and can be used otherwise you get an error

            if (currentHour < 12)
            {
                greeting = "Good Morning";
            }
            else if (currentHour < 17)
            {
                greeting = "Good Afternoon";
            }
            else
            {
                greeting = "Good Evening";
            }

            string combineGreeting = $"{greeting} , {name}. How can I help you? ";
            WriteLine(@"


");
            WriteLine(combineGreeting);

        }

        string[] keywords = { "software", "web", "array", "oop", "debugging" };

        string[] response = {"Software development is the process of designing, building, testing, and maintaining software applications.",
                "Web development focuses on building websites and web applications using technologies like HTML, CSS, JavaScript, and backend languages.",
                "An array is a data structure that stores multiple values of the same type in a single variable.",
                "OOP stands for Object-Oriented Programming. It uses concepts like classes, objects, inheritance, polymorphism, abstraction, and encapsulation.",
                "Debugging is the process of identifying and fixing errors or bugs in a program."};

            while (true)
            {
                WriteLine("Do you have any questions about Software Development? ");
    WriteLine("User: ");
    string question = ReadLine().ToLower();

                if (question == "exit")
                {
                    WriteLine("Later");
}

string[] splitted = question.Split(' ');

//checking each and every word after split and comparing them to the given keywords
bool found = true;

foreach (string s in splitted)
{
    for (int i = 0; i < keywords.Length; i++)
    {
        if (s == keywords[i])
        {
            WriteLine($"Chatbot: {response[i]}");
        }

    }

}
if (!found)
{
    WriteLine("Sorry, I can't help you with that. Please rephrase or ask any software development related questions");

}
            }
        }

           public void val()
{
    WriteLine("Please Enter Your Name");
    string name = ReadLine();

    while (true)
    {
        if (String.IsNullOrWhiteSpace(name)) //this string is a class and after the . is a method
        {
            WriteLine("This field for username cannot be empty");
            name = ReadLine();
            continue;
        }

        if (name.Length < 4)
        {
            WriteLine("Name should be more than two characters long");
            name = ReadLine();
            continue;
        }

        if (!Regex.IsMatch(name, @"^[a-zA-Z]+$")) //remember @ is a vipertin and helps pass special charaters. This tells the user to add only letters and no numbers 
        {
            WriteLine("Name cannot have numbers or special  characters. Please use alphabets");
            name = ReadLine();
            continue;
        }
        break;
    }

    WriteLine($"Hello {name}, How can I help you?");

}
}
