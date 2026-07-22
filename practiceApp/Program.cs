// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// patterns

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (i == 0 || i == 4 || j == 0 || j == 4) Console.Write("*");
        else Console.Write(" ");
    }
    Console.WriteLine();
}

for(int i=0; i<5; i++)
{
    for(int j=0; j<=i; j++)
    {
        if (j == 0 || j == i || i == 4) Console.Write("*");
        else Console.Write(" ");
    }
    Console.WriteLine();
}

for(int i=1; i<=5; i++)
{
    for(int j=1; j<=i; j++)
    {
        Console.Write(j);
    }
    Console.WriteLine();
}

int num = 1;
for(int i=0; i<5; i++)
{
    for(int j=0; j<=i; j++)
    {
        Console.Write((num++) + " ");
    }
    Console.WriteLine();
}

char a = 'A';
for(int i=0; i<5; i++)
{
    for(int j=0; j<=i; j++)
    {
        if (j<=i) Console.Write(a++);
    }
    Console.WriteLine();
}