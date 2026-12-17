namespace UnionType002
{
    /// <summary>
    /// 這個範例展示 Union 的最簡便用法以及避免 UnionType001 範例使用 object 的缺點
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Dog("Rex");
            Console.WriteLine($"My pet's name is: {GetPetName(pet)}");
            pet = default;
            Console.WriteLine(pet is null);

            //正如 Nullable<T>， 你會檢查變數是否為 null，而不是檢查其 Value 屬性 
            int? number = default;
            Console.WriteLine(number is null);
        }

        /// <summary>
        /// 註解某一個 case type 會發出 CS8509 警告
        /// </summary>
        /// <param name="pet"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        static string GetPetName(Pet pet) => pet switch
        {
            Cat cat => cat.Name,
            Dog dog => dog.Name,
            Bird bird => bird.Name,
            null => throw new ArgumentException("Unknown pet type", nameof(pet))
        };
    }


    public record Cat(string Name);
    public record Dog(string Name);
    public record struct Bird(string Name);

    /// <summary>
    /// 最簡單的 Union Type 實作方式，這是個 struct 
    /// </summary>
    public union Pet(Cat, Dog, Bird);
}
