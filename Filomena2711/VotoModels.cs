using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Filomena2711
{
    internal class VotoModels
    {
        private int valore; // 18-30
        private string materia; 

        public VotoModels(int valore, string materia)
        {
            this.valore = valore;
            this.materia = materia;
        }
        public int Valore => valore;
        public string Materia => materia;

        public override string ToString()
        {
            return $"{valore} ({materia})";
        }
    }
}
