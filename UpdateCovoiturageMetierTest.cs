// Importation des dépendances nécessaires
using BackOnWay.Dtos.Utilisateur.Conducteur;
using BackOnWay.Metier.Utilisateur.Conducteur;
using BackOnWay.Models;
using BackOnWay.Repository.Utilisateur.Conducteur;
using Moq;

namespace UnitTestOnway;
// Attribut indiquant que cette classe contient des tests unitaires
[TestClass]
public class UpdateCovoiturageMetierTest
{
    // Simulation du dépôt utilisé pour les opérations de covoiturage
    private Mock<IUpdateCovoitRepo> _mockRepo;

    // Instance de la classe métier à tester
    private UpdateCovoitMetier _metier;

    // S'exécute avant chaque test pour initialiser les objets nécessaires
    [TestInitialize]
    public void Setup()
    {
        // On crée une "fausse" version du dépôt à l'aide de Moq
        _mockRepo = new Mock<IUpdateCovoitRepo>();

        // On instancie la classe métier en lui passant le faux dépôt
        _metier = new UpdateCovoitMetier(_mockRepo.Object);
    }

    // Méthode qui crée un objet UpdateCovoitDto rempli avec des données fictives
    private UpdateCovoitDto CreateUpdateDto()
    {
        return new UpdateCovoitDto
        {
            CovoitId = 1,
            CovoitDate = DateOnly.FromDateTime(DateTime.Now),
            CovoitDep = TimeOnly.FromDateTime(DateTime.Now),
            CovoitArr = TimeOnly.FromDateTime(DateTime.Now),
            CovoitAnimaux = true,
            CovoitFumeur = true,
            CovoitMusique = true,
            CovoitPrix = 20,
            CovoitStatut = "En attente"

        };
    }
    [TestMethod]
    public void Should_Return_Zero_When_UpdateCovoit_Fails_Due_Server_Error()
    {
        // Création d'un DTO à tester
        UpdateCovoitDto dto = CreateUpdateDto();

        // Simulation : le covoiturage est "En attente"
        _mockRepo.Setup(r => r.GetStatutCovoit(dto.CovoitId)).Returns("En attente");

        // Simulation : la mise à jour échoue (0 lignes modifiées)
        _mockRepo.Setup(r => r.UpdateCovoit(It.IsAny<Covoiturages>())).Returns(0);
        
        // Exécution de la méthode testée
        var result = _metier.UpdateCovoit(dto);

        // Vérifie que le résultat est bien égal à 3 (code d'erreur pour échec serveur)
        Assert.AreEqual(3, result);
    }

    [TestMethod]
    public void Should_Return_Two_When_UpdateCovoit_Succeed()
    {
        UpdateCovoitDto dto = CreateUpdateDto();

        _mockRepo.Setup(r => r.GetStatutCovoit(dto.CovoitId)).Returns("Démarré");

        // Simulation d'une mise à jour réussie 
        _mockRepo.Setup(r => r.UpdateCovoit(It.IsAny<Covoiturages>())).Returns(2);

        // Exécution de la méthode testée
        var result = _metier.UpdateCovoit(dto);

        // Vérifie que le résultat est bien égal à 2
        Assert.AreEqual(2, result);
    }

    [TestMethod]
    public void Should_Return_One_When_UpdateCovoit_Fails_Due_CovoitStatut_Complete()
    {
        UpdateCovoitDto dto = CreateUpdateDto();

        // Simulation : le covoiturage est déjà terminé, donc plus modifiable
        _mockRepo.Setup(r => r.GetStatutCovoit(dto.CovoitId)).Returns("Terminer");

        // Même si la méthode essaie de mettre à jour, on renvoie 1 
        _mockRepo.Setup(r => r.UpdateCovoit(It.IsAny<Covoiturages>())).Returns(1);

        // Exécution de la méthode testée
        var result = _metier.UpdateCovoit(dto);

        // Vérifie que le résultat est bien égal à 1
        Assert.AreEqual(1, result);
    }
}
