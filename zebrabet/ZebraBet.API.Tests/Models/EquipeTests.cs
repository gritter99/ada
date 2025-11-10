using ZebraBet.API.Models;
using Xunit;

namespace ZebraBet.API.Tests.Models
{
    public class EquipeTests
    {
        [Fact]
        public void Constructor_ComParametrosValidos_DeveCriarEquipe()
        {
            // Act
            var equipe = new Equipe(1, "Flamengo", "RJ");

            // Assert
            Assert.Equal(1, equipe.Id);
            Assert.Equal("Flamengo", equipe.Nome);
            Assert.Equal("RJ", equipe.SiglaEstado);
        }

        [Fact]
        public void Constructor_NomeVazio_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Equipe(1, "", "RJ"));
        }

        [Fact]
        public void Constructor_NomeNulo_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Equipe(1, null!, "RJ"));
        }

        [Fact]
        public void Constructor_NomeMenorQue3Caracteres_DeveLancarExcecao()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Equipe(1, "AB", "RJ"));
            Assert.Contains("3 caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_NomeExatamente3Caracteres_DeveCriarEquipe()
        {
            // Act
            var equipe = new Equipe(1, "ABC", "RJ");

            // Assert
            Assert.Equal("ABC", equipe.Nome);
        }

        [Fact]
        public void Constructor_NomeMaiorQue20Caracteres_DeveLancarExcecao()
        {
            // Arrange
            var nomeLongo = new string('A', 21);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Equipe(1, nomeLongo, "RJ"));
            Assert.Contains("20 caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_NomeExatamente20Caracteres_DeveCriarEquipe()
        {
            // Arrange
            var nome = new string('A', 20);

            // Act
            var equipe = new Equipe(1, nome, "RJ");

            // Assert
            Assert.Equal(nome, equipe.Nome);
        }

        [Fact]
        public void Constructor_SiglaEstadoVazia_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Equipe(1, "Flamengo", ""));
        }

        [Fact]
        public void Constructor_SiglaEstadoNula_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Equipe(1, "Flamengo", null!));
        }
    }
}

