namespace ass_day_5_C__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Problem 1
             *  What is the purpose of the finally block?
             *  It ensures the execution of certain actions, whether or not an exception is obtained (resource cleaning - messages - file closing).
             --------------------------------------------------------------------------------------------
            try
            {
                Console.Write("Enter first number: ");
                int x = int.Parse(Console.ReadLine());

                Console.Write("Enter second number: ");
                int y = int.Parse(Console.ReadLine());

                int result = x / y;
                Console.WriteLine("Result = " + result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            finally
            {
                Console.WriteLine("Operation complete");
            }
            */

            /*
             * Problem 2
             *  How does int.TryParse() improve program robustness compared to int.Parse()? 
                Does not throw exceptions, Prevents program crashes , Increases robustness
            --------------------------------------------------------------------------------------
            static void TestDefensiveCode()
                {
                    int x, y;

                    do
                    {
                        Console.Write("Enter positive X: ");
                    } while (!int.TryParse(Console.ReadLine(), out x) || x <= 0);

                    do
                    {
                        Console.Write("Enter Y (>1): ");
                    } while (!int.TryParse(Console.ReadLine(), out y) || y <= 1);

                    Console.WriteLine("Result = " + (x / y));
                }
                     */


            /*
              * Problem 3
              * What exception occurs when trying to access Value on a null Nullable<T>? 
                InvalidOperationException
            -----------------------------------------------------------------------

            int? number = null;
            int value = number ?? 10;

            Console.WriteLine(value);

            if (number.HasValue)
                Console.WriteLine(number.Value);
            else
                Console.WriteLine("Number is null");
             */

            /* 
             * problem 4
             *Why is it necessary to check array bounds before accessing elements? 
              To avoid Runtime Errors and prevent program crashes.
             --------------------------------------------------------------------
             
            int[] arr = new int[5];

            try
            {
                Console.WriteLine(arr[7]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Index out of range");
            }

             */

            /*
             * problem 5
             *  How is the GetLength(dimension) method used in multi-dimensional arrays?
                The number of rows or columns is returned according to the dimension.
            ---------------------------------------------------------------------------

            int[,] matrix = new int[3, 3];

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    matrix[i, j] = int.Parse(Console.ReadLine());

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                int rowSum = 0, colSum = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    rowSum += matrix[i, j];
                    colSum += matrix[j, i];
                }
                Console.WriteLine($"Row {i}: {rowSum}, Column {i}: {colSum}");
            }


             */



            /*
             *  problem 6
             *  How does the memory allocation differ between jagged arrays and rectangular arrays?
                Jagged: Independent rows in memory
                Rectangular: A single connected block
            --------------------------------------------------------------------------------------
            int[][] jagged = new int[3][];

            jagged[0] = new int[2];
            jagged[1] = new int[4];
            jagged[2] = new int[3];

            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                    jagged[i][j] = int.Parse(Console.ReadLine());
            }

            foreach (var row in jagged)
            {
                foreach (var val in row)
                    Console.Write(val + " ");
                Console.WriteLine();
            }       
            */


            /*
             * problem 7
             * What is the purpose of nullable reference types in C#? 
                

             string? name = null;

            if (DateTime.Now.Second % 2 == 0)
                name = "Marwan";

            Console.WriteLine(name!);

              
             */

        }
    }
}
