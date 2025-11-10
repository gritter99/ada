using ZebraBet.API.Models;
using Xunit;

namespace ZebraBet.API.Tests.Models
{
    public class ApostaTests
    {
        [Fact]
        public void Constructor_ComParametrosValidos_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act
            var aposta = new Aposta(1, 1, 1, 2, 1, dataAposta);

            // Assert
            Assert.Equal(1, aposta.Id);
            Assert.Equal(1, aposta.PartidaId);
            Assert.Equal(1, aposta.UsuarioId);
            Assert.Equal(2, aposta.GolsVisitante);
            Assert.Equal(1, aposta.GolsMandante);
            Assert.Equal(dataAposta, aposta.DataAposta);
        }

        [Fact]
        public void Constructor_PartidaIdZero_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 0, 1, 2, 1, dataAposta));
            Assert.Contains("Partida", ex.Message);
        }

        [Fact]
        public void Constructor_PartidaIdNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, -1, 1, 2, 1, dataAposta));
            Assert.Contains("Partida", ex.Message);
        }

        [Fact]
        public void Constructor_UsuarioIdZero_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, 0, 2, 1, dataAposta));
            Assert.Contains("Usuário", ex.Message);
        }

        [Fact]
        public void Constructor_UsuarioIdNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, -1, 2, 1, dataAposta));
            Assert.Contains("Usuário", ex.Message);
        }

        [Fact]
        public void Constructor_GolsVisitanteNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, 1, -1, 1, dataAposta));
            Assert.Contains("Palpite de gols da equipe visitante", ex.Message);
        }

        [Fact]
        public void Constructor_GolsMandanteNegativo_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, 1, 2, -1, dataAposta));
            Assert.Contains("Palpite de gols da equipe mandante", ex.Message);
        }

        [Fact]
        public void Constructor_GolsVisitanteZero_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act
            var aposta = new Aposta(1, 1, 1, 0, 1, dataAposta);

            // Assert
            Assert.Equal(0, aposta.GolsVisitante);
        }

        [Fact]
        public void Constructor_GolsMandanteZero_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(1);

            // Act
            var aposta = new Aposta(1, 1, 1, 1, 0, dataAposta);

            // Assert
            Assert.Equal(0, aposta.GolsMandante);
        }

        [Fact]
        public void Constructor_DataApostaPassado_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(-1);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, 1, 2, 1, dataAposta));
            Assert.Contains("passado", ex.Message);
        }

        [Fact]
        public void Constructor_DataApostaHoje_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today;

            // Act
            var aposta = new Aposta(1, 1, 1, 2, 1, dataAposta);

            // Assert
            Assert.Equal(dataAposta, aposta.DataAposta);
        }

        [Fact]
        public void Constructor_DataApostaMaisDeUmaSemanaNoFuturo_DeveLancarExcecao()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(8);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Aposta(1, 1, 1, 2, 1, dataAposta));
            Assert.Contains("uma semana no futuro", ex.Message);
        }

        [Fact]
        public void Constructor_DataApostaExatamenteUmaSemanaNoFuturo_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(7);

            // Act
            var aposta = new Aposta(1, 1, 1, 2, 1, dataAposta);

            // Assert
            Assert.Equal(dataAposta, aposta.DataAposta);
        }

        [Fact]
        public void Constructor_DataApostaMenosDeUmaSemanaNoFuturo_DeveCriarAposta()
        {
            // Arrange
            var dataAposta = DateTime.Today.AddDays(3);

            // Act
            var aposta = new Aposta(1, 1, 1, 2, 1, dataAposta);

            // Assert
            Assert.Equal(dataAposta, aposta.DataAposta);
        }
    }
}

