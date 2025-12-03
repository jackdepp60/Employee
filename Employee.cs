using System;

//
// Employee class implements:
//  - IEquatable<Employee> (for custom equality comparison)
//  - IQuittable (your assignment requirement)
//
public class Employee : IEquatable<Employee>, IQuittable
{
    // Employee ID (value type, so never null).
    public int Id { get; set; }

    // FirstName is marked nullable (string?) because no constructor initializes it.
    // This removes warnings about uninitialized non-nullable properties.
    public string? FirstName { get; set; }

    // LastName is also nullable for the same reason as FirstName.
    public string? LastName { get; set; }

    // ---------------------------------------------------------
    // Quit() — required by the IQuittable interface.
    // This method will run whenever Quit() is called on an object
    // through the interface (polymorphism).
    // ---------------------------------------------------------
    public void Quit()
    {
        Console.WriteLine($"{FirstName} {LastName} has quit the company.");
    }

    // ---------------------------------------------------------
    // Equals(Employee?) — Required by IEquatable<Employee>.
    // Compares this Employee to another Employee based on Id.
    // The parameter is nullable because C# 8+ requires it.
    // ---------------------------------------------------------
    public bool Equals(Employee? other)
    {
        // If 'other' is null, objects are not equal.
        if (ReferenceEquals(other, null))
            return false;

        // If both references point to same object, they are equal.
        if (ReferenceEquals(this, other))
            return true;

        // Compare using Id (your assignment requirement).
        return this.Id == other.Id;
    }

    // ---------------------------------------------------------
    // Override Equals(object?) — ensures correct behavior when
    // using object.Equals or in collections.
    // ---------------------------------------------------------
    public override bool Equals(object? obj)
    {
        // Try to convert to Employee and call type-safe Equals above.
        return Equals(obj as Employee);
    }

    // ---------------------------------------------------------
    // Override GetHashCode() — ensures objects behave correctly
    // in hash-based collections like Dictionary or HashSet.
    // Using Id ensures consistency with Equals().
    // ---------------------------------------------------------
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    // ---------------------------------------------------------
    // Overload == operator — allows comparing employees using:
    //   employee1 == employee2
    // Must match nullable signature: Employee?
    // ---------------------------------------------------------
    public static bool operator ==(Employee? left, Employee? right)
    {
        // If both are null → equal
        if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            return true;

        // If only one is null → not equal
        if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            return false;

        // Otherwise compare Id values
        return left.Id == right.Id;
    }

    // ---------------------------------------------------------
    // Overload != operator — opposite of ==.
    // Must be implemented to match the == operator.
    // ---------------------------------------------------------
    public static bool operator !=(Employee? left, Employee? right)
    {
        return !(left == right);
    }
}
