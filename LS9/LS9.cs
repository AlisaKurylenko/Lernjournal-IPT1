Console.WriteLine("Artikelname: "); 
string artikelname = Console.ReadLine(); 

Console.WriteLine("Einzelpreis: ");
decimal einzelpreisdec = decimal.Parse(Console.ReadLine());

if (einzelpreisdec <= 0)
{
    do
    {
       Console.WriteLine("Ungültige Preis. Wählen Sie bitte andere: "); 
       einzelpreisdec = int.Parse(Console.ReadLine());
    } while (einzelpreisdec <= 0);
}

int mengeint;
bool istZahl; 
do
{
    Console.WriteLine("Menge: ");
    istZahl = int.TryParse(Console.ReadLine(), out mengeint);

    if (!istZahl || mengeint < 1)

    {
        Console.WriteLine("Ungültige Menge. Bitte wählen Sie andere.");
    } 
}while (!istZahl || mengeint < 1);
Console.WriteLine("Menge übernommen.");

Console.WriteLine("----- Ihre Einkauf -----");
Console.WriteLine("Artikelname: " + artikelname); 
Console.WriteLine("Einzelpreis: " + einzelpreisdec + " CHF");
Console.WriteLine("Menge: " + mengeint); 
decimal gesamtpreis = 0;
decimal rabatt;

if (mengeint > 4)
{
    rabatt = 20;
}
else if (mengeint > 2)
{
    rabatt = 10;    
}
else
{
   rabatt = 0; 
}

for (int i = 1; i <= mengeint; i++)
{
    Console.WriteLine("Etikette " + i + ": " + artikelname);
}
decimal zwischenpreis = einzelpreisdec * mengeint;
decimal rabattbetrag = zwischenpreis * rabatt/100;
gesamtpreis = zwischenpreis - rabattbetrag;
Console.WriteLine("Gesamtpreis: " + zwischenpreis);
Console.WriteLine("Rabat: " + rabatt + "%");
Console.WriteLine("Gesamtpreis mit Rabatt: " + gesamtpreis + " CHF");
Console.WriteLine("Danke für ihre Einkauf :)");
Console.WriteLine("------------------------");