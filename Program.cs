



//Массивы по заданию 1-4

int[] fibonacciArray = new int [8] { 0, 1, 1, 2, 3, 5, 8, 13 };
string[] arrayОfMonths = new string[12] {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
int[,] twoDimensionalArray = new int[3,3] { { 2, 3, 4 }, { 4, 9, 16 }, { 8, 27, 64 } };
double[][] jaggedArray = new double[3][] { new double[] { 1, 2, 3, 4, 5 }, new double[] { Math.PI, Math.E }, new double[] { Math.Log(1), Math.Log(10), Math.Log(100), Math.Log(1000) } };

//Массивы по заданию 5-6

int[] array = { 1, 2, 3, 4, 5 };
int[] array1 = { 7, 8, 9, 10, 11, 12, 13 };
Array.Copy(array, array1, 3);
//проверка копирования
Console.WriteLine("Test copy");
foreach (var n in array1)
    Console.WriteLine(n);

Array.Resize(ref array, 10);
//Проверка нового размера массива
Console.WriteLine("Test new array lengyt, new = " + array.Length);
