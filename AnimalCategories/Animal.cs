using System;

namespace AnimalCategories
{
    public class Animal
    {
        private string _name;
        private int _age;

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

        public Animal(string name, int age)
        {
            if (name == null)
                Name = "Неизвестно";
            else
                Name = name;
            
            Age = age;
        }

        public virtual string GetInfo()
        {
            return $"Имя: {Name}, Возраст: {Age} лет";
        }
    }
}