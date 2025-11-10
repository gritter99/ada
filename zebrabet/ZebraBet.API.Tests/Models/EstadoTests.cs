using ZebraBet.API.Models;
using Xunit;

namespace ZebraBet.API.Tests.Models
{
    public class EstadoTests
    {
        [Fact]
        public void Constructor_ComParametrosValidos_DeveCriarEstado()
        {
            // Act
            var estado = new Estado(1, "São Paulo", "SP");

            // Assert
            Assert.Equal(1, estado.Id);
            Assert.Equal("São Paulo", estado.Nome);
            Assert.Equal("SP", estado.Sigla);
        }

        [Fact]
        public void Constructor_NomeVazio_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Estado(1, "", "SP"));
        }

        [Fact]
        public void Constructor_NomeNulo_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Estado(1, null!, "SP"));
        }

        [Fact]
        public void Constructor_NomeMaiorQue20Caracteres_DeveLancarExcecao()
        {
            // Arrange
            var nomeLongo = new string('A', 21);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Estado(1, nomeLongo, "SP"));
            Assert.Contains("20 caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_NomeExatamente20Caracteres_DeveCriarEstado()
        {
            // Arrange
            var nome = new string('A', 20);

            // Act
            var estado = new Estado(1, nome, "SP");

            // Assert
            Assert.Equal(nome, estado.Nome);
        }

        [Fact]
        public void Constructor_SiglaVazia_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Estado(1, "São Paulo", ""));
        }

        [Fact]
        public void Constructor_SiglaNula_DeveLancarExcecao()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Estado(1, "São Paulo", null!));
        }

        [Fact]
        public void Constructor_SiglaComUmCaractere_DeveLancarExcecao()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Estado(1, "São Paulo", "S"));
            Assert.Contains("DOIS caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_SiglaComTresCaracteres_DeveLancarExcecao()
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Estado(1, "São Paulo", "SPA"));
            Assert.Contains("DOIS caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_SiglaComDoisCaracteres_DeveCriarEstado()
        {
            // Act
            var estado = new Estado(1, "São Paulo", "SP");

            // Assert
            Assert.Equal("SP", estado.Sigla);
        }
    }
}

