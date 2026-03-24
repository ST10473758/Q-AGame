using System;
using System.Collections.Generic;
using System.Media;

namespace Q_AGame
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dictionary for questions and answers
            Dictionary<string, string> quiz = new Dictionary<string, string>()
            {
                {"What is the capital of France?", "paris"},
                {"What planet is known as the Red Planet?", "mars"},
                {"What is 5 + 5?", "10"},
                {"What is the largest ocean?", "pacific"},
                {"What color are bananas?", "yellow"}
            };

            int score = 0;

            // Sound players
            SoundPlayer correctSound = new SoundPlayer("Correct.wav");
            SoundPlayer wrongSound = new SoundPlayer("Wrong.wav");
            SoundPlayer endSound = new SoundPlayer("EndGame.wav");

            try
            {
                //  Preload sounds to remove delay
                correctSound.Load();
                wrongSound.Load();
                endSound.Load();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading sound files: " + ex.Message);
            }

            // Title
            Console.WriteLine("=================================");
            Console.WriteLine("     GENERAL KNOWLEDGE QUIZ      ");
            Console.WriteLine("=================================\n");

            Console.WriteLine("Answer the following questions:\n");

            // Loop through questions
            foreach (var item in quiz)
            {
                Console.WriteLine(item.Key);
                Console.Write("Your answer: ");
                string userAnswer = Console.ReadLine().ToLower().Trim();

                if (userAnswer == item.Value)
                {
                    Console.WriteLine("Correct!\n");
                    correctSound.Play(); // instant (preloaded)
                    score++;
                }
                else
                {
                    Console.WriteLine("Incorrect!");
                    Console.WriteLine("Correct answer: " + item.Value + "\n");
                    wrongSound.Play(); // instant (preloaded)
                }

                Console.WriteLine("Current Score: " + score + "\n");
            }
            // End of game
            Console.WriteLine("=================================");
            Console.WriteLine("End of game!");
            Console.WriteLine("Final Score: " + score + "/" + quiz.Count);
            Console.WriteLine("=================================");

            endSound.Play();

            Console.ReadLine();

        }
    }
}