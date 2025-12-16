using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace ConsoleApp5
{
    internal class Program

    {
        static void Main(string[] args)

        {

            #region task 1 
            //int? number = null; 

            //if (number == null)
            //{
            //    Console.WriteLine("Value is null");

            //}
            //else 

            //{
            //    Console.WriteLine(number);
            //}
            #endregion


            #region Task 2
            //{

            //    int? number = null;

            //    int result = number ?? 0;

            //    Console.WriteLine(result);


            //}
            #endregion

            #region Task 3 

            //int? score = null;
            //int finalscore;

            //if (score ==null)
            //{
            //    throw new Exception("Score is null!");

            //}
            //else
            //{
            //    finalscore = score.Value;
            //    Console.WriteLine(finalscore);
            //}
            #endregion


            #region Task 4 
            //Console.WriteLine(" Ededi daxil edin: ");

            //try
            //{
            //    int number = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Daxil edilen eded: " + number);
            //}
            //catch
            //{
            //    Console.WriteLine("Invalid number");

            //}
            #endregion

            #region Task 5
            //{
            //    CheckAge(19);
            //}
            //static void CheckAge(int age)
            //{
            //    if (age < 18)
            //    {
            //        throw new Exception("Age must be 18 or older");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Access Granted");
            //    }
            #endregion

            #region Task 6 
            //try
            //{
            //    Console.Write("Ededi Daxil edin");
            //    int number = int.Parse(Console.ReadLine());
            //    Console.WriteLine("Daxil edilen eded" + number);

            //} 
            //catch
            //{
            //    Console.WriteLine("Xeta bash verdi");
            //}
            //finally
            //{
            //    Console.WriteLine("Program Ended");
            //}
            #endregion Task 6

            #region Task 7
            //{
            //    Console.WriteLine("Maashivizi yazin");

            //    int salary = int.Parse(Console.ReadLine()); 

            //    try
            //    {
            //        CheckSalary(salary);
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //}
            //static void CheckSalary(int? salary)
            //{
            //    if (salary == null)
            //    {
            //        throw new Exception("Salary is null");
            //    }
            //    if (salary < 500)
            //    {
            //        throw new Exception("Salary is too low");
            //    }
            //    Console.WriteLine("Salary Accepted");
            //}
            #endregion

            #region Task 8
            //Console.WriteLine("Istediyiviz sozu daxil edin");
            //    string counter = Console.ReadLine();
            //{ 
            //    try
            //    {

            //        int length = GetLength(counter);
            //        Console.WriteLine(length);

            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //}
            //static int GetLength(string? text)
            //{
            //    if (text == null)
            //    {
            //        throw new Exception("Text is null");
            //    }
            //    return text.Length;
            #endregion Task 8 

        }
    }
    }

