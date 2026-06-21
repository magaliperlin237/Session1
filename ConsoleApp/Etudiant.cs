using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Etudiant
    {
        public int ID { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }

        public void Afficher()
        {
            Console.WriteLine($"ID: {ID}, Nom : {Nom}, Prénom: {Prenom}, Sexe: {Sexe}");
        }

    }
}
