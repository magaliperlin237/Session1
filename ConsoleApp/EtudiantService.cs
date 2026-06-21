namespace ConsoleApp
{
    public class EtudiantService : IEtudiantService
    {
        private List<Etudiant> Etudiants;

        public EtudiantService()
        {
            Etudiants = new List<Etudiant>();
        }

        public void CreerEtudiant(Etudiant etudiant)
        {
            Etudiants.Add(etudiant);
        }

        public void AfficherEtudiants()
        {
            Etudiants.ForEach(x => x.Afficher());
        }

        public void AfficherEtudiantParId(int Id)
        {
            var etudiant = Etudiants.FirstOrDefault(x => x.ID == Id);

            if (etudiant == null) return;

            etudiant.Afficher();
        }

        public void SupprimerEtudiant(int Id)
        {
            Etudiants = Etudiants.Where(x => x.ID != Id).ToList();
        }
    }
}
