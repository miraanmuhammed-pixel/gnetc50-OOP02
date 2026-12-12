namespace assigmentOOP02.route;

class Program
{
    static void Main(string[] args)
    {
        #region q1

        //a) What is the difference between a class and a struct?
        
        //Memory & Type: A class is a Reference Type stored on the Heap (with a reference on the Stack), while a struct is a Value Type stored directly on the Stack.
        // Copy Behavior: Assigning a class variable copies only the memory reference (both variables point to the same object), whereas assigning a struct copies the entire value (creating an independent copy).
        // Inheritance: Classes support inheritance (Child : Parent), while structs do not support inheritance.
        // Nullability: A class variable can be null by default, while a struct cannot be null unless explicitly made nullable (?).

       // b) Why are classes more suitable than structs for large applications?
       
       //OOP Features: Large applications rely heavily on Inheritance and Polymorphism to organize and reuse code, which are only supported by classes.
       // Shared State: Classes allow multiple parts of an application to reference and update the same object instance in memory.
       
        #endregion
        
    }
}