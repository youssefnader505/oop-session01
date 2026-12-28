namespace oop_session01
{
    // Part 01 - Theoretical Questions

    public static class Part1TheoreticalQuestions
    {
        // Q1: Overloading, Overriding, and Binding

        // a) Method Overloading vs. Method Overriding:
        // Method overloading allows multiple methods with the same name in the same scope,
        // but with different parameter lists (number, type, or order of parameters).
        // Overloading is resolved at compile time and does not require inheritance.

        // Method overriding provides a new implementation for an inherited virtual or abstract
        // method with the same method name, parameter list, and return type. Overriding is
        // used for runtime polymorphism and is resolved at runtime through dynamic binding.

        // b) Static Binding vs. Dynamic Binding:
        // Static binding (early binding) resolves a method call at compile time based on the
        // compile-time (declared) type. It applies to non-virtual methods, overloaded methods,
        // static methods, and private methods.

        // Dynamic binding (late binding) resolves a virtual or overridden method call at runtime
        // based on the object's actual (runtime) type.

        // Q2: Sealed Classes and Methods

        // a) Purpose of the sealed keyword when applied to a class:
        // A sealed class cannot be inherited by another class. It is used to prevent further
        // specialization and to indicate that the class is complete and should not be extended.

        // b) Difference between a sealed class and a sealed method:
        // A sealed class cannot be used as a base class by any derived class.
        // A sealed method is an overridden method that cannot be overridden again by a further
        // derived class. The containing class may still be inherited unless it is also sealed.

        // c) Can a sealed method be overridden? Why?
        // No. A sealed method prevents subclasses below the class that sealed it from replacing
        // the method implementation again. It must first override a virtual or abstract method;
        // the sealed keyword then closes only that override for further overriding.
    }
}
