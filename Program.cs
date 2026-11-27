namespace Level01_Tasks
{
    internal class Program
    {
        static void Main(string[] args)
            {

            //Topics 

            #region code for choose a Topic to reveiw .

                Console.WriteLine("Choose a topic for review :");
                Console.WriteLine("\n");
                Console.WriteLine("Topics Sprint 1 : ");
                Console.WriteLine("1 - C Basic Declarations");
                Console.WriteLine("2 - Data Types");
                Console.WriteLine("3 - Conditional Statements");
                Console.WriteLine("4 - For Loop");
                Console.WriteLine("5 - String");
                Console.WriteLine("\n");
                Console.WriteLine("Topics Sprint 2 : ");
                Console.WriteLine("6 - File1 Function ");
                Console.WriteLine("7 - File2 Exception Handling ");
                Console.WriteLine("8 - File3 Basic Exercises ");
                Console.WriteLine("9 - File4 Array");





            string choice = Console.ReadLine();


            if (choice == "1")
                Level01_Tasks.Topic1_C_BasicDeclarations.Topic1.Run();
            else if (choice == "2")
                Level01_Tasks.Topic2_Data_Types.Topic2.Run();
            else if (choice == "3")
                Level01_Tasks.Topic3_C_Conditional_Statements.Topic3.Run();
            else if (choice == "4")
                Level01_Tasks.Topic4_For_Loop.Topic4.Run();
            else if (choice == "5")
                Level01_Tasks.Topic5_String.Topic5.Run();
            else if (choice == "6")
                Level01_Tasks.File1_Function_Exercises.File1.Run();
            else if (choice == "7")
                Level01_Tasks.File2_Exception_Handling_Exercises.File2.Run();
            else if (choice == "8")
                Level01_Tasks.File3_Basic_Exercises.File3.Run();
            else if (choice == "9")
                Level01_Tasks.File4_Array_Exercises.File4.Run();

            else
                Console.WriteLine("Invalid choice");


                    Console.ReadLine();

            #endregion


        }
    }
}
