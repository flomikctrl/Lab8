namespace AnimalCategories
{
    public class Cat : Animal
    {
        public string Toy { get; set; }

        public Cat(string name, int age, string toy) : base(name, age)
        {
            Toy = toy;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Любимая игрушка: {Toy}";
        }
    }
}