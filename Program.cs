using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poe_chatbot
{
    public class Program
    {
        static void Main(string[] args)
        {
            //instance of class: chatbot_logo
            new chatbot_logo() { };

            //instance of class welcome_voicenote
            new welcome_voicenote() { };

            //creating an instance for class greet_and_name with object name greeting_and_name
            greet_and_name greeting_and_name = new greet_and_name();

            //calling the welcome method from class: greet_and_name
            greeting_and_name.welcome();

            //calling the ask_name method from class greet_and_name
            greeting_and_name.ask_name();

            //instance of class: chatfield???????????
            chatfield chatting = new chatfield();

            /*
             had to create an intance with object usernameObject then assign name from 
            chatfield class to username from class greet_and_name for continuity 
             */
            greet_and_name usernameObject = new greet_and_name();
            string name = usernameObject.username;

            //calling method from chatfeild with newly assigned name variable
            chatting.ai_chat(name);

        }//end of main method

    }//end of class: Program

}//end of namespace
