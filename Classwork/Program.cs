 void Bolunme()
{

    Console.Write("Ededi daxil edin: ");
    int n = Convert.ToInt32(Console.ReadLine());

    if (n % 21 == 0)
    {
        Console.WriteLine($"Eded 3-e ve 7-e bolunur");
    }
    else
    {
        Console.WriteLine($"Eded 3-e ve 7-e bolunmur");
    }
}
Bolunme();