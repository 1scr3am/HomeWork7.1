enum DayOfWeekEnum
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Array: ");
        Random rand = new();

        // Створити масив із 10 елементів типу int
        int[] arr = new int[10];

        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rand.Next(-10, 11);
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();

        Console.WriteLine("Elements with a paired index: ");
        for (int i = 0; i < arr.Length; i++)
        {
            if (i % 2 == 0)
                Console.Write(arr[i] + " ");
        }
        Console.WriteLine();

        // Визначити, чи вірно, що сума елементів масиву з пункту 1 є невід'ємне число
        int sum = 0;
        foreach (int x in arr)
            sum += x;

        Console.WriteLine("Sum: " + sum);
        Console.WriteLine(sum >= 0
            ? "The sum is an integer."
            : "The sum is a negative number.");

        // Таблиця множення 9x9
        int[,] table = new int[9, 9];
        Console.WriteLine("\nmultiplication table 9x9:");
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                table[i, j] = (i + 1) * (j + 1);
                Console.Write(table[i, j].ToString().PadLeft(4));
            }
            Console.WriteLine();
        }

        // Двовимірний масив 5x5
        int[,] matrix = new int[5, 5];

        int max = int.MinValue;
        int min = int.MaxValue;
        int maxRow = 0, maxCol = 0;
        int minRow = 0, minCol = 0;

        Console.WriteLine("\nArray 5x5:");
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                matrix[i, j] = rand.Next(-50, 51);
                Console.Write(matrix[i, j].ToString().PadLeft(4));

                if (matrix[i, j] > max)
                {
                    max = matrix[i, j];
                    maxRow = i;
                    maxCol = j;
                }

                if (matrix[i, j] < min)
                {
                    min = matrix[i, j];
                    minRow = i;
                    minCol = j;
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Max element: {max}");
        Console.WriteLine($"CoordMax: [{maxRow}, {maxCol}]");
        Console.WriteLine($"Min element: {min}");
        Console.WriteLine($"CoordMin: [{minRow}, {minCol}]");

        // Enum і день тижня
        Console.WriteLine("\nEnter the number of days:");
        int days = int.Parse(Console.ReadLine());

        DayOfWeekEnum resultDay = (DayOfWeekEnum)(days % 7);

        Console.WriteLine("Result: " + resultDay);
    }
}
