using System;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //шаг 6
            int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            int res = 0;
            foreach (int i in numbers)
            {
                if (i > 0)
                    res++;
            }
            Console.WriteLine(res);
            int count = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > 0)
                {
                    count += 1;
                }
            }
            Console.WriteLine(count);
            int len = numbers.Length - 1;
            count = 0;
            while (len >= 0)
            {
                if (numbers[len] > 0)
                {
                    count += 1;
                }
                len -= 1;
            }
            Console.WriteLine(count);
            //задание 1
            string[] objects = ["sword", "shield", "potion", "sword", "potion", "potion"];
            //задание 2
            int[] mas = [10, 20, 15, 30, 25];
            int resl = 0;
            foreach (int i in mas)
            {
                resl += i;
            }
            Console.WriteLine(resl);
            //задание 3
            int max = 0;
            int[] mas3 = [1, 3, 7, 2, 5];
            foreach (int i in mas3)
            {
                if(i > max)
                {
                    max = i;
                }
            }
            Console.WriteLine(max);
            //задание 4
            res = 0;
            resl = 0;
            int[] mas4 = [1, 2, 3, 4, 5];
            foreach(int i in mas4)
            {
                if (i % 2 == 0)
                {
                    res += 1;
                }
                else
                {
                    resl += 1;
                }
            }
            Console.WriteLine($"{res} {resl}");

            //задание 5
            int[] mas5 = [120, 95, 110, 105, 100];
            int min = mas5[0];
            foreach (int i in mas5)
            {
                if (i < min)
                {
                    min = i;
                }
            }
            Console.WriteLine(min);
            //задание 6
            res = 0; resl = 0;
            string[] mas6 = ["win", "loss", "win", "win", "loss"];
            foreach (string i in mas6)
            {
                if (i == "win")
                {
                    res += 1;
                }
                else
                {
                    resl += 1;
                }
            }
            Console.WriteLine($"{res} {resl}");
            //заадние 7
            res = 0;
          
            int[] mas7 = [15, 20, 25, 30, 10];
            int sra = mas7.Length;
            foreach (int i in mas7)
            {
                res += i;
            }
            Console.WriteLine($"{res / sra}");
            //задание 8
            int k = 0;
            string[] mas8 = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            
            foreach (string i in mas8)
            {
                if (i == "Ласточка"){
                    mas8[k] = "Кошка";
                }
                Console.Write($"{mas8[k]} ");         
                k += 1;  
            }
            Console.WriteLine();

            //задание 9
            string[] mas91 = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            string[] mas92 = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
            for (int i = 0; i < mas91.Length; i++)
            {
                for (int j = 0; j < mas92[i].Length; j++)
                {
                    if (i == j)
                    {
                        Console.WriteLine($"{mas92[j]}: {mas91[i]}");
                    }
                }
            }

        }
    }
}
