namespace AnimalCategories
{
    public class Dog : Animal
    {
        // Дополнительное свойство
        public string Breed { get; set; }

        // Конструктор
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        // Переопределённый метод GetInfo()
        public override string GetInfo()
        {
            // Сначала вызываем базовую реализацию, потом добавляем своё
            return base.GetInfo() + $", Порода: {Breed}";
        }
    }
}