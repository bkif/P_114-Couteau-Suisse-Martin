///ETML 
///Auteur : Martin Ivliev
///Date : 23.12.2026
///Description : Methodes qui permet de encoder ou décoder du texte et le sauvegarder dans un fichier txt
///
using P_114_Couteau_Suisse_Martin;

CodificationMorse codificationMorse = new CodificationMorse();
ConversionBases conversionBases = new ConversionBases();
Steganographie steganographie = new Steganographie();

bool exit = true;

while (exit)
{
    Menu.ShowMenu(); //Affiche le menu
    Menu.ShowOptions(); //Affiche les options disponibles
    Menu.AskQuestion(); //Demande a l'utilisateur de choisir entre les 3 modes différents.
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            codificationMorse.AskTranslate();
            break;
        case "2":
            conversionBases.Convert();
            break;
        case "3":
            steganographie.Convert();
            break;
        case "4":
            exit = false;
            break;
        default:
            Console.WriteLine("Aucune option a était choisi, essayez de nouveau");
            break;
    }
}
