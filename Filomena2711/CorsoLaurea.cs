using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filomena2711
{
  
    public class CorsoLaurea
    {
        private string codice;
        private string nomeCorso;
        private ArrayList professori;

        public CorsoLaurea(string codice, string nomeCorso)
        {
            this.codice = codice;
            this.nomeCorso = nomeCorso;
            this.professori = new ArrayList(); // inizializzo la lista
        }

        // PROPRIETÀ
        public string Codice => codice;
        public string NomeCorso => nomeCorso;
        public ArrayList Professori => professori;

        // METODO PER AGGIUNGERE UN PROFESSORE
        public void AggiungiProfessore(ProfessoreModels p)
        {
            if (!professori.Contains(p))
                professori.Add(p);
        }

        // METODO PER VERIFICARE SE UNA MATERIA ESISTE NEL CORSO
        public bool MateriaEsiste(string materia)
        {
            foreach (ProfessoreModels p in professori)
            {
                if (p.MateriaInsegnamento == materia)
                    return true;
            }
            return false;
        }
    }

}
