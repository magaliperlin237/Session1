namespace ConsoleApp
{
    public interface IEtudiantService
    {
        void CreerEtudiant(Etudiant etudiant);

        void AfficherEtudiants();

        void AfficherEtudiantParId(int Id);

        void SupprimerEtudiant(int Id);
    }
}
