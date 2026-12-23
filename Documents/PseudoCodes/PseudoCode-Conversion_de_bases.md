fonction ConvertirEnBinaire
    si nombre = 0 ALORS
        RETOURNER "0"
    tant que le nombre > 0 faire
        reste = nombre % 2
        résultat =reste + résultat
        nombre = nombre / 2
    fin
    retourner résultat
fin fonction