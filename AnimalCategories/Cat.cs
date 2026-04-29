namespace AnimalCategories
{
    public class Cat : Animal
    {
        // Дополнительное свойство
        public string Toy { get; set; }

        // Конструктор
        public Cat(string name, int age, string toy) : base(name, age)
        {
            Toy = toy;
        }

        // Переопределённый метод GetInfo()
        public override string GetInfo()
        {
            return base.GetInfo() + $", Любимая игрушка: {Toy}";
        }
    }
}