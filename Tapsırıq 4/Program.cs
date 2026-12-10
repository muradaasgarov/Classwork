void SadeVeMurekkeb()
{
    Console.Write("Ededi daxil edin: ");
    int n = Convert.ToInt32(Console.ReadLine());

    if (n < 2)
    {
        Console.WriteLine("Eded ne sade, ne de murekkebdir");
        return;
    }

    bool sadedir = true;

    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0)
        {
            sadedir = false;
            break;
        }
    }

    if (sadedir)
    {
        Console.WriteLine("Eded sadedir");
    }
    else
    {
        Console.WriteLine("Eded murekkebdir");
    }
}
SadeVeMurekkeb();