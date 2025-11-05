using System;

namespace BE_U1_W1_D3
{
    internal class ContoCorrente
    {
        public string Nome { get; private set; }
        public string Cognome { get; private set; }
        public bool ContoAttivo { get; private set; }
        public decimal Saldo { get; private set; }

        // Costruttore
        public ContoCorrente(string nome, string cognome, decimal primoVersamento)
        {
            Nome = nome;
            Cognome = cognome;
            Saldo = primoVersamento;
            if (primoVersamento >= 1000)
            {
                ContoAttivo = true;
                Console.WriteLine($"Apertura del conto corrente intestato a {Nome} {Cognome} avvenuta con successo. Saldo iniziale: {Saldo}Euro");
            }
            else
            {
                ContoAttivo = false;
                Console.WriteLine("Errore: L'apertura del conto non è andata a buon fine. È richiesto un versamento minimo di 1000Euro.");
            }
        }

        // Versamento
        public void Versamento(decimal importo)
        {            
            Saldo += importo;

            if (!ContoAttivo)
            {
                if (Saldo >= 1000)
                {
                    ContoAttivo = true;
                    Console.WriteLine("L'attivazione del tuo conto è andata a buon fine.");

                }
                else
                {
                    Console.WriteLine("Attenzione: il saldo non è sufficiente ai fini dell'attivazione del conto."); 
                }
                
            }

            if (importo <= 0)
            {
                Console.WriteLine("Errore: l'importo del versamento deve essere positivo.");
                return;
            }

            Console.WriteLine($"Versamento di {importo}Euro effettuato con successo. Nuovo saldo: {Saldo}Euro");
        }

        // Prelievo
        public void Prelievo(decimal importo)
        {
            if (!ContoAttivo)
            {
                Console.WriteLine("Errore: Il conto non è attivo, impossibile effettuare il prelievo.");
                return;
            }

            if (importo <= 0)
            {
                Console.WriteLine("Errore: L'importo del prelievo deve essere positivo.");
                return;
            }

            if (Saldo < importo)
            {
                Console.WriteLine("Errore: Fondi insufficienti.");
                return;
            }

            Saldo -= importo;
            Console.WriteLine($"Prelievo di {importo}Euro autorizzato. Saldo residuo: {Saldo}Euro");
        }
    }
}


//Esercizio 2
