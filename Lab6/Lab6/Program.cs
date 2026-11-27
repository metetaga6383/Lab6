class Animal
{

    public string Name;
    public int Age;

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
        Console.WriteLine("Animal Constructor");
    }


    public void Eat()
    {
        Console.WriteLine($"{Name} is eating.");
    }
    public virtual void MakeSound()
    {
        Console.WriteLine("Some Sound");
    }
}

class Dog : Animal
{
    public string Type;
    public Dog(string name, int age, string type) : base(name, age)
    {
        Type = type;
        Console.WriteLine("Dog Constructor");
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says woof woof!");
    }

    public void Fetch()
    {
        Console.WriteLine($"{Name} brings the ball back.");
    }
}

class Cat : Animal
{
    public Cat(string name, int age) : base(name, age)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says meow!");
    }
}

class Program
{
    static void Main(string[] args)
    {

        Dog dog = new Dog("Karabas", 3, "Kangal");
        dog.Eat();
        dog.MakeSound();
        dog.Fetch();
        Console.WriteLine($"{dog.Name} {dog.Type},{dog.Age} years old.");

        Cat cat = new Cat("Pamuk", 1);
        cat.Eat();
        cat.MakeSound();
        Console.WriteLine($"{cat.Name} is {cat.Age} years old.");

        Animal[] animal =
        {
            dog,
            cat
        };
    }
}