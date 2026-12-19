///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de encoder ou décoder du texte et le sauvegarder dans un fichier txt
///
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_114_Couteau_Suisse_Martin
{
    public class Menu
    {
        
        public static string MENU_TEXT = "=== Couteau Suisse – Utilitaires ===";
        public static string OPTIONS =
            "1: Convertir du texte en code Morse\n" +
            "2: Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal)\n" +
            "3: Stéganographie\n" +
            "4: Quitter\n";
        public static string CHOICE_QUESTION = "Veuillez Choisir entre 1 et 4 \nVotre choix : ";
        /// <summary>
        /// 
        /// </summary>
        public static void ShowMenu()
        {
            Console.WriteLine(MENU_TEXT);
        }
        /// <summary>
        /// 
        /// </summary>
        public static void ShowOptions()
        {
            Console.WriteLine(OPTIONS);
        }
        /// <summary>
        /// 
        /// </summary>
        public static void AskQuestion()
        {
            Console.Write(CHOICE_QUESTION);
        }
    }
}
