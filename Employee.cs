using System;

/// <summary>
/// Represents an Employee with Id, FirstName, and LastName.
/// Includes operator overloads for == and != to compare employees by Id.
/// </summary>
public class Employee : IEquatable<Employee>
{
    public int Id { get; set; }           // Employee identifier
    public string FirstName { get; set; } // Employee first name
    public string LastName { get; set; }  // Employee last name

    // Implement type-safe equality
    public bool Equals(Employee other)
    {
        if (ReferenceEquals(other, null)) return false; // null check
        if (ReferenceEquals(this, other)) return true; // same object
        return this.Id == other.Id;                     // compare Ids
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Employee); // call type-safe Equals
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();        // ensures correct behavior in collections
    }

    public static bool operator ==(Employee left, Employee right)
    {
        if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            return true;
        if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            return false;
        return left.Id == right.Id;
    }

    public static bool operator !=(Employee left, Employee right)
    {
        return !(left == right);         // invert the == operator
    }
}
