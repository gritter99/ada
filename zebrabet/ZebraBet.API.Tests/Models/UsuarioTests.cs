using ZebraBet.API.Models;
using Xunit;

namespace ZebraBet.API.Tests.Models
{
    public class UsuarioTests
    {
        [Fact]
        public void Constructor_ComParametrosValidos_DeveCriarUsuario()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act
            var usuario = new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal(1, usuario.Id);
            Assert.Equal("Sr.", usuario.Titulo);
            Assert.Equal("João", usuario.Nome);
            Assert.Equal("Silva", usuario.Sobrenome);
            Assert.Equal(dataNascimento, usuario.DataNascimento);
            Assert.Equal("joao@email.com", usuario.Email);
        }

        [Fact]
        public void Constructor_NomeVazio_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "", "Silva", dataNascimento, "joao@email.com"));
        }

        [Fact]
        public void Constructor_NomeNulo_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Usuario(1, "Sr.", null!, "Silva", dataNascimento, "joao@email.com"));
        }

        [Fact]
        public void Constructor_NomeMaiorQue15Caracteres_DeveLancarExcecao()
        {
            // Arrange
            var nomeLongo = new string('A', 16);
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", nomeLongo, "Silva", dataNascimento, "joao@email.com"));
            Assert.Contains("15 caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_NomeExatamente15Caracteres_DeveCriarUsuario()
        {
            // Arrange
            var nome = new string('A', 15);
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act
            var usuario = new Usuario(1, "Sr.", nome, "Silva", dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal(nome, usuario.Nome);
        }

        [Fact]
        public void Constructor_SobrenomeVazio_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", "", dataNascimento, "joao@email.com"));
        }

        [Fact]
        public void Constructor_SobrenomeNulo_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Usuario(1, "Sr.", "João", null!, dataNascimento, "joao@email.com"));
        }

        [Fact]
        public void Constructor_SobrenomeMaiorQue50Caracteres_DeveLancarExcecao()
        {
            // Arrange
            var sobrenomeLongo = new string('A', 51);
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", sobrenomeLongo, dataNascimento, "joao@email.com"));
            Assert.Contains("50 caracteres", ex.Message);
        }

        [Fact]
        public void Constructor_SobrenomeExatamente50Caracteres_DeveCriarUsuario()
        {
            // Arrange
            var sobrenome = new string('A', 50);
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act
            var usuario = new Usuario(1, "Sr.", "João", sobrenome, dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal(sobrenome, usuario.Sobrenome);
        }

        [Fact]
        public void Constructor_DataNascimentoMenorQue18Anos_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-17);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com"));
            Assert.Contains("18 anos", ex.Message);
        }

        [Fact]
        public void Constructor_DataNascimentoExatamente18Anos_DeveCriarUsuario()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-18);

            // Act
            var usuario = new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal(dataNascimento, usuario.DataNascimento);
        }

        [Fact]
        public void Constructor_DataNascimentoMaiorQue18Anos_DeveCriarUsuario()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act
            var usuario = new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal(dataNascimento, usuario.DataNascimento);
        }

        [Fact]
        public void Constructor_EmailVazio_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", "Silva", dataNascimento, ""));
        }

        [Fact]
        public void Constructor_EmailNulo_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Usuario(1, "Sr.", "João", "Silva", dataNascimento, null!));
        }

        [Fact]
        public void Constructor_EmailSemArroba_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joaoemail.com"));
            Assert.Contains("máscara de email válida", ex.Message);
        }

        [Fact]
        public void Constructor_EmailSemPonto_DeveLancarExcecao()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@emailcom"));
            Assert.Contains("máscara de email válida", ex.Message);
        }

        [Fact]
        public void Constructor_EmailComFormatoValido_DeveCriarUsuario()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);

            // Act
            var usuario = new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com");

            // Assert
            Assert.Equal("joao@email.com", usuario.Email);
        }

        [Fact]
        public void NomeCompleto_ComTitulo_DeveRetornarTituloNomeSobrenome()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);
            var usuario = new Usuario(1, "Sr.", "João", "Silva", dataNascimento, "joao@email.com");

            // Act
            var nomeCompleto = usuario.NomeCompleto;

            // Assert
            Assert.Equal("Sr. João Silva", nomeCompleto);
        }

        [Fact]
        public void NomeCompleto_SemTitulo_DeveRetornarNomeSobrenome()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);
            var usuario = new Usuario(1, null, "João", "Silva", dataNascimento, "joao@email.com");

            // Act
            var nomeCompleto = usuario.NomeCompleto;

            // Assert
            Assert.Equal("João Silva", nomeCompleto);
        }

        [Fact]
        public void NomeCompleto_TituloVazio_DeveRetornarNomeSobrenome()
        {
            // Arrange
            var dataNascimento = DateTime.Today.AddYears(-25);
            var usuario = new Usuario(1, "", "João", "Silva", dataNascimento, "joao@email.com");

            // Act
            var nomeCompleto = usuario.NomeCompleto;

            // Assert
            Assert.Equal("João Silva", nomeCompleto);
        }
    }
}

