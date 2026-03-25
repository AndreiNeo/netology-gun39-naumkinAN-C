
if(!Int32.TryParse(Console.ReadLine(),out var a))
{
    Console.WriteLine("Not a number");
    return;
}

if (!Int32.TryParse(Console.ReadLine(), out var b))
{
    Console.WriteLine("Not a number");
    return;
}

var s = Console.ReadLine();

if (s.Length == 0 || s.Length >1)
{
    Console.WriteLine("Wrong sign");
    return ;
}

switch (s[0])
{
    case '&':
        Console.WriteLine("Result in decimal system " + (a & b));
        Console.WriteLine("Result in binary system " + Convert.ToString(a & b,2));
        Console.WriteLine("Result in hexadecimal system " + Convert.ToString(a & b, 16));
        break;
    case '|':
        Console.WriteLine("Result in decimal system " + (a | b));
        Console.WriteLine("Result in binary system " + Convert.ToString(a | b, 2));
        Console.WriteLine("Result in hexadecimal system " + Convert.ToString(a | b, 16));
        break;
    case '^':
        Console.WriteLine("Result in decimal system " + (a ^ b));
        Console.WriteLine("Result in binary system " + Convert.ToString(a ^ b, 2));
        Console.WriteLine("Result in hexadecimal system " + Convert.ToString(a ^ b, 16));
        break;
        default:
        Console.WriteLine("Wrong sign");
        break;
}

