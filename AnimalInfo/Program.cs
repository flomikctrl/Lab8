using System;
using AnimalCategories;  // Подключаем нашу библиотеку

namespace AnimalInfo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Объект класса Animal ===");
            Animal basicAnimal = new Animal("Рекс", 4);
            Console.WriteLine(basicAnimal.GetInfo());
            Console.WriteLine();
            Console.WriteLine("=== Объект класса Dog ===");
            Dog myDog = new Dog("Бим", 3, "Немецкая овчарка");
            Console.WriteLine(myDog.GetInfo());
            Console.WriteLine();
            Console.WriteLine("=== Объект класса Cat ===");
            Cat myCat = new Cat("Мурзик", 2, "Клубок ниток");
            Console.WriteLine(myCat.GetInfo());
            Console.WriteLine();
            Console.WriteLine(new string('-', 50));
            Console.WriteLine();
            Console.WriteLine("=== Полиморфизм (Animal хранит Cat) ===");
            Animal polymorphAnimal = new Cat("Саймон", 5, "Лазерная указка");
            Console.WriteLine(polymorphAnimal.GetInfo());  // Вызовется метод из Cat
            Console.WriteLine();
            Console.WriteLine("=== Животное без имени ===");
            Animal noNameAnimal = new Dog(null, 1, "Дворняга");
            Console.WriteLine(noNameAnimal.GetInfo());
            Console.ReadKey();
        }
    }
}