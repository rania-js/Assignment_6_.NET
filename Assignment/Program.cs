using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace CSharpAssignment
{
    class Program
    {

        #region Question 1: Methods 
        //static double Add(double number1, double number2)
        //{
        //    return number1 + number2;
        //}


        //static double Subtract(double number1, double number2)
        //{
        //    return number1 - number2;
        //}


        //static double Multiply(double number1, double number2)
        //{
        //    return number1 * number2;
        //}


        //static double Divide(double number1, double number2)
        //{
        //    return number1 / number2;
        //}

        #endregion
        #region Question 2: Methods
        //static void CalculateCircle(double radius, out double area, out double circumference)
        //{
        //    area = Math.PI * radius * radius;
        //    circumference = 2 * Math.PI * radius;
        //}
        #endregion
        #region Question 3: Enum and Methods
        //enum Grade
        //{
        //    A,B,C,D,E,F
        //}
        //static Grade GetGrade(int score)
        //{
        //    if (score >= 90)
        //        return Grade.A;
        //    else if (score >= 80)
        //        return Grade.B;
        //    else if (score >= 70)
        //        return Grade.C;
        //    else if (score >= 60)
        //        return Grade.D;
        //    else
        //        return Grade.F;
        //}


        //static double CalculateAverage(int[] scores)
        //{
        //    int sum = 0;

        //    foreach (int score in scores)
        //    {
        //        sum += score;
        //    }

        //    return (double)sum / scores.Length;
        //}


        //static void GetMinMax(int[] scores, out int min, out int max)
        //{
        //    min = scores[0];
        //    max = scores[0];

        //    foreach (int score in scores)
        //    {
        //        if (score < min)
        //            min = score;

        //        if (score > max)
        //            max = score;
        //    }
        //}
        #endregion
        static void Main(string[] args)
        {




            #region Question 1:
            //    Console.Write("Enter first number: ");
            //    double num1;
            //    while (!double.TryParse(Console.ReadLine(), out num1))
            //    {
            //        Console.WriteLine("Invalid input. Please; enter a valid number: ");
            //    }

            //    Console.Write("Enter second number: ");
            //    double num2;
            //    while (!double.TryParse(Console.ReadLine(), out num2))
            //    {
            //        Console.WriteLine("Invalid input. Please; enter a valid number: ");
            //}

            //    Console.WriteLine("please; choose an operation: + or - or * or / ");


            //    string operation = Console.ReadLine();
            //    if (operation == "+")
            //    {
            //        Console.WriteLine($"Result: {Add(num1, num2)}");
            //    }
            //    else if (operation == "-")
            //    {
            //        Console.WriteLine($"Result: {Subtract(num1, num2)}");
            //    }
            //    else if (operation == "*")
            //    {
            //        Console.WriteLine($"Result: {Multiply(num1, num2)}");
            //    }
            //    else if (operation == "/")
            //    {
            //        if (num2 != 0)
            //        {
            //            Console.WriteLine($"Result: {Divide(num1, num2)}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed.");
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid operation. Please; choose +, -, *, or /.");
            //}


            #endregion

            #region Question 2:
            //double radius;
            //Console.Write("Enter the radius of the circle: ");
            //while (!double.TryParse(Console.ReadLine(), out radius))
            //{
            //    Console.WriteLine("Invalid input. Please; enter a valid number: ");
            //}

            //double area, circumference;
            //CalculateCircle(radius, out area, out circumference);
            //Console.WriteLine("Area of the circle: " + area);
            //Console.WriteLine("Circumference of the circle: " + circumference);

            #endregion

            #region Question 3: 
        // const int numberOfStudents = 5;
        //int[] studentScores = new int[numberOfStudents];

        
        //for (int i = 0; i < numberOfStudents; i++)
        //{
        //    Console.Write($"Enter score for student {i + 1}: ");
        //    while (!int.TryParse(Console.ReadLine(), out studentScores[i]) || studentScores[i] < 0 )
        //    {
        //        Console.WriteLine("Error. Please; enter a valid score ");
        //        Console.Write($"Enter score for student {i + 1}: ");
        //     }
        //}

        //Console.WriteLine("\n ---  Report  --- ");

        
        //for (int i = 0; i < numberOfStudents; i++)
        //{
        //    Grade studentGrade = GetGrade(studentScores[i]);
        //    Console.WriteLine($"Student {i + 1}: Score: {studentScores[i]} ->  Grade : {studentGrade}");
        //}

        
        //double average = CalculateAverage(studentScores);
        //Console.WriteLine($"\nAverage: {average}");

       
        //int minScore, maxScore;
        //GetMinMax(studentScores, out minScore, out maxScore);

        //Console.WriteLine($"Lowest Score: {minScore}");
        //Console.WriteLine($"Highest Score: {maxScore}");


            #endregion

           





        }



    }


}