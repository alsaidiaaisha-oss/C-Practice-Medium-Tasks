namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           /* Console.WriteLine("Enter month number (1-12):");
            int month = Convert.ToInt32(Console.ReadLine());

            if (month < 1 || month > 12)
            {
                Console.WriteLine("Invalid month number");
            }

            else
            {
                switch (month)
                {
                    case 12:
                    case 1:
                    case 2:

                        Console.WriteLine("Winter");
                       break;


                    case 3:
                    case 4:
                    case 5:

                        Console.WriteLine("Spring");
                        break;


                    case 6:
                    case 7:
                    case 8:
                        Console.WriteLine("Summer");
                        break;

                    case 9:
                    case 10:
                    case 11:
                        Console.WriteLine("Autumn");
                        break;


                }
            }

            Console.ReadLine();*/




            //task5//
            Console.WriteLine("Please enter a positive number N:");
            int N = Convert.ToInt32(Console.ReadLine());

            int evenSum = 0;
            int oddSum = 0;

            for (int i = 1; i <= N; i++)
            {
                if (i % 2 == 0)
                {
                    evenSum += i;
                }
                else
                {
                    oddSum += i;
                }
            }
            Console.WriteLine("Sum of even numbers = " + evenSum);
            Console.WriteLine("Sum of odd numbers = " + oddSum);

        }





       //task6//


    }
}
