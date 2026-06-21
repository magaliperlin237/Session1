using ConsoleApp;

using var context = new ConsoleDbContext();



var etudiant = new Etudiant()
{
    ID = 2,
    Nom = "FOSSI",
    Prenom = "Lena",
    Sexe = "F",
};


IEtudiantService etudiantService = new EtudiantService();

etudiantService.CreerEtudiant(new Etudiant { ID = 1, Nom = "Magali", Prenom = "Perlin", Sexe = "M"});
etudiantService.CreerEtudiant(new Etudiant { ID = 2, Nom = "Jeanette", Prenom = "Doe", Sexe = "F"});
etudiantService.CreerEtudiant(new Etudiant { ID = 3, Nom = "John", Prenom = "Doe", Sexe = "M"});

etudiantService.SupprimerEtudiant(2);

etudiantService.AfficherEtudiants();





