using Filomena2711.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filomena2711
{
    public class StudenteRepositories
    {
        private ArrayList studenti = new ArrayList();

        // Trova uno studente per matricola. Ritorna null se non trovato
        public StudenteModels TrovaPerMatricola(string matricola)
        {
            foreach (StudenteModels s in studenti)
                if (s.Matricola == matricola)
                    return s;

            return null;
        }
        public bool Aggiungi(StudenteModels s)
        {
            if (TrovaPerMatricola(s.Matricola) != null)
                return false;
            studenti.Add(s);
            return true;
        }



        // Restituisce tutti gli studenti, un arraylist
        public ArrayList TrovaTutti()
        {
            return studenti;
        }


        // Trova lo studente con la media più alta. Ritorna null se lista vuota
        public StudenteModels TrovaMigliore()
        {
            if (studenti.Count == 0)
                return null;
            // inizializzo il primo studente della lista
            StudenteModels migliore = (StudenteModels)studenti[0];
            foreach (StudenteModels s in studenti)
                if (s.Media > migliore.Media)
                    migliore = s;

            return migliore;
        }
    }
}
