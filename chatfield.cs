using System;
using System.Collections;

namespace poe_chatbot
{
    public class chatfield
    {
        public chatfield()
        {
        }

        //global arrays
        ArrayList answers = new ArrayList();
        ArrayList ignoring = new ArrayList();



        //method to chat
        public void ai_chat(string name)
        {
            //now store the answers
            answers.Add("password must be 8 characters long");

            //store ingnore
            ignoring.Add("what");
            ignoring.Add("is");
            ignoring.Add("about");

            //do while to chat
            string asking = string.Empty;
            do
            {
                //ask and prompt
                Console.WriteLine(name + " : ");
                asking = Console.ReadLine();

            } while (end_chat(asking));

        }//end of menthod: ai_chats

        private Boolean end_chat(String question)
        {
            //check using the if statement
            if (question.ToLower() == "exit")
            {
                Console.WriteLine("ChatBot: Bye...");
                return false;
            }
            else
            {
                //get the question word by word
                string[] find_words = question.Split(' ');

                //foreach to search the answer and ignore
                bool found = false;
                string message = string.Empty;

                foreach (string words in find_words)
                {
                    //then check to ignore and get answer
                    foreach (string find_answers in answers)
                    {
                        //if statement to check if ignored or not
                        if (find_answers.Contains(words.ToLower()) && !ignoring.Contains(words.ToLower()))
                        {
                            //displaying the answer
                            Console.Write("AIBot: ");
                            Console.WriteLine(find_answers);

                            //then assign true
                            found = true;
                            break;

                        }

                        //if found the break the loop
                        if (found)
                        {
                            //then break
                            break;
                        }

                    }

                }

                return true;
            }

        }//end of method: end_chat

    }//end of class: chatfield

}//end of namespace