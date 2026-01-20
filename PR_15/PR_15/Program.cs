using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_15
{
    internal class Program
    {
        struct Hotel
        {
            static uint GetUserNumber(string line)
            {
                while (true) 
                { 
                    Console.WriteLine(line);
                    string input = Console.ReadLine();
                    if (UInt32.TryParse(input, out uint number) & input != null)
                        return number;
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный ввод");
                        Console.ResetColor();
                    }
                }
            }
            static DateTime GetUserDateTime(string line)
            {
                {
                    Console.WriteLine(line);
                    string input = Console.ReadLine();
                    if (DateTime.TryParse(input, out DateTime result))
                        return result;
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный ввод");
                        Console.ResetColor();
                    }
                }
                while (true) ;
            }
            string name;
            uint typeName;
            DateTime dateOfEntry;
            DateTime dateOfOut;
            uint nights;
            public Hotel(string name, uint typeName, DateTime timeOfEntry, DateTime timeOfOut, uint nights)
            {
                this.name = name;
                this.typeName = typeName;
                this.dateOfEntry = timeOfEntry;
                this.dateOfOut = timeOfOut;
                this.nights = nights;

            }
            public void InputFromKeyboard()
            {
                Console.WriteLine("=== Бронирование отеля ===");
                while (String.IsNullOrEmpty(name))
                {
                    Console.Write("Введите имя гостя: ");
                    name = Console.ReadLine();
                }
                do {
                    typeName = GetUserNumber("Введите тип номера:\n1 - Классический(500р./ночь)\n2 - Люкс(1000р./ночь)\n3 - Президентский(1500р./ночь)");
                    if (typeName != 1 & typeName != 2 & typeName != 3)
                        Console.WriteLine("Такого типа не существует");
                }
                while (typeName != 1 & typeName != 2 & typeName != 3);
                dateOfEntry = GetUserDateTime("Введите дату заезда: ");
                dateOfOut = GetUserDateTime("Введите дату выезда: ");
                nights = GetUserNumber("Введите сколько ночей: ");  
            }

            public void OutputAboutHotel()
            {
                Console.WriteLine("\nИнформация о госте:" +
                    $"\nИмя:{name}" +
                    $"\nТип номера:{typeName}" +
                    $"\nДата заезда:{dateOfEntry}" +
                    $"\nДата выезда:{dateOfOut}" +
                    $"\nКол-во ночей:{nights}");
                Console.WriteLine($"Итоговая цена:{nights*typeName*500}");
            }
            public void Random()
            {
                Random rnd = new Random();
                int prodlenie = rnd.Next(1 , 4);
                Console.WriteLine($"Добавилось {prodlenie} ночей");
                nights += (uint) prodlenie;
                dateOfOut += new TimeSpan(prodlenie);
            }
        }
        static void Main(string[] args)
        {
            Console.Clear();
            //uint posetiteli = GetUserNumber("Сколько посетителей будет?: ");
            //Hotel hotel = new Hotel("Вадимка", 3, DateTime.UtcNow, DateTime.Now, 3);
            //hotel.OutputAboutHotel();
            Hotel hotel = new Hotel();
            hotel.InputFromKeyboard();
            hotel.Random();
            hotel.OutputAboutHotel();
            Console.ReadKey();
        }
    }
}

