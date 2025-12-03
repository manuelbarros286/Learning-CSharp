using System.Reflection.Emit;
using System.Text;

public class reverseString
{
    public static void reverse()
    {
        Console.WriteLine("Please enter a sentence: ");
        String userInput = Console.ReadLine();
        char[] newList = userInput.ToCharArray();
        Array.Reverse(newList);
        Console.WriteLine("Here's the reversed string: ");
        Console.WriteLine(newList);
    }

    public string ReversedString(string str)
    {
        //use a mutable string without creating new instances
        StringBuilder reversed = new StringBuilder();
        for (int i = str.Length - 1; i >= 0; i--)
        {
            reversed.Append(str[i]);
        }
        return reversed.ToString();
    }
}