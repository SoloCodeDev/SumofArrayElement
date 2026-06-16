namespace SumofArrayElement
{
    public class Program
    {
        static void Main(string[] args)
        {
          Program program = new Program();
            program.Run();
        }

        public int FindSum(int[] arr)
        {
            int total = 0;
            foreach (int num in arr)
            {
                total += num;
            }
            return total;
        }
       public double FindAverage(int[] arr)
       {
            int sum = FindSum(arr);
            return (double)sum / arr.Length;

       }

        public void Run()
        {
            Console.Write("Enter the number of elements in the Arry: ");
            int n;

            while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Invalid Input. please enter a posite integer");
            }

            int[] array = new int[n];
            
            for(int i = 0; i < n; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                while(!int.TryParse(Console.ReadLine(), out array[i]))
                {
                    Console.Write($"Invalid input. Please enter an integer for element {i + 1}");

                }
            }

            int sum = FindSum(array);
            double average =FindAverage(array);

            Console.WriteLine($"\nSum of all element: {sum}");
            Console.WriteLine($"Average of all elements: {average/4}");

        }
    }
}
