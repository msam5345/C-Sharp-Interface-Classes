//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

IDog dog1 = new Dog();
dog1.Name = "Haseeb";
Console.WriteLine(dog1.Name);
dog1.Bark();
ICat cat1 = new Cat();
cat1.Meow();

interface IDog
{
    public string Name { get; set; }
    void Bark();
}

interface ICat
{
    void Meow();
}
class Dog : IDog
{
    public string Name { get; set; }
    public void Bark()
    {
        Console.WriteLine("Dog is barking");
            }
}

class Cat : ICat
{
    public void Meow()
    {
        Console.WriteLine("Cat is meowing");
    }
}