using P_114_Couteau_Suisse_Martin;
CodificationMorse codificationMorse = new CodificationMorse();
ConversionBases conversionBases = new ConversionBases();
bool exit = true;
while (exit)
{
    Menu.ShowMenu();
    Menu.ShowOptions();
    Menu.AskQuestion();
    string? choix = Console.ReadLine();
    switch (choix)
    {
        case "1":
            codificationMorse.AskTranslate();
            break;
        case "2":
            conversionBases.Convert();
            break;
        case "3":
            Console.WriteLine("a");
            break;
        case "4":
            exit = false;
            break;
        default:
            Console.WriteLine("Aucune option a était choisi, essayez de nouveau");
            break;
    }
}
