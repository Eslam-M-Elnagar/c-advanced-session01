// Advanced C# - Generics Assignment (ASP.NET Course)

#nullable disable
using System;
using System.Collections.Generic;
using System.Threading;

namespace GenericsAssignment;

#region Q1: What is a generic class? Why use generics?
/*
A generic class is a class declared with one or more type parameters, like <T>.
The real type is chosen when the class is used, e.g. List<int> or List<string>.

Why use generics:
1. Code reuse: write the logic once and use it with many types.
2. Type safety: wrong types are caught at compile time, not at runtime.
3. Performance: no boxing/unboxing for value types.
4. Cleaner code: no casting from object.
*/
#endregion

#region Q2: Container<T> with Add and Get
class Container<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T Get(int index) => _items[index];
}
#endregion

#region Q3: Multiple type parameters - Pair<TKey, TValue>
/*
A generic type or method can take more than one type parameter,
and each one can be a different type.
*/
class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public override string ToString() => $"{Key} = {Value}";
}
#endregion

#region Q4: Generic method - Swap<T>
/*
A generic method declares its own type parameter.
It can be inside a non-generic class, and the compiler
usually infers T from the arguments.
*/
static class Swapper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
}
#endregion

#region Q5: FindMax<T>
// The IComparable<T> constraint is needed to compare values.
static class MaxFinder
{
    public static T FindMax<T>(T[] items) where T : IComparable<T>
    {
        if (items == null || items.Length == 0)
            throw new ArgumentException("The array is empty.", nameof(items));

        T max = items[0];
        foreach (T item in items)
        {
            if (item.CompareTo(max) > 0)
                max = item;
        }
        return max;
    }
}
#endregion

#region Q6: Generic interface - IRepository<T>
/*
A generic interface is a contract with a type parameter,
so one interface works for any entity type.
*/
interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Update(T item);
    void Delete(int id);
}
#endregion

#region Q7: struct constraint
/*
where T : struct  ->  T must be a non-nullable value type
(int, double, bool, DateTime, enum, custom struct).
ValueBox<string> gives a compile error.
*/
class ValueBox<T> where T : struct
{
    public T? Value { get; set; }   // T? is allowed because T is a struct

    public override string ToString() =>
        Value.HasValue ? Value.Value.ToString() : "No value";
}
#endregion

#region Q8: class constraint
/*
where T : class  ->  T must be a reference type
(class, interface, delegate, array, string), so it can be null.
ReferenceBox<int> gives a compile error.
*/
class ReferenceBox<T> where T : class
{
    public T Item { get; set; }
    public bool IsEmpty => Item == null;
}
#endregion

#region Q9: new() constraint
/*
where T : new()  ->  T must have a public parameterless constructor,
so we can write new T() inside the generic code.
*/
class Student
{
    public string Name { get; set; } = "Unknown";
}

class Factory<T> where T : new()
{
    public T Create() => new T();
}
#endregion

#region Q10: Interface constraint
/*
where T : IPrintable  ->  T must implement that interface,
so the interface members can be called on T.
*/
interface IPrintable
{
    void Print();
}

class Invoice : IPrintable
{
    public int Number { get; set; }
    public void Print() => Console.WriteLine($"Invoice #{Number}");
}

static class Printer
{
    public static void PrintAll<T>(IEnumerable<T> items) where T : IPrintable
    {
        foreach (T item in items)
            item.Print();
    }
}
#endregion

#region Q11: Base class constraint
/*
where T : Animal  ->  T must be Animal or a class derived from it,
so Animal members are available on T.
*/
class Animal
{
    public string Name { get; set; }
    public virtual void Speak() => Console.WriteLine($"{Name} makes a sound");
}

class Dog : Animal
{
    public override void Speak() => Console.WriteLine($"{Name} says Woof");
}

class Shelter<T> where T : Animal
{
    private readonly List<T> _animals = new();

    public void Add(T animal) => _animals.Add(animal);

    public void MakeAllSpeak()
    {
        foreach (T animal in _animals)
            animal.Speak();
    }
}
#endregion

#region Q12: Multiple constraints
/*
Separate the constraints with commas, in this order:
1) class / struct / base class   2) interfaces   3) new() (always last)
Each type parameter has its own "where" clause.
*/
abstract class Entity
{
    public int Id { get; set; }
}

class Product : Entity, IComparable<Product>
{
    public decimal Price { get; set; }

    public int CompareTo(Product other) => Price.CompareTo(other.Price);
}

class Catalog<TKey, TItem>
    where TKey : struct
    where TItem : Entity, IComparable<TItem>, new()
{
    private readonly Dictionary<TKey, TItem> _items = new();

    public TItem Create(TKey key)
    {
        TItem item = new TItem();          // allowed by new()
        _items[key] = item;
        return item;
    }

    public TItem GetMax()
    {
        TItem max = null;                  // allowed: Entity is a class
        foreach (TItem item in _items.Values)
        {
            if (max == null || item.CompareTo(max) > 0)   // IComparable
                max = item;
        }
        return max;
    }
}
#endregion

