void BosluqlariSil()
{
    Console.Write("Metni daxil edin: ");
    string name = Console.ReadLine();

    Temizle(ref name);

    Console.WriteLine($"Netice: \"{name}\"");
}

void Temizle(ref string metn)
{
    metn = metn.Replace(" ", "");
}

BosluqlariSil();