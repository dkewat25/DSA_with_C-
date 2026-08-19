using System;

Console.Write("Enter N: ");
int N = Convert.ToInt32(Console.ReadLine());

int result = CountDigits(N);

Console.WriteLine(result);

static int CountDigits(int N)
{
    int digit = 0;
    int temp = N;

    while (temp > 0)
    {
        digit++;
        temp = temp / 10;
    }

    return digit;
}