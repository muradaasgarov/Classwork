void CutEdedlerinCemi()
{
    Console.Write("Massivin olcusunu daxil edin: ");
    int olcu = Convert.ToInt32(Console.ReadLine());

    int[] massiv = new int[olcu];

    for (int i = 0; i < olcu; i++)
    {
        Console.Write($"{i + 1}-ci elementi daxil edin: ");
        massiv[i] = Convert.ToInt32(Console.ReadLine());
    }

    int cem = 0;

    for (int i = 0; i < olcu; i++)
    {
        if (massiv[i] % 2 == 0)
        {
            cem += massiv[i];
        }
    }

    Console.WriteLine($"Cut ededlerin cemi: {cem}");
}
CutEdedlerinCemi();