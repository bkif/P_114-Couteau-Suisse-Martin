using System.Diagnostics;
string mot = Console.ReadLine().ToUpper();
Dictionary<char, string> morse = new Dictionary<char, string>()
{
    {'A', ".-" },   {'N', "-." },   {'0', "----" },
    {'B', "-..." }, {'O', "---" },  {'1', ".---" },
    {'C', "-.-." }, {'P', ".--." }, {'2', "..---" },
    {'D', "-.." },  {'R', ".-." },  {'3', "...--"},
    {'E', "." },    {'S', "..." },  {'4', "....-" },
    {'F', "..-." }, {'T', "-" },    {'5', "...." },
    {'G', "--." },  {'U', "..-" },  {'6', "-...." },
    {'H', "...." }, {'V', "...-" }, {'7', "--..." },
    {'I', ".." },   {'W', ".--" },  {'8', "---.." },
    {'K', "-.-" },  {'X', ".--" },  {'9', "----." },
    {'L', ".-.." }, {'Y', "-.--" }, {' ',"/" },
    {'M', "--" },   {'Z', "--.." },
};
foreach (char c in mot)
{
    if (morse.ContainsKey(c))
    {
        Console.Write(morse[c] + " ");
    }
    else
    {
        Console.Write("erreur");
    }
}
