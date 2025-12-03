namespace RPS
{
    class Game
    {
        public void RockPaperScissors()
        {
            int randomInt;
            int scorePlayer = 0;
            int scoreCPU = 0;

            while (scorePlayer < 3 && scoreCPU < 3)
            {
                string inputPlayer;
                string inputCPU;
                Console.Write("Choose between ROCK, PAPER and SCISSORS:  ");
                inputPlayer = Console.ReadLine().ToUpper();
                Random rand = new Random();
                randomInt = rand.Next(1, 4);

                switch (randomInt)
                {
                    case 1:
                        inputCPU = "ROCK";
                        Console.WriteLine("CPU chose ROCK");
                        if (inputPlayer == "ROCK")
                        {
                            Console.WriteLine("Draw!");
                        }

                        if (inputPlayer == "PAPER")
                        {
                            Console.WriteLine("Player won!");
                            scorePlayer++;
                        }

                        if (inputPlayer == "SCISSORS")
                        {
                            Console.WriteLine("CPU won!");
                            scoreCPU++;
                        }

                        break;
                    case 2:
                        inputCPU = "PAPER";
                        Console.WriteLine("CPU chose PAPER");
                        if (inputPlayer == "PAPER")
                        {
                            Console.WriteLine("Draw!");
                        }

                        if (inputPlayer == "ROCK")
                        {
                            Console.WriteLine("CPU won!");
                            scoreCPU++;
                        }

                        if (inputPlayer == "SCISSORS")
                        {
                            Console.WriteLine("Player won!");
                            scorePlayer++;
                        }

                        break;
                    case 3:
                        inputCPU = "SCISSORS";
                        Console.WriteLine("CPU chose SCISSORS");
                        if (inputPlayer == "ROCK")
                        {
                            Console.WriteLine("Player won!");
                            scorePlayer++;
                        }

                        if (inputPlayer == "PAPER")
                        {
                            Console.WriteLine("CPU won!");
                            scoreCPU++;
                        }

                        if (inputPlayer == "SCISSORS")
                        {
                            Console.WriteLine("Draw!");
                        }

                        break;
                    default:
                        Console.WriteLine("Invalid entry!");
                        break;
                }

                if (scorePlayer == 3 || scoreCPU == 3)
                {
                    Console.WriteLine("Game has ended!");
                    Console.Write("Player " + scorePlayer + " : ");
                    Console.WriteLine(scoreCPU + " CPU");
                    Console.WriteLine("Want to play again? Y/N");
                    string answer = Console.ReadLine().ToUpper();
                    if (answer == "Y")
                    {
                        scorePlayer = 0;
                        scoreCPU = 0;
                        Console.Clear();
                    }

                }

            }
        }
    }
}
