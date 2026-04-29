namespace AnimalCategories
{
    public class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        public override string GetInfo()
        {
            // Сначала вызываем базовую реализацию, потом добавляем своё
            return base.GetInfo() + $", Порода: {Breed}";
        }
    }
}