namespace Practice2.Task6.c
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            /* 
            6. Введите с клавиатуры строку произвольной длины и подсчитайте процент вхождения заданного символа в строку.
            c. строка и символ указываются через аргументы командной строки
            */

            Console.WriteLine("Программа подсчёта процента вхождения заданного символа в строку через аргументы:");

            if (args.Length > 0) // проверка наличия аргументов
            {
                Console.WriteLine("Аргументы командной строки:");
                foreach (string arg in args)
                {
                    Console.WriteLine(arg);
                }
            }
            else Console.WriteLine("Нет аргументов командной строки.");

            char symbol = Convert.ToChar(args[1]); //конвертируем 2й аргумент из типа string в char

            int i = 0, j = 0;
            foreach (char c in args[0]) 
                {
                if (c.Equals(symbol))
                {
                    i++;
                }
                j++;
            }
            double percent = (double) i * j / 100;

            Console.Write($"Количество символов {args[1]} в заданной строке: {i} из {j}, что составляет {percent}% от всех символов строки.");
        }
    }
}
