using System;
using BE_U1_W1_D3;
public class Program
{
    static void Main()
    {
        ContoCorrente conto = new ContoCorrente("Federica", "Battaglia", 200); //Creo un nuovo oggetto Conto
        conto.Versamento(650);

        ContoCorrente conto1 = new ContoCorrente("Federica", "Battaglia", 200);
        conto1.Versamento(2000);

         conto1.Prelievo(580);
    } 
}