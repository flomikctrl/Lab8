using System;

namespace AnimalCategories
{
    public class Animal
    {
        // Поля
        private string _name;
        private int _age;

        // Свойства
        public string Name
        {
            get { return _name; }
            set
            {
                if (value == null)
                    _name = "Неизвестно";
                else
                    _name = value;
            }
        }

        public int Age
        {
            get { return _age; }
            set { _age = value; }
        }

        // Конструктор (пункт 5: проверка на null)
        public Animal(string name, int age)
        {
            if (name == null)
                Name = "Неизвестно";
            else
                Name = name;
            
            Age = age;
        }

        // Виртуальный метод GetInfo()
        public virtual string GetInfo()
        {
            return $"Имя: {Name}, Возраст: {Age} лет";
        }
    }
}