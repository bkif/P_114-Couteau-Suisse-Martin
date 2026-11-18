using P_114_Couteau_Suisse_Martin;
CodificationMorse a = new CodificationMorse();
ConversionBases b = new ConversionBases();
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
            a.traduction();
            break;
        case "2":
            b.conversion();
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
