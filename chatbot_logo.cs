using System;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Web;

namespace poe_chatbot
{
    public class chatbot_logo
    {
        public chatbot_logo()
        {
            //call the asci method responsible for displaying the logo
            logo();

        }//end of constuctor

        string path_logo = AppDomain.CurrentDomain.BaseDirectory;

        //logo method containing the logo to display
        private void logo()
        {
            //replace bin and debug 
            string full_path = path_logo.Replace(@"\bin\Debug\", @"\chatbot_logo.png");

            //path of the logo [ where the logo is ]
            string path = full_path;

            Bitmap image = new Bitmap(path);

            // Resize for better console fit
            int width = 150;
            int height = 70; //(image.Height * width) / image.Width;
            Bitmap resized = new Bitmap(image, new Size(width, height));

            // Default color , you can set yours before this line
            string asciiChars = "@#S%?*+;:,. ";

            //start by the height
            for (int y = 0; y < resized.Height; y++)
            {
                //then width
                for (int x = 0; x < resized.Width; x++)
                {
                    //color the pixel on x and y
                    Color pixel = resized.GetPixel(x, y);

                    // Convert to grayscale
                    int gray = (pixel.R + pixel.G + pixel.B) / 3;

                    // Map grayscale to ASCII
                    int index = (gray * (asciiChars.Length - 1)) / 255;

                    Console.Write(asciiChars[index]);
                }
                Console.WriteLine();
            }
        }//end of method: logo()

    }//end of class: chatbot_logo

}//end of namespace