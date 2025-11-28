using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filomena2711
{
    public class ProfessoreModels
    {
        private string nome;
        private string cognome;
        private string codiceId;
        private string materiaInsegnamento;

        public ProfessoreModels(string nome, string cognome, string matricola)
        {
            this.nome = nome;
            this.cognome = cognome;
            this.codiceId = codiceId;
            this.materiaInsegnamento = materiaInsegnamento;
        }

        public string Nome => nome;
        public string Cognome => cognome;
        public string CodiceId => codiceId;
        public string MateriaInsegnamento => materiaInsegnamento;
        // quindi qui ogni professore ha una materia di insegnamento
    }
}
