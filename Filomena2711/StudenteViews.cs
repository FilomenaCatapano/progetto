using System;
using System.Collections;
using Filomena2711.Models;

namespace Filomena2711.Views
{
    public class StudenteViews
    {
        // la view gestisce solo la presentazione dei dati e l’interazione con l’utente
        // mostra l'interfaccia menù
        public void StampaMenu()
        {
            Console.WriteLine("Cosa vuoi fare?"); // chiedo all'utente cosa vuole fare
            Console.WriteLine("1. Aggiungi uno studente all'elenco");
            Console.WriteLine("2. Cercare uno studente per matricola");
            Console.WriteLine("3. Aggiungere voto allo studente");
            Console.WriteLine("4. Visualizzare l'elenco degli studenti");
            Console.WriteLine("5. Trovare lo studente con media più alta");
            Console.WriteLine("6. Esci");
        }

        // non modifica studente, si limita a mostrarne i dati
        public void StampaStudente(StudenteModels s)
        {
            Console.WriteLine(s.ToString());

            // scorri gli oggetti VotoModels
            foreach (VotoModels voto in s.GetVoti())
            {
                Console.WriteLine($"  Voto: {voto.Valore} - Materia: {voto.Materia}");
            }
        }

        public void StampaMessaggio(string msg)
        {
            Console.WriteLine(msg);
        }

        // legge l'input dall'utente e lo passerà al controller
        public string LeggiInput(string msg)
        {
            Console.Write(msg);
            return Console.ReadLine();
        }
    }
}
