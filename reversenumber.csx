using System;

int n=123;
int result=reverse(n);
Console.WriteLine(result);

int reverse(int num)
{
    int temp=num;
    int rev=0,rem;
    while (temp > 0)
    {
        rem=temp%10;
        rev = (rev*10)+rem;
        temp=temp/10;

    }
    return rev;
}