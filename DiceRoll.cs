public class DiceRoll
{
    public static void Roll()
    {
        Console.Write("Enter a number: ");
        int userInput = Convert.ToInt32(Console.ReadLine());
        Random rnd = new Random();
        int[] array = { 0, 0, 0, 0, 0, 0 };
        for (int i = 0; i < userInput; i++)
        {
            int diceroll= rnd.Next(1, 7);
            Console.WriteLine("You rolled a: " + diceroll);
            array[diceroll-1]++;
        }
        Console.WriteLine("In total, you rolled: \n");
        Console.Write("Dice: ");
        Console.WriteLine("1 2 3 4 5 6");
        Console.Write("Value: ");   
        Console.WriteLine(string.Join(" ", array));
    }
    
    
}