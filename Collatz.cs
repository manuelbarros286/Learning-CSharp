using System.Runtime.InteropServices.JavaScript;

namespace MATHS;
class Collatz
{
        public static void Conjecture()
        {
        Console.Write("Submit a number: ");
        int playerInput = Convert.ToInt32(Console.ReadLine());
        int steps= 0;
        while (playerInput > 1)
        {
                if (playerInput % 2 == 0)
                {
                        playerInput /= 2;
                        steps++;
                }
                else
                {
                        playerInput +=1;
                        steps++;
                }
                
        }
        Console.Write("You got to 1 in "+ steps + " steps.");
        }
}