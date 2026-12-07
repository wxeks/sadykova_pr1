namespace CEConsole;

public static class ConsoleInput
{
       public static int ReadInt(string prompt)
    {
        Console.Write(prompt);

        int result;

        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите целое число.");
            Console.Write(prompt);
        }

        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);

        while (true)
        {
            string? answer = Console.ReadLine()?.Trim().ToLower();

            if (answer == "y" || answer == "yes" ||
                answer == "да" || answer == "д")
                return true;

            if (answer == "n" || answer == "no" ||
                answer == "нет" || answer == "н")
                return false;

            Console.WriteLine("Введите y/n, yes/no, да/нет или д/н.");
            Console.Write(prompt);
        }
    }
}