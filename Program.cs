using System;

internal class Program
{
    private static void Main(string[] args)
    {
        // Create first Employee object
        Employee employee1 = new Employee
        {
            Id = 1,
            FirstName = "Gray-em",
            LastName = "ERezo"
        };

        // Create second Employee object
        Employee employee2 = new Employee
        {
            Id = 1,                // same Id → considered equal
            FirstName = "Jack",
            LastName = "Black"
        };

        // Compare employees using overloaded == operator
        bool areEqualUsingOperator = (employee1 == employee2);
        Console.WriteLine("Using overloaded == operator: " + areEqualUsingOperator); // True

        // Compare employees using overloaded != operator
        bool areNotEqualUsingOperator = (employee1 != employee2);
        Console.WriteLine("Using overloaded != operator: " + areNotEqualUsingOperator); // False

        // Compare employees using Equals method
        bool areEqualUsingEqualsMethod = employee1.Equals(employee2);
        Console.WriteLine("Using Equals method: " + areEqualUsingEqualsMethod); // True

        // Pause console
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
    