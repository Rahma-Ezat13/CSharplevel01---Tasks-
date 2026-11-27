using System;
using System.Collections.Generic;
using System.Text;

namespace Level01_Tasks.Topic3_C_Conditional_Statements
{
    internal class Topic3
    {
        public static void Run()
        {

            //Q1 Read two integers and determine whether they are equal.
            #region Q1 

                 Console.WriteLine("--Q1--------------");

            Console.WriteLine("Enter first number:");
            string num1 = Console.ReadLine();
            int num1D = int.Parse(num1);

            Console.WriteLine("Enter second number:");
            string num2 = Console.ReadLine();
            int num2D = int.Parse(num2);

            if (num1 == num2)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }

            Console.WriteLine("\n");

            #endregion

            //Q2 Determine whether an integer is even or odd.
            #region Q2

                   Console.WriteLine("--Q2---------------");


            Console.WriteLine("Enter a number:");
            string number = Console.ReadLine();
            int numberD = int.Parse(number);

            if (numberD  % 2 == 0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }


                 Console.WriteLine("\n");

            #endregion

            //Q3 Determine whether a number is positive or negative.
            #region Q3  

                   Console.WriteLine("--Q3----------------");

            Console.WriteLine("Enter a number:");
            string input = Console.ReadLine();
            int inputD= int.Parse(input);

            if (inputD > 0)
            {
                Console.WriteLine("Positive");
            }
            else if (inputD < 0)
            {
                Console.WriteLine("Negative");
            }
            else
            {
                Console.WriteLine("Zero");
            }

                  Console.WriteLine("\n");



            #endregion

            //Q4 Determine whether a year is a leap year.                                        //! 
            #region Q4 

                             Console.WriteLine("--Q4------------------");


            Console.WriteLine("Enter a year:");
            int yearD = Convert.ToInt32(Console.ReadLine());

            if (yearD % 400 == 0 || (yearD % 4 == 0 && yearD % 100 != 0))
            {
                Console.WriteLine("Leap Year");
            }
            else
            {
                Console.WriteLine("Not Leap Year");
            }

            Console.WriteLine("\n");




            #endregion

            //Q5 Read a candidate's age and determine voting eligibility.
            #region Q5

                      Console.WriteLine("--Q5-----------------");


            Console.WriteLine("Enter your age:");
            string age = Console.ReadLine();
            int ageD = int.Parse(age);

            if (ageD >= 18)
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible to voting");
            }



            Console.WriteLine("\n");





            #endregion




            //  Continue solving the tasks 

            Console.WriteLine("--------------------------Continue solving the tasks------------------------");
            Console.WriteLine("\n");

               //Q6
              //Implement the signum rule:
             //output 1 for positive,
            //0 for zero,
           //and -1 for negative input.
            #region Q6 

                          Console.WriteLine("--Q6-----------");


            Console.WriteLine("Enter a number :");
            int numb= Convert.ToInt32(Console.ReadLine());

            if (numb > 0)
            {
                Console.WriteLine("[ 1 ] : positive input ");
            }
            else if (numb == 0)
            {
                Console.WriteLine("[ 0 ] : mean input equal zero ");
            }
            else                                                                              //numb < 0
            {
                Console.WriteLine("[-1 ] :  negative input ");
            }

            Console.WriteLine("\n");

            #endregion


            //Q7  Read a person's height in centimeters and categorize the height.
            #region Q7 

           // Assumed height categories
           // Short: less than 150
           // Average: 150 to less than 170
           // Tall: 170 or more

            Console.WriteLine("--Q7-----------");


            Console.WriteLine("Enter your height in cm :");
            double height = Convert.ToDouble(Console.ReadLine());

            if (height < 150)
            {
                Console.WriteLine("Short");
            }
            else if (height < 170)
            {
                Console.WriteLine("Average");
            }
            else
            {
                Console.WriteLine("Tall");
            }


            Console.WriteLine("\n");

            #endregion


            //Q8  Find the largest of three numbers.
            #region Q8 

                       Console.WriteLine("--Q8------------");

            Console.WriteLine("Enter first number :");
            int number1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number :");
            int number2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter third number :");
            int number3 = Convert.ToInt32(Console.ReadLine());

            if (number1 >= number2 && number1 >= number3)                                //num1
            {
                Console.WriteLine($"The largest number is: {number1}");
            }
            else if (number2 >= number1 && number2 >= number3)                          //num2
            {
                Console.WriteLine($"The largest number is: {number2} ");
            }
            else                                                           //number3 >=number1 && number3 >=number2 
            {
                Console.WriteLine($"The largest number is: {number3} ");
            }



            Console.WriteLine("\n");

            #endregion


            //Q9  Read an XY coordinate and identify its quadrant.
            #region Q9

            Console.WriteLine("--Q9-----------");

            //  X   mean -----
            //  Y   mean   |


            Console.WriteLine("Enter X coordinate:");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter Y coordinate:");
            double y = Convert.ToDouble(Console.ReadLine());


            if (x > 0 && y > 0)                                                // X [+]        Y [+]
            {
                Console.WriteLine("The point in First Quadrant | ");
            }
            else if (x < 0 && y > 0)                                           // X [-]        Y [+]
            {
                Console.WriteLine("The point in Second Quadrant || ");
            }
            else if (x < 0 && y < 0)                                           // X [-]        Y [-]  
            { 
                Console.WriteLine("The point in Third Quadrant ||| ");
            }
            else if (x > 0 && y < 0)                                           // X [+]         Y [-]
            {
                Console.WriteLine("The point in Fourth Quadrant |V ");
            }
            else
            {
                Console.WriteLine(" The point is on an axis , not inside any quadrant.");
            }


            Console.WriteLine("\n");

            #endregion


            //Q10 Determine professional-course admission eligibility
            //from the specified Mathematics, Physics, Chemistry, and total-mark criteria.
            #region Q10

            //the criteria
            //Marks in Maths ≥ 65
            //Marks in Physics ≥ 55
            // Marks in Chemistry ≥ 50
            // Total in all three subjects ≥ 180
            //OR Total in Maths and Physics ≥ 140

                                     Console.WriteLine("--Q10-------------");

            Console.WriteLine("To knew are you eligible for admission in that professonal-course or not");
            Console.WriteLine("Press enter : ");
            Console.ReadLine();

            Console.WriteLine("Enter your Mathematics marks:");
            double math = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter your Physics marks:");
            double physics = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter your Chemistry marks:");
            double chemistry = Convert.ToDouble(Console.ReadLine());

            double Total = math + physics + chemistry;

            if (math >= 65 && physics >= 55 && chemistry >= 50 &&
                Total >= 180 || math + physics >= 140)
               
            {
                Console.WriteLine("You're eligible for admission.");
            }

            else
            {
                Console.WriteLine("You're not eligible for admission.");
            }

            Console.WriteLine("\n");

            #endregion




















        }
    }
}
