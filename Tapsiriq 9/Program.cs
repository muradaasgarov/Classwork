void ElementElaveEt()
{
    Console.Write("Massivin olcusunu daxil edin: ");
    int olcu = Convert.ToInt32(Console.ReadLine());

    int[] nums = new int[olcu];

    for (int i = 0; i < olcu; i++)
    {
        Console.Write($"{i + 1}-ci elementi daxil edin: ");
        nums[i] = Convert.ToInt32(Console.ReadLine());
    }

    Console.Write("Elave edilecek ededi daxil edin: ");
    int eded = Convert.ToInt32(Console.ReadLine());

    Elave(ref nums, eded);

    Console.WriteLine("Yeni massiv:");
    for (int i = 0; i < nums.Length; i++)
    {
        Console.Write(nums[i] + " ");
    }
}

void Elave(ref int[] massiv, int eded)
{
    int[] yeni = new int[massiv.Length + 1];

    for (int i = 0; i < massiv.Length; i++)
    {
        yeni[i] = massiv[i];
    }

    yeni[yeni.Length - 1] = eded;

    massiv = yeni;
}

ElementElaveEt();