using Moq; // Framework de mocking pour simuler les dépendances
using BackOnWay.Dtos.Utilisateur.Passager;
using BackOnWay.Metier.Utilisateur.Passager;
using BackOnWay.Models;
using BackOnWay.Repository.Utilisateur.Passager;

namespace UnitTestOnway
{
    [TestClass]
    public sealed class ParticiperCovoitMetierTests
    {
        // Déclaration du mock du repository
        private Mock<IParticiperCovoitRepo> _mockRepo;

        // Instance de la classe métier à tester
        private ParticiperCovoitMetier _metier;

        // Méthode exécutée avant chaque test : initialise le mock et l’instance à tester
        [TestInitialize]
        public void Setup()
        {
            _mockRepo = new Mock<IParticiperCovoitRepo>();
            _metier = new ParticiperCovoitMetier(_mockRepo.Object);
        }

        // Méthode utilitaire pour créer un DTO de réservation avec des valeurs par défaut
        private ParticiperCovoitDto CreateReservationDto(int utilId = 1, int covoitId = 2, byte nbSiege = 1)
        {
            return new ParticiperCovoitDto
            {
                ResaUtil = utilId, // ID utilisateur
                ResaCovoit = covoitId, // ID du covoiturage
                ResaNbSiege = nbSiege, // Nombre de sièges réservés
                ResaDate = DateOnly.FromDateTime(DateTime.Today) //Date du jour
            };
        }

        // Test : pas assez de sièges disponibles -> doit retourner 1
        [TestMethod]
        public void Should_Return1_When_NotEnoughSeats()
        {
            var dto = CreateReservationDto();
            _mockRepo.Setup(r => r.GetNbSiegeRestant(dto.ResaCovoit)).Returns(0); // Simule 0 siège restant

            var result = _metier.InsertReservationCovoit(dto);

            Assert.AreEqual(1, result); // Attendu : code 1
        }

        // Test : solde utilisateur insuffisant -> doit retourner 2
        [TestMethod]
        public void Should_Return2_When_InsufficientBalance()
        {
            var dto = CreateReservationDto();
            _mockRepo.Setup(r => r.GetNbSiegeRestant(dto.ResaCovoit)).Returns(2); // Simule sièges disponibles
            _mockRepo.Setup(r => r.GetSoldeUtil(dto.ResaUtil)).Returns(0); // Simule solde à 0

            var result = _metier.InsertReservationCovoit(dto);

            Assert.AreEqual(2, result); // Attendu : code 2
        }

        // Test : tout fonctionne, réservation et mise à jour du solde réussies -> retourne 3
        [TestMethod]
        public void Should_Return3_When_ReservationAndSoldeUpdateSucceed()
        {
            var dto = CreateReservationDto();
            _mockRepo.Setup(r => r.GetNbSiegeRestant(dto.ResaCovoit)).Returns(3);
            _mockRepo.Setup(r => r.GetSoldeUtil(dto.ResaUtil)).Returns(5);
            _mockRepo.Setup(r => r.InsertReservationCovoit(It.IsAny<Reservations>())).Returns(1); // Réservation OK
            _mockRepo.Setup(r => r.UpdateSoleCreditUtil(dto.ResaUtil, 4)).Returns(1); // Solde mis à jour OK

            var result = _metier.InsertReservationCovoit(dto);

            Assert.AreEqual(3, result); // Attendu : code 3
        }

        // Test : réservation OK mais la mise à jour du solde échoue ->retourne 4
        [TestMethod]
        public void Should_Return4_When_ReservationSucceedsButSoldeUpdateFails()
        {
            var dto = CreateReservationDto();
            _mockRepo.Setup(r => r.GetNbSiegeRestant(dto.ResaCovoit)).Returns(2);
            _mockRepo.Setup(r => r.GetSoldeUtil(dto.ResaUtil)).Returns(2);
            _mockRepo.Setup(r => r.InsertReservationCovoit(It.IsAny<Reservations>())).Returns(1); // Réservation OK
            _mockRepo.Setup(r => r.UpdateSoleCreditUtil(dto.ResaUtil, 1)).Returns(0); // Échec MAJ solde

            var result = _metier.InsertReservationCovoit(dto);

            Assert.AreEqual(4, result); // Attendu : code 4
        }

        // Test : échec de l’insertion de la réservation -> retourne 0
        [TestMethod]
        public void Should_Return0_When_InsertReservationFails()
        {
            var dto = CreateReservationDto();
            _mockRepo.Setup(r => r.GetNbSiegeRestant(dto.ResaCovoit)).Returns(2);
            _mockRepo.Setup(r => r.GetSoldeUtil(dto.ResaUtil)).Returns(2);
            _mockRepo.Setup(r => r.InsertReservationCovoit(It.IsAny<Reservations>())).Returns(0); // Échec insertion

            var result = _metier.InsertReservationCovoit(dto);

            Assert.AreEqual(0, result); // Attendu : code 0
        }

    }
}
