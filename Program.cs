
        Console.Write("Введите количество элементов в последовательности: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] numbers = new int[n];

        Console.WriteLine("Введите элементы последовательности:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"a{i + 1} = ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.Write("Введите число Z: ");
        int Z = Convert.ToInt32(Console.ReadLine());

        
        int r = 0;

        for (int i = 0; i < n; i++)
        {
            if (numbers[i] > Z)
            {
                numbers[i] = Z;
                r++;
            }
        }

        Console.WriteLine("Результат:");
        Console.Write("Измененная последовательность:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(numbers[i] + " ");
        }

        Console.Write($"Количество замен: {r}");
 