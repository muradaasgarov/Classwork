void TekEdedler()
{
    Console.Write("n ededini daxil edin: ");
    int n = Convert.ToInt32(Console.ReadLine());

    Console.Write("m ededini daxil edin: ");
    int m = Convert.ToInt32(Console.ReadLine());

    int say = 0;

    for (int i = n + 1; i < m; i++)
    {
        if (i % 2 != 0)
        {
            say++;
        }
    }

    Console.WriteLine($"n ve m arasindaki tek ededlerin sayi: {say}");
}
TekEdedler();