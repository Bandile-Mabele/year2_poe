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
        ArrayList keywords = new ArrayList();

        //method to chat
        public void ai_chat(string name)
        {
            // Store answers with their corresponding keywords
            answers.Add("Password must be 8 characters long and include uppercase, lowercase, numbers, and special characters.");
            answers.Add("Phishing is a cyberattack where scammers impersonate reputable entities via email, text, or phone to deceive individuals into revealing sensitive information, such as passwords, banking details, or Social Security numbers. These deceptive messages often create fake urgency, directing victims to malicious websites or prompting them to download malware.");
            answers.Add("Two-factor authentication (2FA) adds an extra layer of security by requiring a second form of verification beyond just your password.");
            answers.Add("A firewall monitors and filters incoming and outgoing network traffic based on security rules.");
            answers.Add("Ransomware is malicious software that encrypts your files and demands payment for their release.");
            answers.Add("Malware, short for malicious software, is any code or program intentionally designed to disrupt, damage, or gain unauthorized access" +
                " to computer systems. It includes ransomware, spyware, viruses, and trojans, often used to steal sensitive data, extort money, or hijack system" +
                " resources. Protection involves using reputable security software, keeping systems updated, and practicing caution.");
            answers.Add("Cybersecurity is the practice of defending computers, servers, networks, and data from malicious digital attacks, unauthorized" +
                " access, or destruction. It covers multiple layers of protection, including application, network, and information security to manage " +
                "risks to data privacy. As digital threats grow, global demand for cybersecurity professionals continues to outpace supply, with millions" +
                " of roles unfilled.");
            answers.Add("A computer virus is malicious code that attaches itself to legitimate programs and spreads when those programs are executed. " +
                "Keep your antivirus software updated to detect and remove viruses.");
            answers.Add("A Trojan horse is malware disguised as legitimate software. Once installed, it can give attackers remote access to your " +
                "system, steal data, or download additional malware.");
            answers.Add("A computer worm is self-replicating malware that spreads across networks without user interaction. Unlike viruses, worms do not " +
                "need to attach to existing programs to spread.");
            answers.Add("A VPN (Virtual Private Network) encrypts your internet traffic and hides your IP address, protecting your data on public Wi-Fi" +
                " and preserving your online privacy.");
            answers.Add("Encryption converts data into an unreadable format using an algorithm and key. Only someone with the correct decryption key can" +
                " read the data, protecting it from unauthorized access.");
            answers.Add("Protecting your privacy online means limiting the personal information you share, reviewing app permissions, using strong " +
                "passwords, and being cautious about what you post on social media.");
            answers.Add("Browser cookies are small files stored on your device by websites to remember your preferences and sessions. Third-party" +
                " cookies can track your browsing across sites and are used for targeted advertising.");
            answers.Add("Keeping your software and operating system updated is one of the most important security steps. Updates patch known" +
                " vulnerabilities that attackers actively exploit.");
            answers.Add("Regularly backing up your data ensures you can recover your files in the event of ransomware, hardware failure, or accidental" +
                " deletion. Follow the 3-2-1 rule: 3 copies, 2 different media, 1 offsite.");
            answers.Add("Antivirus software detects, quarantines, and removes malicious software from your device. Ensure it is kept up to date so it can" +
                " recognize the latest threats.");
            answers.Add("Avoid using public Wi-Fi for sensitive activities like online banking. If you must use public Wi-Fi, always connect through a VPN " +
                "to encrypt your traffic.");
            answers.Add("Only download software from official and trusted sources. Malicious software is often disguised as free tools, games, or pirated" +
                " content on unofficial websites.");

            // Store keywords for matching
            keywords.Add("password");
            keywords.Add("phishing");
            keywords.Add("2fa");
            keywords.Add("firewall");
            keywords.Add("ransomware");
            keywords.Add("malware");
            keywords.Add("cybersecurity");
            keywords.Add("virus");
            keywords.Add("trojan");
            keywords.Add("worm");
            keywords.Add("vpn");
            keywords.Add("encryption");
            keywords.Add("privacy");
            keywords.Add("cookies");
            keywords.Add("update");
            keywords.Add("backup");
            keywords.Add("antivirus");
            keywords.Add("wifi");
            keywords.Add("download");

            //do while to chat
            string asking = string.Empty;
            bool continueChat = true;

            do
            {
                //ask and prompt
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(name + ": ");
                Console.ForegroundColor = ConsoleColor.White;
                asking = Console.ReadLine();
                Console.ResetColor();

                continueChat = end_chat(asking);

            } while (continueChat);
        }//end of method: ai_chat

        private Boolean end_chat(String question)
        {
            //check using the if statement
            if (question.ToLower() == "exit" || question.ToLower() == "quit" || question.ToLower() == "bye")
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CYBERGPT: ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Goodbye! Stay safe online!");
                Console.ResetColor();
                return false;
            }
            else if (string.IsNullOrWhiteSpace(question))
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CYBERGPT: ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Please ask me something about cybersecurity! ^0^");
                Console.ResetColor();
                return true;
            }
            else
            {
                //get the question word by word
                string[] find_words = question.ToLower().Split(' ');

                bool found = false;
                string response = string.Empty;

                // Search for keywords in the user's question
                foreach (string word in find_words)
                {
                    for (int i = 0; i < keywords.Count; i++)
                    {
                        if (word.Contains(keywords[i].ToString()))
                        {
                            response = answers[i].ToString();
                            found = true;
                            break;
                        }
                    }

                    if (found)
                        break;
                }

                // Display appropriate response
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("CYBERGPT: ");
                Console.ForegroundColor = ConsoleColor.White;

                if (found)
                {
                    Console.WriteLine(response);
                }
                else
                {
                    Console.WriteLine("I'm specialized in cybersecurity topics. Could you please ask me about passwords, phishing, 2FA, firewalls, or ransomware?");
                }

                Console.ResetColor();
                return true;
            }
        }//end of method: end_chat
    }//end of class: chatfield
}//end of namespace