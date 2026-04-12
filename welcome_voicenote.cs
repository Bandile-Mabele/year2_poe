using System;
using System.Media;
using System.Web;

namespace poe_chatbot
{
    public class welcome_voicenote
    {
        public welcome_voicenote()
        {
            //calling method: voice
            voice();

        }// end of constructor

        //auto path
        string path = AppDomain.CurrentDomain.BaseDirectory;

        //method to greet user with voice note
        private void voice()
        {
            //get full path replace of Debug\bin
            string fullpath = path.Replace(@"bin\Debug\", "");

            //play the sound
            string joined_path = fullpath + "welcome_voicenote.wav";

            //an instance for the sound player class
            SoundPlayer voicenote_play = new SoundPlayer(joined_path);

            //load the audio
            voicenote_play.Load();

            //make play till the end
            voicenote_play.PlaySync();
        }

    }//end of class: welcome_voicenote

}//end of namespace