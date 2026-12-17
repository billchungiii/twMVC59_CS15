using System.Runtime.CompilerServices;

namespace UnionType003
{
    /// <summary>
    /// 這個範例展示如何自訂 Union Type
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Dog("Rex");
            Console.WriteLine($"My pet's name is: {pet.Name}");         
        }

        
    }

    public record Cat(string Name);
    public record Dog(string Name);
    public record struct Bird(string Name);

    /// <summary>
    /// 自訂的情境可以是 struct Pet 或 class Pet
    /// [Union] attribute 會自動產生 switch pattern 的程式碼
    /// IUnion interface 會提供 Value property 來存取實際的物件 (不一定需要實作此介面)
    /// 和一般型別相同，可以在內部定義成員
    /// </summary>
    [Union]
    public struct Pet : IUnion
    {        
        public Pet(Cat cat) => Value = cat;
        public Pet(Dog dog) => Value = dog;
        public Pet(Bird bird) => Value = bird;
        public object? Value { get; }


        /// <summary>
        /// 自訂的情形下就可以建立任何符合語言規格的成員
        /// </summary>
        public string Name => this switch
        {
            Cat cat => cat.Name,
            Dog dog => dog.Name,
            Bird bird => bird.Name,
            null => throw new ArgumentException("Unknown pet type", nameof(Value))
        };
    }
}
