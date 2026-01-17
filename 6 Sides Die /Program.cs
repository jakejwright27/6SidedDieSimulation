
namespace _6_Sides_Die;

class Program
{
    static void Main(string[] args)
    {
        // Inital setup text
        Console.WriteLine("Welcome to the dice throwing simulator");
        Console.WriteLine("How many dice rolls would you like to simulate?");
        // gets user input, parses it to an int
        int userInput = int.Parse(Console.ReadLine());
        //pulls array from second class
        int [] rolls = Simulate.Rolls(userInput);
        
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls");
        Console.WriteLine($"Total Number of rolls = {userInput}");
        
        //counting rolls
        int[] counts = new int[11]; //get the 11 'buckets"
        foreach (int roll in rolls)
        {
            counts[roll - 2]++; // for each count in rolls, it adds one the the corresponding 'bucket'
        }
        //percentages and printing histogram
        for (int i = 0; i < counts.Length; i++)
        {
            int totalRolls = rolls.Length;
            int percent = counts[i] * 100 / totalRolls; //divides up counts per bucket to be 1 * is about 1%
            
            // prints for that bucket
            Console.Write($"{(i+2),2}:");
            for (int x = 0; x < percent; x++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");

    }
}
class Simulate() //class initated
{
    public static int[] Rolls(int userInput) //public rolls class, takes user input 
    {
        Random rnd = new Random(); // new random object
        int[] rolls= new int[userInput]; //sets rolls to be the size of userinput
        for (int i = 0; i < userInput; i++)
        {
            rolls[i] = rnd.Next(1, 7) + rnd.Next(1, 7); // Takes two rolls of 1-7 and adds them together. 
        }
        
        return rolls;
    }
}