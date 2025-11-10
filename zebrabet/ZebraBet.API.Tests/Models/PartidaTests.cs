using ZebraBet.API.Models;
using Xunit;

namespace ZebraBet.API.Tests.Models
{
    public class PartidaTests
    {
        [Fact]
        public void Constructor_ComParametrosValidos_DeveCriarPartida()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act
            var partida = new Partida(1, 1, 2, 0, 0, dataPartida);

            // Assert
            Assert.Equal(1, partida.Id);
            Assert.Equal(1, partida.EquipeVisitanteId);
            Assert.Equal(2, partida.EquipeMandanteId);
            Assert.Equal(0, partida.GolsVisitante);
            Assert.Equal(0, partida.GolsMandante);
            Assert.Equal(dataPartida, partida.DataPartida);
        }

        [Fact]
        public void Constructor_EquipeVisitanteIdZero_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 0, 2, 0, 0, dataPartida));
            Assert.Contains("Equipe visitante", ex.Message);
        }

        [Fact]
        public void Constructor_EquipeVisitanteIdNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, -1, 2, 0, 0, dataPartida));
            Assert.Contains("Equipe visitante", ex.Message);
        }

        [Fact]
        public void Constructor_EquipeMandanteIdZero_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, 0, 0, 0, dataPartida));
            Assert.Contains("Equipe mandante", ex.Message);
        }

        [Fact]
        public void Constructor_EquipeMandanteIdNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, -1, 0, 0, dataPartida));
            Assert.Contains("Equipe mandante", ex.Message);
        }

        [Fact]
        public void Constructor_GolsVisitanteNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, 2, -1, 0, dataPartida));
            Assert.Contains("Gols da equipe visitante", ex.Message);
        }

        [Fact]
        public void Constructor_GolsMandanteNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, 2, 0, -1, dataPartida));
            Assert.Contains("Gols da equipe mandante", ex.Message);
        }

        [Fact]
        public void Constructor_GolsVisitanteZero_DeveCriarPartida()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act
            var partida = new Partida(1, 1, 2, 0, 1, dataPartida);

            // Assert
            Assert.Equal(0, partida.GolsVisitante);
        }

        [Fact]
        public void Constructor_GolsMandanteZero_DeveCriarPartida()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(2);

            // Act
            var partida = new Partida(1, 1, 2, 1, 0, dataPartida);

            // Assert
            Assert.Equal(0, partida.GolsMandante);
        }

        [Fact]
        public void Constructor_DataPartidaHoje_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, 2, 0, 0, dataPartida));
            Assert.Contains("um dia de antecedência", ex.Message);
        }

        [Fact]
        public void Constructor_DataPartidaPassado_DeveLancarExcecao()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(-1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Partida(1, 1, 2, 0, 0, dataPartida));
            Assert.Contains("um dia de antecedência", ex.Message);
        }

        [Fact]
        public void Constructor_DataPartidaExatamenteUmDiaNoFuturo_DeveCriarPartida()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(1);

            // Act
            var partida = new Partida(1, 1, 2, 0, 0, dataPartida);

            // Assert
            Assert.Equal(dataPartida, partida.DataPartida);
        }

        [Fact]
        public void Constructor_DataPartidaMaisDeUmDiaNoFuturo_DeveCriarPartida()
        {
            // Arrange
            var dataPartida = DateTime.Today.AddDays(5);

            // Act
            var partida = new Partida(1, 1, 2, 0, 0, dataPartida);

            // Assert
            Assert.Equal(dataPartida, partida.DataPartida);
        }
    }
}

