namespace advanced_C01.route;

class Program
{
    static void Main(string[] args)
    {
        //Q1: What is a generic class? Why use generics?

        //      What it is: A generic class is a class defined with one or more type parameters (placeholders like <T>) that allow it to work with any data type specified when the class is instantiated.
        //      Why use generics:
        // 1-Code Reusability: Write a single class or method once and reuse it for different data types.
        // 2- Type Safety: Errors are caught at compile time rather than runtime.
        // 3- Performance: Eliminates the need for boxing/unboxing (converting between value types and object) and casting.


        #region q15
//Q15 What is covariance? Explain the 'out' keyword.

            // Covariance: Enables you to use a more derived type than originally specified. For example, assigning an IEnumerable<Dog> to an IEnumerable<Animal>.
            // The out keyword: Placed before a generic type parameter in an interface or delegate (e.g., interface IProducer<out T>). It guarantees to the compiler that T is only returned (output) from methods and never accepted as an input parameter, ensuring type safety.

        

        #endregion

        #region q16

        
       // Q16 What is contravariance? Explain the 'in' keyword.

            // Contravariance: Enables you to use a more generic (less derived) type than originally specified. For example, assigning an Action<Animal> to an Action<Dog>.
            //  The in keyword: Placed before a generic type parameter in an interface or delegate (e.g., interface IConsumer<in T>). It guarantees that T is only passed in as an input parameter to methods and never returned as an output.


        #endregion

        #region q18

        
        // Q18 How do static members work in generic types?
        //
        //     Separate Copy Per Constructed Type: Each closed generic type gets its own independent copy of static fields and properties.
        //     For example, Box<int>.Count and Box<string>.Count are stored separately in memory and do not share values. Only Box<int> instances share the same static member with other Box<int> instances.


        #endregion

        //q20
        
        var container = new Container<string>();
        container.Add("Route Academy");
        Console.WriteLine(container.Get(0));


        int x = 10, y = 20;
        Helper.Swap(ref x, ref y);
        Console.WriteLine($"Max: {Helper.FindMax(x, y)}");

// Cache
        var cache = new Cache<string, string>();
        cache.Add("User1", "Ahmed", TimeSpan.FromSeconds(5));
        Console.WriteLine(cache.Get("User1"));

    }
}