using static System.Net.Mime.MediaTypeNames;

namespace LabbÖvning
    {
    internal class Program
        {
        static void Main()
            {






            /* Labb Övning 6
            string mainString = "How much wood would a woodchuck chuck if a woodchuck could chuck wood?";
            char[] wordsChar = mainString.ToCharArray();

            for (int i = 0; i <= wordsChar.Length - 2; i += 2)
                {
                char current = wordsChar[i];
                char next = wordsChar[i + 1];

                if (current == 'o' && next == 'o') // dubbel "o"
                    {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(current);
                    Console.Write(next);
                    Console.ForegroundColor = ConsoleColor.Gray;
                    }
                else
                    {
                    Console.Write(current);
                    Console.Write(next);
                    }
                

                }


            /* Labb Övning 5
            string sentence = "Hello World!";
            char[] chars = sentence.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
                {
                if (i > 0 && chars[i] == chars[i - 1]) // kolla dubbel
                    {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(chars[i - 1]);

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(chars[i]);
                    }
                else
                    {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(chars[i]);
                    }
                }





            /* Labb Övning 4
            string sentence = "Hello World!";
            char[] chars = sentence.ToCharArray();
            char oldChar = '\0';

            foreach (char c in chars)
                {
                switch (c)
                    {
                    case 'o':
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(c);
                        break;

                    case 'l':
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(c);
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(c);
                        break;
                    }
                }








            /* Labb Övning 3
            string sentence = "Detta är uppgift 3";
            char[] chars = sentence.ToCharArray();

            for (int i = 0;  i < chars.Length; i++)
                {
                if (i % 2 == 0)
                    {
                    Console.Write(chars[i]);
                    }
                else
                    {
                    Console.Write("*");
                    }
                }


            /* Labb Övning 2
            string baseText = "This is just some other text";
            string[] words = baseText.Split(' ');
            foreach (string word in words)
                {
                Console.WriteLine($"{word}");
                }



            /* Labb Övning 1
            string helloWorld = "Hello World!";
            string[] hello = helloWorld.Split(' ');
            Console.WriteLine($"{hello[0]}");
            //Main();



            /* Uppgift 2
            string reverse = "";
            Console.WriteLine("Skriv en mening");
            reverse = Console.ReadLine();

            for (int i = reverse.Length - 1; i >= 0; i--)
                {
                Console.Write(reverse[i]);
                }



            /* Uppgift 1
            string[] siffror = { "noll", "ett", "två", "tre", "fyra", "fem", "sex", "sju", "åtta", "nio" };
            string total = "";
            Console.WriteLine("Skriv en siffra"); 
            string toType = Console.ReadLine();

            if (toType == null)
                {
                Console.WriteLine("Du skrev inget");
                Main();
                return;
                }
            else
                {
                foreach (char c in toType)
                    {
                    if (char.IsDigit(c))
                        {
                        total = string.Concat(total, siffror[c - '0'], " ");

                        }
                    }
                Console.WriteLine($"Du skrev: {total}");
                Main();
                }*/

            }

        }
    }
