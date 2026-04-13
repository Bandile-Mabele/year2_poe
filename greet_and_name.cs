using System;

namespace poe_chatbot
{
    public class greet_and_name
    {
        //global variable 
        public string username = string.Empty;

        //void method to welcome the user
        public void welcome()
        {
            //display the welcome message with text color
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = =" +
                " = = = = = = = = = = = = = = = = = = = = =");
            Console.WriteLine();
            Console.WriteLine("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = =" +
                " = = = = = = = = = = = = = = = = = = = = =");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[ WELCOME TO CYBERGPT CHATBOT ]");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = =" +
                " = = = = = = = = = = = = = = = = = = = =");
            Console.WriteLine();
            Console.WriteLine("= = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = = " +
                "= = = = = = = = = = = = = = = = = = = = =");

            //reset the color to default
            Console.ResetColor();

        }//end of method: welcome

        //prompt the user for the username
        public void ask_name()
        {
            //chat message and name
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("CYBERGPT: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Hello please enter your name.");

            //reset color
            Console.ResetColor();

            //do while to re-prompt the user
            do
            {//start of do while
                //user prompting with text color
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("User: ");
                Console.ForegroundColor = ConsoleColor.White;

                //read user input and assign it to variable username
                username = Console.ReadLine();

                //reset the color
                Console.ResetColor();

            } while (!isEmpty());//end of do while


        }//end of method: ask_name

        //the boolean method to check if the user entered the name
        public Boolean isEmpty()
        {
            //an if statement to check if username empty or not 
            if (username != "")
            {
                //return success message if not empty
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CYBERGPT: ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Hey " + username + " how can i assist you on your cyber security queries? ^o^");

                //return true as they said
                return true;

            }//end of if 
            else
            {
                //error message to display in casE
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CHATBOT");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter your name");

                return false;

            }//end of else

        }//endo of method: isEmpty also found in the while


    }//end of class: greet_and_name

}//end of namespace