using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DZ_modul_12_part_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Задание 1
            //Для двух массивов стран реализуйте следующие запросы:

            //            Получить разницу двух массивов(элементы первого массива, которых нет во втором);
            //            Получить пересечение массивов(элементы, которые являются общими в обоих массивах);
            //            Получить объединение массивов(элементы обоих массивов без наличия дубликатов);
            //            Получить содержимое первого массива без повторений.

            //string[] country1 = { "Франция", "Германия", "Бельгия", "Словакия", "Бразилия", "Африка", "Италии", "Бельгия", "Франция" };
            //string[] country2 = { "Франция", "Германия", "Бельгия", "Словакия", "Украина", "Япония" };

            //var difference = country1.Except(country2).ToArray();

            //Console.WriteLine("Разница между двумя массивами стран:");
            //Console.WriteLine(string.Join(", ", difference));
            //Console.WriteLine();

            //var intersection = country1.Intersect(country2).ToArray();

            //Console.WriteLine("Пересечение между двумя массивами стран:");
            //Console.WriteLine(string.Join(", ", intersection));
            //Console.WriteLine();

            //var union = country1.Union(country2).ToArray();

            //Console.WriteLine("Объединение без наличия дубликатов из двух массивов стран:");
            //Console.WriteLine(string.Join(", ", union));
            //Console.WriteLine();

            //var without_repetitions = country1.GroupBy(c => c).Select(g => g.First()).ToArray();

            //Console.WriteLine("Массив без наличия дубликатов:");
            //Console.WriteLine(string.Join(", ", without_repetitions));
            //Console.WriteLine();

            //Задание 2
            //Создайте пользовательский тип Устройство. Нужно хранить такие харак­те­рис­тики:

            //Название устройства;
            //            Производитель устройства;
            //            Стоимость.
            //Для двух массивов устройств реализуйте операции:

            //Разница массивов;
            //            Пересечение массивов;
            //            Объединение массивов.
            //Критерий для проведения операций — производитель устройства.

            Device[] devices1 = 
                { 
                new Device("Смартфон", "Samsung", 15000), 
                new Device("Ноутбук", "Lenovo", 27000),
                new Device("Ноутбук", "HP", 25000),
                new Device("Монитор", "LG", 8000),
                new Device("Монитор", "LG", 6500) 
                };

            Device[] devices2 = 
            {
                new Device("Смартфон", "Samsung", 15000),
                new Device("Монитор", "LG", 8000),
                new Device("Ноутбук", "Lenovo", 27000),
                new Device("Планшет", "Apple", 30000)
            };

            var Device_Except = devices1.Except(devices2,new ComparerDevice()).ToArray();

            Console.WriteLine("Разница между двумя массивами устройств:");
            Console.WriteLine(string.Join("\n\n", Device_Except.Select(d => d)));
            Console.WriteLine();


            var Device_Intersect = devices1.Intersect(devices2, new ComparerDevice()).ToArray();

            Console.WriteLine("Пересечение между двумя массивами устройств:");
            Console.WriteLine(string.Join("\n\n", Device_Intersect.Select(d => d)));
            Console.WriteLine();


            var Device_Concat1 = devices1.Concat(devices2).Distinct(new ComparerDevice()).ToArray();
            var Device_Concat2 = devices1.Concat(devices2).DistinctBy(d => new {d.Manufacturer , d.Name, d.Price } ).ToArray();

            Console.WriteLine("Объединение два массива устройств:");
            Console.WriteLine(string.Join("\n\n", Device_Concat2.Select(d => d)));
            Console.WriteLine();

            //Задание 3
            //Создайте пользовательский тип Телефон. Необходимо хранить такую инфор­мацию:

            //Название телефона;
            //            Производитель;
            //            Цена;
            //            Дата выпуска.
            //Для массива телефонов выполните следующие задания, используя агрегатные операции из LINQ:

            //Посчитайте количество телефонов;
            //            Посчитайте количество телефонов с ценой больше 100;
            //            Посчитайте количество телефонов с ценой в диапазоне от 400 до 700;
            //            Посчитайте количество телефонов конкретного производителя;
            //            Найдите телефон с минимальной ценой;
            //            Найдите телефон с максимальной ценой;
            //            Отобразите информацию о самом старом телефоне;
            //            Отобразите информацию о самом свежем телефоне;
            //            Найдите среднюю цену телефона.

            Phone[] phones = 
            {
                new Phone("Galaxy S21", "Samsung", 799.99m, new DateTime(2021, 1, 14)),
                new Phone("iPhone 12", "Apple", 999.99m, new DateTime(2020, 10, 23)),
                new Phone("iPhone 12", "Apple", 999.99m, new DateTime(2020, 10, 23)),
                new Phone("Pixel 5", "Google", 699.99m, new DateTime(2020, 10, 15)),
                new Phone("Galaxy S21", "Samsung", 799.99m, new DateTime(2021, 1, 14)),
                new Phone("Xperia 5 II", "Sony", 949.99m, new DateTime(2020, 9, 17)),
                new Phone("iPhone 13", "Apple", 1099.99m, new DateTime(2021, 9, 24)),
                new Phone("iPhone 13", "Apple", 1099.99m, new DateTime(2021, 9, 24)),
                new Phone("Xiaomi Redmi 11", "Xiaomi", 200.99m, new DateTime(2020, 4, 11)),
                new Phone("Poco C75", "Poco", 120.99m, new DateTime(2021, 2, 20))
            };

            var count_phone = phones.Count();
            var count_phone_price_100 = phones.Count(p => p.Price > 100);
            var count_phone_price_700 = phones.Count(p => p.Price >= 400 && p.Price <= 700);
            string manuf = "Apple";
            var count_phone_manuf = phones.Count(p => p.Manufacturer == manuf);
            var find_phone_min = phones.OrderByDescending(p => p.Price);
            var find_phone_max = phones.OrderBy(p => p.Price);
            var find_phone_oldest = phones.OrderBy(p => p.ReleaseDate);
            var find_phone_youngest = phones.OrderByDescending(p => p.ReleaseDate);
            var find_phone_average = phones.Average(p => p.Price);
            var find_phone_info_average = phones.OrderBy(p => Math.Abs(p.Price - find_phone_average));
            Console.WriteLine("Количество телефонов " + count_phone);
            Console.WriteLine("Количество телефонов с ценой больше 100 " + count_phone_price_100);
            Console.WriteLine("Количество телефонов с ценой в диапазоне от 400 до 700 " + count_phone_price_700);
            Console.WriteLine("Количество телефонов конкретного производителя " + count_phone_manuf);
            Console.WriteLine("Телефон с минимальной ценой " + find_phone_min.First());
            Console.WriteLine("Телефон с максимальной ценой " + find_phone_max.First());
            Console.WriteLine("Информацию о самом старом телефоне " + find_phone_oldest.First());
            Console.WriteLine("Информацию о самом свежем телефоне " + find_phone_youngest.First());
            Console.WriteLine("Информацию о средней цене телефона " + find_phone_average + "\nТелефон ближайший к средней цене" + find_phone_info_average.First() );

            //Задание 4
            //Добавьте к третьему заданию новую функциональность:

            //Отобразите пять самых дорогих телефонов;
            //            Отобразите пять самых дешевых телефонов;
            //            Отобразите три самых старых телефона;
            //            Отобразите три самых новых телефона.
            //Для реализации задания используйте семейство методов Skip, Take.

            var find_phone_info_max = find_phone_max.Take(5);
            var find_phone_info_min = find_phone_min.Take(5);
            var find_phone_info_oldest = find_phone_oldest.Take(3);
            var find_phone_info_youngest = find_phone_youngest.Take(3);

            Console.WriteLine("Пять самых дорогих телефонов " + string.Join("\n\n", find_phone_info_max));
            Console.WriteLine("Пять самых дешевых телефонов " + string.Join("\n\n", find_phone_info_min));
            Console.WriteLine("Три самых старых телефона " + string.Join("\n\n", find_phone_info_oldest));
            Console.WriteLine("Три самых новых телефона " + string.Join("\n\n", find_phone_info_youngest));

            //Задание 5
            //Добавьте к третьему заданию новую функциональность:

            //Отобразите статистику по количеству телефонов каждого производителя.Например: Sony — 3, Samsung — 4, Apple — 5 и т.д.
            //Отобразите статистику по количеству моделей телефонов. Например: IPhone 13 — 12, IPhone 10 — 11, Galaxy S22 — 8.
            //Отобразите статистику телефонов по годам.Например: 2021 — 10, 2022 — 5, 2019 — 3.

            var count_phone_one_manuf = phones.GroupBy(p => p.Manufacturer).ToDictionary(g => g.Key, g => g.Count());
            var count_phone_one_model = phones.GroupBy(p => p.ModelName).ToDictionary(g => g.Key, g => g.Count());
            var count_phone_one_year = phones.GroupBy(p => p.ReleaseDate.Year).ToDictionary(g => g.Key, g => g.Count());

            Console.WriteLine("Статистика по количеству телефонов каждого производителя ");
            foreach(var it in count_phone_one_manuf)
            {
                Console.WriteLine($"{it.Key} - {it.Value}");
            }
            Console.WriteLine("Статистика по количеству моделей телефонов ");
            foreach (var it in count_phone_one_model)
            {
                Console.WriteLine($"{it.Key} - {it.Value}");
            }
            Console.WriteLine("Статистика по количеству телефонов по годам ");
            foreach (var it in count_phone_one_year)
            {
                Console.WriteLine($"{it.Key} - {it.Value}");
            }
        }
    }
}