#region Q13: What does the default keyword do in generics?
/*
default returns the default value of T, whatever T is:
  numbers -> 0, bool -> false, reference types -> null,
  structs -> all fields set to their default values.
It is written as default(T) or just default.
It is needed because the real type of T is unknown when writing the code.
*/
#endregion

#region Q14: SafeList<T>
class SafeList<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T Get(int index)
    {
        if (index < 0 || index >= _items.Count)
            return default;

        return _items[index];
    }
}
#endregion

#region Q15: Covariance (out)
/*
Covariance lets you use a MORE derived type where a base type is expected:
IEnumerable<Dog>  ->  IEnumerable<Animal>
"out" means T is only used as output (e.g. a return value):
    interface IEnumerable<out T>
Works only with generic interfaces and delegates, and reference types.
*/
#endregion

#region Q16: Contravariance (in)
/*
Contravariance lets you use a LESS derived (base) type where a derived
type is expected:  Action<Animal>  ->  Action<Dog>
"in" means T is only used as input (e.g. a method parameter):
    delegate void Action<in T>(T obj);
*/
#endregion

#region Q17: Difference between covariance and contravariance
/*
              Covariance              Contravariance
Keyword       out                     in
Conversion    Derived -> Base         Base -> Derived
T used as     output (return)         input (parameter)
Examples      IEnumerable<T>,         Action<T>,
              Func<TResult>           IComparer<T>

Without in/out a type parameter is invariant:
List<Dog> cannot be assigned to List<Animal>.
*/
#endregion

#region Q18: Static members in generic types
/*
Each closed type gets its own copy of the static members.
A static field in MyClass<T> is not shared between
MyClass<int> and MyClass<string>.
*/
#endregion

#region Q19: Inheriting from a generic class
/*
1) Close the type:       class IntBox : Box<int>
2) Keep it generic:      class LabeledBox<T> : Box<T>
3) Add more parameters:  class KeyedBox<TKey, TValue> : Box<TValue>
If the base class has constraints, a generic child must repeat them.
*/
#endregion

#region Q20: Cache<TKey, TValue> with expiration
class Cache<TKey, TValue>
{
    private readonly Dictionary<TKey, (TValue Value, DateTime ExpiresAt)> _items = new();

    public void Add(TKey key, TValue value, TimeSpan lifetime) =>
        _items[key] = (value, DateTime.UtcNow + lifetime);

    public bool Contains(TKey key)
    {
        if (!_items.TryGetValue(key, out var entry))
            return false;

        if (DateTime.UtcNow >= entry.ExpiresAt)
        {
            _items.Remove(key);   // remove the expired item
            return false;
        }
        return true;
    }

    public TValue Get(TKey key) => Contains(key) ? _items[key].Value : default;

    public bool Remove(TKey key) => _items.Remove(key);
}
#endregion

class Program
{
    static void Main()
    {
        var container = new Container<string>();
        container.Add("C#");
        Console.WriteLine($"Q2: {container.Get(0)}");

        var pair = new Pair<int, string>(1, "Ahmed");
        Console.WriteLine($"Q3: {pair}");

        int x = 5, y = 10;
        Swapper.Swap(ref x, ref y);
        Console.WriteLine($"Q4: x={x}, y={y}");

        Console.WriteLine($"Q5: {MaxFinder.FindMax(new[] { 3, 9, 2 })}");

        var number = new ValueBox<int> { Value = 42 };
        Console.WriteLine($"Q7: {number}");

        var text = new ReferenceBox<string>();
        Console.WriteLine($"Q8: empty = {text.IsEmpty}");

        Student student = new Factory<Student>().Create();
        Console.WriteLine($"Q9: {student.Name}");

        Console.Write("Q10: ");
        Printer.PrintAll(new List<Invoice> { new Invoice { Number = 101 } });

        var shelter = new Shelter<Dog>();
        shelter.Add(new Dog { Name = "Buddy" });
        Console.Write("Q11: ");
        shelter.MakeAllSpeak();

        var catalog = new Catalog<int, Product>();
        catalog.Create(1).Price = 100;
        catalog.Create(2).Price = 250;
        Console.WriteLine($"Q12: max price = {catalog.GetMax().Price}");

        var safe = new SafeList<int>();
        safe.Add(7);
        Console.WriteLine($"Q14: {safe.Get(0)}, {safe.Get(99)}");

        var cache = new Cache<string, string>();
        cache.Add("token", "abc123", TimeSpan.FromMilliseconds(500));
        Console.WriteLine($"Q20: {cache.Contains("token")}, {cache.Get("token")}");
        Thread.Sleep(600);
        Console.WriteLine($"Q20 after expiry: {cache.Contains("token")}");
    }
}
