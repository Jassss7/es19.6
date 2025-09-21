// See https://aka.ms/new-console-template for more information
using System.Collections;

ArrayList età = new ArrayList();
int n;
for (int i = 0; i < 10; i++)
{
    while (!int.TryParse(Console.ReadLine(), out n))
    {
        Console.WriteLine("error");
    }
    età.Add(n);
}
int indice = 0;
foreach (int eta in età)
{
    indice++;
    if (eta >= 18)
    {
        Console.WriteLine($"{eta},{indice}");
    }
}


