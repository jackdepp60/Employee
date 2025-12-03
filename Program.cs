using System;

internal class Program
{
    private static void Main(string[] args)
    {
        // -------------------------
        // CREATE EMPLOYEE OBJECTS
        // -------------------------

        Employee employee1 = new Employee
        {
            Id = 1,
            FirstName = "Gray-em",
            LastName = "ERezo"
        };

        Employee employee2 = new Employee
        {
            Id = 1, // same Id → considered equal
            FirstName = "Jack",
            LastName = "Black"
        };

        // -------------------------
        // COMPARE EMPLOYEES
        // -------------------------

        // Using overloaded == operator
        bool areEqualUsingOperator = (employee1 == employee2);
        Console.WriteLine("Using overloaded == operator: " + areEqualUsingOperator); // True

        // Using overloaded != operator
        bool areNotEqualUsingOperator = (employee1 != employee2);
        Console.WriteLine("Using overloaded != operator: " + areNotEqualUsingOperator); // False

        // Using Equals method
        bool areEqualUsingEqualsMethod = employee1.Equals(employee2);
        Console.WriteLine("Using Equals method: " + areEqualUsingEqualsMethod); // True

        // -------------------------
        // POLYMORPHISM DEMONSTRATION
        // -------------------------

        // An Employee object can be referenced as an IQuittable
        // because Employee implements the IQuittable interface.
        IQuittable quittableEmployee = employee1;

        // Call the Quit() method through the interface
        quittableEmployee.Quit(); // Output: Gray-em ERezo has quit the company.

        // -------------------------
        // KEEP CONSOLE OPEN
        // -------------------------
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
