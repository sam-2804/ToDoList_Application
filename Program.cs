//                          TO DO LIST APP (CONSOLE BASED) 

using System;
using System.Linq.Expressions;

namespace ToDo
{
    class Master()
    {         
        static List<string> TasksToDo = new List<string>();         // global list variable that contains all the tasks as strings
        public static void Main(string[]args)                   // function(main) which runs automatically at startup without needing to call it
        
        {
            // declaring decoration variables
            string dashes = "-------";

            //Welcoming statements for the Application
            Console.WriteLine($"{dashes}Welcome to DO-LIST{dashes} \nWhat would you like to do today");     // "$"is the C# equivalent of f-string(in python)

            while(true)
            {
                Console.Clear();            //Clears the console to avoid too much text on the terminal
                Console.WriteLine($"1-Create \n2-Delete \n3-View\n{dashes}");  
                
                //reading the user's choice 
                int UserChoice = Convert.ToInt32(Console.ReadLine());
        
                if(UserChoice==1)
                    AddTask();  //refer to line no : 43
                else if(UserChoice==2)
                    DelTask(); //refer to line no : 49
                else if(UserChoice==3)
                    ViewTask(); //refer to line no : 60
                else
                    Console.WriteLine("wrong input");
                
            }

            Console.ReadKey();

        }

        private static void AddTask()
        {
            Console.WriteLine("Enter Task");
            TasksToDo.Add(Console.ReadLine());
            Console.WriteLine("Task successfully added to list");
            Console.ReadKey();
        }

        private static void DelTask()
        {
            Console.WriteLine($"Delete which task");
            for(int i = 0;i<TasksToDo.Count();i++)
                Console.WriteLine($"{i+1}.{TasksToDo[i]}");     
            int TaskToDel = Convert.ToInt32(Console.ReadLine());
            TasksToDo.RemoveAt(TaskToDel-1);
            Console.WriteLine($"Task {TasksToDo[TaskToDel-1]} succesfully Removed from the list");
            Console.ReadKey();

        }
        private static void ViewTask()
        {
            Console.WriteLine("List of Tasks to do");
            for(int i = 0;i<TasksToDo.Count();i++)
                Console.WriteLine($"{i+1}-{TasksToDo[i]}");
            Console.WriteLine($"Number of tasks to do : {TasksToDo.Count()}");
            Console.ReadKey();           
        }
    }
}