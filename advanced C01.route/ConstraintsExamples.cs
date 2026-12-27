namespace advanced_C01.route;

public class ConstraintsExamples
{
    // Q7: Struct Constraint
    //he where T : struct constraint restricts the type argument T
    //to be a non-nullable value type (such as int, double, bool, or custom structs).
    public class ValueHolder<T> where T : struct
    {
        public T Data { get; set; }
    }

// Q8: Class Constraint
//The where T : class constraint restricts the type argument T
//to be a reference type (such as a class, interface, delegate, or array).
    public class ReferenceHolder<T> where T : class
    {
        public T Data { get; set; }
    }

// Q9: new() Constraint
//The where T : new() constraint requires that the type argument T must have
//a public parameterless constructor, allowing the generic class or method to instantiate new T().
// 
    public class Factory<T> where T : new()
    {
        public T CreateInstance() => new T();
    }

// Q10: Interface Constraint
//• An interface constraint (where T : IInterfaceName) requires that the type argument
//T must implement the specified interface, allowing you to call that interface's methods on T.
// 
    public interface IPrintable { void Print(); }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item) => item.Print();
    }

// Q11: Base Class Constraint
//• A base class constraint (where T : BaseClassName) requires that
//the type argument T must either be the specified base class or inherit from it.
// 
    public class Animal { public string Name { get; set; } }

    public class Zoo<T> where T : Animal
    {
        public void ShowAnimalName(T animal) => Console.WriteLine(animal.Name);
    }
    //q12How do you apply multiple constraints? Write an example.
    
    //On a single type parameter: Separate the constraints with commas (,). They must follow a strict order:
    // 1- Primary constraint: class, struct, or a specific Base Class must come first.
    // 2- Secondary constraints: One or more Interfaces come next.
    // 3- Constructor constraint: new() must always come last.

    // 1. Multiple constraints on a single type parameter (Order: Base Class -> Interface -> new())
    public class Service<T> where T : Animal, IPrintable, new()
    {
        public T CreateAndPrint()
        {
            T item = new T();          // مسموح بسبب new()
            Console.WriteLine(item.Name); // مسموح بسبب Animal
            item.Print();              // مسموح بسبب IPrintable
            return item;
        }
    }
    // 2. Constraints on multiple type parameters
    public class DataMapper<TKey, TValue>
        where TKey : struct
        where TValue : class, new()
    {
        public TValue GetOrCreate(TKey id) => new TValue();
    }
    
    //Q13: What does the 'default' keyword do in generics?

    // What it does: Since the compiler doesn't know ahead of time whether a generic type parameter T will be a value type or a reference type, default(T) (or simply default in C# 7.1+) returns the appropriate fallback value:
    //  null for reference types (e.g., string, classes).
    //     0 (or zeroed-out fields) for numeric/value types (e.g., int, bool -> false, struct).
    

}