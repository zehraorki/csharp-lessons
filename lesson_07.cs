using System;

namespace Lesson
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Exercise 1
            const decimal MonthlyMembershipFee = 2000m;
            const int MonthsInYear = 12;

            Console.WriteLine("**** Welcome to Our Gym ****");
            
            Console.Write("First Name: ");
            string? memberFirstName = Console.ReadLine();
            
            Console.Write("Last Name: ");
            string? memberLastName = Console.ReadLine();
            
            Console.Write("Gender (M/F): ");
            char memberGender=  char.Parse(Console.ReadLine());
            
            Console.Write("Is student (true/false): ");
            bool isStudent=  bool.Parse(Console.ReadLine());
            
            Console.Write("Height (meters): ");
            double memberHeight=  double.Parse(Console.ReadLine());
            
            Console.Write("Weight (kg): ");
            double memberWeight=  double.Parse(Console.ReadLine());
            
            Console.Write("Membership ID: ");
            int membershipId=  int.Parse(Console.ReadLine());
            
            Console.Write("Membership Type: ");
            string? membershipType= Console.ReadLine();


            decimal yearlyCost = MonthsInYear * MonthlyMembershipFee;
            double bodyMassIndex = memberWeight / (memberHeight*memberHeight);

            Console.WriteLine("\n===== GYM Member Information ===== ");
            Console.WriteLine("Membership ID  : " + membershipId);
            Console.WriteLine("Full Name      : " + memberFirstName + " " + memberLastName);
            Console.WriteLine("Gender         : " + memberGender);
            Console.WriteLine("Student Status : " + isStudent);
            Console.WriteLine("Membership Type: " + membershipType);
            Console.WriteLine("Monthly Fee    : " + MonthlyMembershipFee +" TL");
            Console.WriteLine("Yearly Cost    : " + yearlyCost+" Tl");
            Console.WriteLine("Height (m)     : " + memberHeight);
            Console.WriteLine("Weight (kg)    : " + memberWeight);
            Console.WriteLine("BMI            : " + bodyMassIndex);
            Console.WriteLine("===================================");
            
        }
    }
}