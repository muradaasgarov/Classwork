void MassiviKvadrataYukselt()
{
    Console.Write("Massivin olcusunu daxil edin: ");
    int olcu = Convert.ToInt32(Console.ReadLine());

    int[] massiv = new int[olcu];

    for (int i = 0; i < olcu; i++)
    {
        Console.Write($"{i + 1}-ci elementi daxil edin: ");
        massiv[i] = Convert.ToInt32(Console.ReadLine());
    }

    Kvadratlar(massiv);

    Console.WriteLine("Kvadratlar:");
    for (int i = 0; i < olcu; i++)
    {
        Console.Write(massiv[i] + " ");
    }
}

void Kvadratlar(int[] massiv)
{
    for (int i = 0; i < massiv.Length; i++)
    {
        massiv[i] = massiv[i] * massiv[i];
    }
}

MassiviKvadrataYukselt();