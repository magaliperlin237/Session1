using ConsoleApp;

//using var context = new ConsoleDbContext();


var gen = new ImageTextMarker();
var path = "C:\\Users\\USER\\Documents\\myLocalVsCode";
gen.MarkTextInImage(path + "\\using1.png", path + "\\using2.png", "EtudiantService");


return;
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





