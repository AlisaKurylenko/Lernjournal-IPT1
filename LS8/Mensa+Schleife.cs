Console.WriteLine("Artikelname: "); 
string artikelname = Console.ReadLine(); 

Console.WriteLine("Einzelpreis: ");
string einzelpreis = Console.ReadLine();
decimal einzelpreisdec = decimal.Parse(einzelpreis); 
if (einzelpreisdec <= 0)
{
    do
    {
       Console.WriteLine("Ungültige Preis. Wählen Sie bitte andere: "); 
       einzelpreisdec = int.Parse(Console.ReadLine());
    } while (einzelpreisdec <= 0);
}

Console.WriteLine("Menge: "); 
string menge = Console.ReadLine();
int mengeint = int.Parse(menge);
if (mengeint <= 0)
{
    do
    {
       Console.WriteLine("Ungültige Menge. Wählen Sie bitte andere: "); 
       mengeint = int.Parse(Console.ReadLine());
    } while (mengeint <= 0);
}

Console.WriteLine("----- Ihre Einkauf -----");
Console.WriteLine("Artikelname: " + artikelname); 
Console.WriteLine("Einzelpreis: " + einzelpreisdec + " CHF");
Console.WriteLine("Menge: " + mengeint); 
decimal gesamtpreis = 0;
decimal rabatt;

if (mengeint == 3 || mengeint == 4)
{
    rabatt = 10;    
}
    
else if (mengeint > 4)
{
    rabatt = 20;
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