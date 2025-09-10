namespace Topic_3___Basic_Inputs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string response;

            //Console.WriteLine("Say hello");
            //response = Console.ReadLine();
            //Console.WriteLine($"You said {response.Trim()}");
            //Console.WriteLine("You said " + response);
            //Console.WriteLine("Give me a number between 1 and 2");
            //double number = Convert.ToDouble(Console.ReadLine());
            //if (number > 1 && number < 2)
            //{
            //    Console.WriteLine($"{number} is between 1 and 2");
            //}
            //else
            //{
            //    Console.WriteLine("That is an invalid option");
            //}
            int number;
            Console.WriteLine("Enter a number:");
            if (Int32.TryParse(Console.ReadLine(), out number))

                Console.WriteLine("You chose " + number);
            else
                Console.WriteLine("That is an invalid option");

        }
    }
}
