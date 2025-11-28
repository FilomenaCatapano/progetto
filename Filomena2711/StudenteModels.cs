using System;
using System.Collections;

namespace Filomena2711.Models
{
    public class StudenteModels
    {
        private string nome;
        private string cognome;
        private string matricola;
        private ArrayList voti = new ArrayList();
        private CorsoLaurea corso; // il corso di laurea a cui è iscritto lo studente

        public StudenteModels(string nome, string cognome, string matricola// CorsoLaurea corso)
        {
            this.nome = nome;
            this.cognome = cognome;
            this.matricola = matricola;
            //this.corso = corso;
        }

        public CorsoLaurea Corso => corso;
        public string Nome => nome;
        public string Cognome => cognome;
        public string Matricola => matricola;

        public double Media
        {
            get
            {
                if (voti.Count == 0)
                    return 0;
                double somma = 0;
                foreach (VotoModels v in voti)
                    somma += v.Valore;
                return somma / voti.Count;
            }
        }

        public int NumeroVoti => voti.Count;

        public bool AggiungiVoto(int valore, string materia)
        {
            // controlla che la materia sia presente nel corso di laurea
            if (!corso.MateriaEsiste(materia))
                return false;

            if (valore < 18 || valore > 30)
                return false;

            voti.Add(new VotoModels(valore, materia));
            return true;
        }

        public void RimuoviUltimo()
        {
            if (voti.Count > 0)
                voti.RemoveAt(voti.Count - 1);
        }

        public ArrayList GetVoti() => voti;

        public override string ToString()
        {
            string votiString = "";

            if (voti.Count == 0)
                votiString = "Nessun voto";
            else
            {
                foreach (VotoModels v in voti)
                    votiString += $"{v.Valore} ({v.Materia}), ";
                votiString = votiString.TrimEnd(',', ' '); // rimuove l'ultima virgola
            }

            return $"Studente: {nome} {cognome}, Matricola: {matricola}, Corso: {corso.NomeCorso}, Media: {Media:F2}, Voti: {votiString}";
        }
    }
}

