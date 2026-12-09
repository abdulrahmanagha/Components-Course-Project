
using System;

namespace CampusCafeOrderingSystem
{
 
    public interface IPricingPolicy
    {
        string Name { get; }
        decimal Apply(decimal subtotal);
    }

    public class NoDiscount : IPricingPolicy
    {
        public string Name
        {
            get { return "No Discount"; }
        }

        public decimal Apply(decimal subtotal)
        {
            if (subtotal < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(subtotal),
                    "Subtotal cannot be negative."
                );
            }

            return subtotal;
        }
    }
	public class StudentDiscount : IPricingPolicy
{
    public string Name
    {
        get { return "Student Discount"; }
    }

    public decimal Apply(decimal subtotal)
    {
        if (subtotal < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(subtotal),
                "Subtotal cannot be negative."
            );
        }

        return subtotal * 0.90m;
    }
}
public class Program
{
    static int passed = 0;
    static int failed = 0;

    static void Check(string testName, Func<bool> test)
    {
        try
        {
            if (test())
            {
                Console.WriteLine(testName + ": PASS");
                passed++;
            }
            else
            {
                Console.WriteLine(testName + ": FAIL");
                failed++;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(testName + ": FAIL - " + ex.Message);
            failed++;
        }
    }

    static bool RejectsNegative(IPricingPolicy policy)
    {
        try
        {
            policy.Apply(-1m);
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }

    public static void Main()
    {
        IPricingPolicy regular = new NoDiscount();
        IPricingPolicy student = new StudentDiscount();

        Check("T12-a: NoDiscount negative",
            () => RejectsNegative(regular));

        Check("T12-b: NoDiscount zero",
            () => regular.Apply(0m) == 0m);

        Check("T12-c: StudentDiscount negative",
            () => RejectsNegative(student));

        Check("T12-d: StudentDiscount zero",
            () => student.Apply(0m) == 0m);

        Check("Direct Test: StudentDiscount 10%",
            () => student.Apply(100m) == 90m);

        Check("StudentDiscount unrounded amount",
            () => student.Apply(1.25m) == 1.125m);

        Check("NoDiscount regression",
            () => regular.Apply(12.50m) == 12.50m);

        Check("NoDiscount policy name",
            () => regular.Name == "No Discount");

        Check("StudentDiscount policy name",
            () => student.Name == "Student Discount");

        Console.WriteLine();
        Console.WriteLine("Passed: " + passed);
        Console.WriteLine("Failed: " + failed);
    }
}
}