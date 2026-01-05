using KlinikFrontEnd.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;

namespace KlinikFrontEnd
{
    internal static class GlobalVariables
    {
        public static LoginForm loginForm;

        public static User CurrentUser = null;
        public static string CurrentUserToken = null;
        public static List<Patient> register_patientsData = new List<Patient>();

        public static void TTSSpeak(string text)
        {
            var engine = new SpeechSynthesizer();
            engine.SetOutputToDefaultAudioDevice();
            var voices = engine.GetInstalledVoices();
            engine.SelectVoice(voices.Where(d => d.VoiceInfo.Name.ToLower().Contains("indonesia")).First().VoiceInfo.Name);
            engine.Speak(text);
        }
    }
}
