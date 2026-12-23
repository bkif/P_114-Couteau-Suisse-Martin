///ETML 
///Auteur : Martin Ivliev
///Date : 16.12.2026
///Description : Methodes qui permet de encoder ou décoder du texte et le sauvegarder dans un fichier txt
///

namespace P_114_Couteau_Suisse_Martin
{
    public class Menu
    {

        public const string MENU_TEXT = "=== Couteau Suisse – Utilitaires ===";
        public const string OPTIONS =
            "1: Convertir du texte en code Morse\n" +
            "2: Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal)\n" +
            "3: Stéganographie\n" +
            "4: Quitter\n";
        public const string CHOICE_QUESTION = "Veuillez Choisir entre 1 et 4 \nVotre choix : ";
        /// <summary>
        /// Affiche le menu
        /// </summary>
        public static void ShowMenu()
        {
            Console.WriteLine(MENU_TEXT);
        }
        /// <summary>
        /// Affiche les options
        /// </summary>
        public static void ShowOptions()
        {
            Console.WriteLine(OPTIONS);
        }
        /// <summary>
        /// Affiche le texte qui affiche les questions
        /// </summary>
        public static void AskQuestion()
        {
            Console.Write(CHOICE_QUESTION);
        }
    }
}
