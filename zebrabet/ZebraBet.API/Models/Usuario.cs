using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ZebraBet.API.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string? Titulo { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(15, ErrorMessage = "Nome não pode ultrapassar 15 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sobrenome é obrigatório.")]
        [MaxLength(50, ErrorMessage = "Sobrenome não pode ultrapassar 50 caracteres.")]
        public string Sobrenome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Data de nascimento é obrigatória.")]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "E-mail é obrigatório.")]
        public string Email { get; set; } = string.Empty;

        public string NomeCompleto
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Titulo))
                {
                    return $"{Titulo} {Nome} {Sobrenome}".Trim();
                }
                return $"{Nome} {Sobrenome}".Trim();
            }
        }

        public Usuario() { }

        public Usuario(int id, string? titulo, string nome, string sobrenome, DateTime dataNascimento, string email)
        {
            Id = id;
            Titulo = titulo;
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
            Sobrenome = sobrenome ?? throw new ArgumentNullException(nameof(sobrenome));
            DataNascimento = dataNascimento;
            Email = email ?? throw new ArgumentNullException(nameof(email));

            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("Nome é obrigatório.", nameof(Nome));

            if (Nome.Length > 15)
                throw new ArgumentException("Nome não pode ultrapassar 15 caracteres.", nameof(Nome));

            if (string.IsNullOrWhiteSpace(Sobrenome))
                throw new ArgumentException("Sobrenome é obrigatório.", nameof(Sobrenome));

            if (Sobrenome.Length > 50)
                throw new ArgumentException("Sobrenome não pode ultrapassar 50 caracteres.", nameof(Sobrenome));

            // Validar idade mínima de 18 anos (considerando apenas data, não horas)
            var hoje = DateOnly.FromDateTime(DateTime.Today);
            var nascimento = DateOnly.FromDateTime(DataNascimento);
            var idade = hoje.Year - nascimento.Year;

            if (nascimento > hoje.AddYears(-idade))
                idade--;

            if (idade < 18)
                throw new ArgumentException("Data de nascimento não pode ser menor que 18 anos da data atual.", nameof(DataNascimento));

            if (string.IsNullOrWhiteSpace(Email))
                throw new ArgumentException("E-mail é obrigatório.", nameof(Email));

            // Validar formato de email conforme especificação:
            // Iniciar com um ou mais caracteres (diferente de @)
            // Ter uma @ (arroba)
            // Ter um ou mais caracteres (diferentes de ponto)
            // Ter um ponto
            // Ter um ou mais caracteres
            var emailPattern = @"^[^@]+@[^.]+\..+$";
            if (!Regex.IsMatch(Email, emailPattern))
                throw new ArgumentException("E-mail deve respeitar uma máscara de email válida.", nameof(Email));
        }
    }
}

