

// Task 1

int[] fibonacciArray = new int[10];

for (int i = 0; i < fibonacciArray.Length; i++)
{
    if (i < 2)
    {
        fibonacciArray[i + 1]++;
    }
    else
    {
        fibonacciArray[i] = fibonacciArray[i - 2] + fibonacciArray[i - 1];
    }

    Console.WriteLine(fibonacciArray[i]);
}

//Task 2

int[] array = new int[20];

for (int i = 0; i < array.Length; i++)
{
    array[i]++;
    array[i] = array[i] + i;
    if (array[i] % 2 == 0)
    {
        Console.WriteLine(array[i]);
    }
}

//Task 3

int[][] array2 = new int[5][] { new int[10], new int[10], new int[10], new int[10], new int[10] };

for (int i = 0; i < array2.Length; i++)
{
    for (int j = 0; j < array2[i].Length; j++)
    {
        array2[i][j] = (i + 1) * (j + 1);
        Console.WriteLine(" " + (i + 1) + " * " + (j + 1) + " = " + array2[i][j]);
    }

}

//Task 4

string password = "qwerty";
string input;

do
{
    Console.WriteLine("Enter password");
    input = Console.ReadLine();
}
while (password != input);
{
    Console.WriteLine("Acces");
}
