///ETML
///Auteur : Martin Ivliev
///Date : 23.12.2026
///Description : Méthodes qui permet de encoder ou décoder du texte avec la steganographie et le sauvegarder dans un fichier txt
///
using System.Text;

namespace P_114_Couteau_Suisse_Martin
{
    /// <summary>
    /// Gère l'encodage et le décodage stéganographique
    /// </summary>
    public class Steganographie
    {
        private const string STEGANOGRAPHY_MENU = "=== Stéganographie ===\n" +
                                                  "1. Encoder (Cacher un message)\n" +
                                                  "2. Décoder (Extraire un message caché)\n" +
                                                  "Veuillez entrer votre choix : ";

        private static readonly string _path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        public static readonly Dictionary<char, string> StegoDictionary = new Dictionary<char, string>()
        {
            { 'A', "\u200B\u200C" },
            { 'B', "\u200C\u200B\u200B\u200B" },
            { 'C', "\u200C\u200B\u200C\u200B" },
            { 'D', "\u200C\u200B\u200B" },
            { 'E', "\u200B" },
            { 'F', "\u200B\u200B\u200C\u200B" },
            { 'G', "\u200C\u200C\u200B" },
            { 'H', "\u200B\u200B\u200B\u200B" },
            { 'I', "\u200B\u200B" },
            { 'J', "\u200B\u200C\u200C\u200C" },
            { 'K', "\u200C\u200B\u200C" },
            { 'L', "\u200B\u200C\u200B\u200B" },
            { 'M', "\u200C\u200C" },
            { 'N', "\u200C\u200B" },
            { 'O', "\u200C\u200C\u200C" },
            { 'P', "\u200B\u200C\u200C\u200B" },
            { 'Q', "\u200C\u200C\u200B\u200C" },
            { 'R', "\u200B\u200C\u200B" },
            { 'S', "\u200B\u200B\u200B" },
            { 'T', "\u200C" },
            { 'U', "\u200B\u200B\u200C" },
            { 'V', "\u200B\u200B\u200B\u200C" },
            { 'W', "\u200B\u200C\u200C" },
            { 'X', "\u200C\u200B\u200B\u200C" },
            { 'Y', "\u200C\u200B\u200C\u200C" },
            { 'Z', "\u200C\u200C\u200B\u200B" },
            { ' ', "\u2060" }
        };

        /// <summary>
        /// Lit la saisie de l'utilisateur
        /// </summary>
        /// <returns>Le texte saisi</returns>
        public string GetInput()
        {
            return Console.ReadLine() ?? "";
        }

        /// <summary>
        /// Affiche le menu et lance l'encodage ou le décodage
        /// </summary>
        public void Convert()
        {
            Console.Clear();
            Console.Write(STEGANOGRAPHY_MENU);

            switch (GetInput())
            {
                case "1":
                    Console.Clear();
                    Console.Write("Texte porteur (ce que l'on verra) : ");
                    string coverText = GetInput();
                    Console.Write("Message secret à cacher (A-Z et espace) : ");
                    string secret = GetInput();
                    Console.WriteLine(Encode(coverText, secret));
                    break;
                case "2":
                    Console.Clear();
                    string filePath = Path.Combine(_path, "stegano.txt");
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine("Erreur : le fichier stegano.txt est introuvable.");
                        break;
                    }

                    string fileContent;
                    using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
                    {
                        fileContent = reader.ReadToEnd();
                    }

                    Console.WriteLine($"Message décodé : {Decode(fileContent)}");
                    break;
                default:
                    Console.WriteLine("Option inconnue. Veuillez réessayer (1 ou 2).");
                    break;
            }
        }

        /// <summary>
        /// Cache un message secret en Morse dans un texte porteur et l'enregistre dans stegano.txt
        /// </summary>
        /// <param name="coverText">Texte visible porteur</param>
        /// <param name="secret">Message secret à cacher (A-Z et espace)</param>
        /// <returns>Message de confirmation ou d'erreur</returns>
        public string Encode(string coverText, string secret)
        {
            if (string.IsNullOrEmpty(coverText) || string.IsNullOrEmpty(secret))
            {
                return "Erreur : le texte porteur et le message secret ne peuvent pas être vides.";
            }

            string upperSecret = secret.ToUpper();
            string markers = "";

            foreach (char wordChar in upperSecret)
            {
                if (wordChar == ' ')
                {
                    markers += "\u2060";
                }
                else if (wordChar >= 'A' && wordChar <= 'Z')
                {
                    markers += StegoDictionary[wordChar] + "\u200D";
                }
                else
                {
                    return $"Erreur : caractère non valide '{wordChar}' (uniquement A-Z et espace).";
                }
            }

            if (coverText.Length < markers.Length)
            {
                return $"Erreur : texte porteur trop court ({coverText.Length} caractères, il en faut au moins {markers.Length}).";
            }

            string stegoText = "";
            for (int i = 0; i < coverText.Length; i++)
            {
                stegoText += coverText[i];
                if (i < markers.Length)
                {
                    stegoText += markers[i];
                }
            }

            string filePath = Path.Combine(_path, "stegano.txt");
            using (StreamWriter outputFile = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                outputFile.Write(stegoText);
            }

            return $"Le texte avec stéganographie a été sauvegardé dans : {filePath}";
        }

        /// <summary>
        /// Extrait et décode le message caché dans un texte stéganographié
        /// </summary>
        /// <param name="stegoText">Texte contenant les marqueurs invisibles</param>
        /// <returns>Le message décodé ou un message d'erreur</returns>
        public string Decode(string stegoText)
        {
            string invisibleChars = "";

            foreach (char wordChar in stegoText)
            {
                if (wordChar == '\u200B' || wordChar == '\u200C' || wordChar == '\u200D' || wordChar == '\u2060')
                {
                    invisibleChars += wordChar;
                }
            }

            if (invisibleChars.Length == 0)
            {
                return "Erreur : aucun marqueur invisible détecté dans ce texte.";
            }

            string result = "";
            string currentCode = "";

            foreach (char marker in invisibleChars)
            {
                if (marker == '\u200B' || marker == '\u200C')
                {
                    currentCode += marker;
                }
                else if (marker == '\u200D')
                {
                    foreach (KeyValuePair<char, string> entry in StegoDictionary)
                    {
                        if (entry.Value == currentCode)
                        {
                            result += entry.Key;
                            break;
                        }
                    }

                    currentCode = "";
                }
                else if (marker == '\u2060')
                {
                    result += " ";
                }
            }

            return result;
        }
    }
}
