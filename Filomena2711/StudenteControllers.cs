using System;
using System.Collections;
using Filomena2711.Models;
using Filomena2711.Views;

namespace Filomena2711.Controllers
{
    public class StudenteControllers
    {
        // il controler riceve l'input dall'utente tramite la view, chiama poi i metodi del Model
        private ArrayList studenti = new ArrayList();
        private StudenteViews view = new StudenteViews();
        private StudenteRepositories repo = new StudenteRepositories();

        public void Run()
        {
            int scelta;
            do
            {   // ricorro alla view per stampare il menù
                view.StampaMenu();
                string input = view.LeggiInput("Inserisci scelta: ");
                if (!int.TryParse(input, out scelta))
                {
                    view.StampaMessaggio("Inserisci un numero valido!");
                    continue;
                }
                switch (scelta)
                {   

                    // ora richiamo solo le funzioni
                    case 1: 
                        AggiungiStudente();
                        break;
                    case 2: 
                        CercaStudente(); 
                        break;
                    case 3: 
                        AggiungiVoto(); 
                        break;
                    case 4: 
                        VisualizzaTutti(); 
                        break;
                    case 5: 
                        TrovaMigliore(); 
                        break;
                    case 6: 
                        view.StampaMessaggio("Uscita..."); 
                        break;
                    default: 
                        view.StampaMessaggio("Scelta non valida."); 
                        break;
                }

            } while (scelta != 6);
        }

        private StudenteModels TrovaPerMatricola(string matricola)
        {
            foreach (StudenteModels s in studenti)
                if (s.Matricola == matricola)
                    return s;
            return null;
        }

        private void AggiungiStudente()
        {
            string matricola = view.LeggiInput("Inserisci matricola: ");

            if (repo.TrovaPerMatricola(matricola) != null)
            {
                view.StampaMessaggio("Studente già esistente!");
                return;
            }

            string nome = view.LeggiInput("Nome: ");
            string cognome = view.LeggiInput("Cognome: ");
            //???? CorsoLaurea corso = view.LeggiInput("Inserisci il corso di laurea a cui sei iscritto: ");

            StudenteModels s = new StudenteModels( nome,  cognome,  matricola);

            if (repo.Aggiungi(s))
                view.StampaMessaggio("Studente aggiunto!");
            else
                view.StampaMessaggio("Errore durante l'aggiunta.");
        }

        private void CercaStudente()
        {
            string matricola = view.LeggiInput("Inserisci matricola: ");

            StudenteModels s = repo.TrovaPerMatricola(matricola);

            if (s == null)
                view.StampaMessaggio("Studente non trovato.");
            else
                view.StampaStudente(s);
        }


        private void AggiungiVoto()
        {
            string matricola = view.LeggiInput("Matricola studente: ");

            StudenteModels s = repo.TrovaPerMatricola(matricola);

            if (s == null)
            {
                view.StampaMessaggio("Studente non trovato.");
                return;
            }

            string input = view.LeggiInput("Inserisci voto (18-30): ");

            if (!int.TryParse(input, out int voto))
            {
                view.StampaMessaggio("Devi inserire un numero!");
                return;
            }
            string materia = view.LeggiInput("Inserisci la materia: ");

            if (s.AggiungiVoto(voto, materia))
            {
                // StudenteModels deve avere AggiungiVoto con materia
                view.StampaMessaggio("Voto aggiunto!");
            }
            else
            {
                view.StampaMessaggio("Voto non valido!");
            }

        }

        private void VisualizzaTutti()
        {   
            var lista=repo.TrovaTutti();
            if (lista.Count == 0)
            {
                view.StampaMessaggio("Nessuno studente presente.");
                return;
            }

            foreach (StudenteModels s in lista)
                view.StampaStudente(s);
        }

        private void TrovaMigliore()
        {
            StudenteModels migliore=repo.TrovaMigliore();
            if (migliore == null)
            {
                view.StampaMessaggio("Nessuno studente presente.");
                return;
            }
            view.StampaMessaggio("Studente con media più alta:");
            view.StampaStudente(migliore);
        }
    }
}
