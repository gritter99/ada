using System.ComponentModel.DataAnnotations;

namespace ZebraBet.API.Models
{
    public class Equipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome da equipe é obrigatório.")]
        [MinLength(3, ErrorMessage = "Nome da equipe deve possuir no mínimo 3 caracteres.")]
        [MaxLength(20, ErrorMessage = "Nome da equipe deve possuir no máximo 20 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sigla do estado é obrigatória.")]
        public string SiglaEstado { get; set; } = string.Empty;

        public Equipe() { }

        public Equipe(int id, string nome, string siglaEstado)
        {
            Id = id;
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
            SiglaEstado = siglaEstado ?? throw new ArgumentNullException(nameof(siglaEstado));

            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("Nome da equipe é obrigatório.", nameof(Nome));

            if (Nome.Length < 3)
                throw new ArgumentException("Nome da equipe deve possuir no mínimo 3 caracteres.", nameof(Nome));

            if (Nome.Length > 20)
                throw new ArgumentException("Nome da equipe deve possuir no máximo 20 caracteres.", nameof(Nome));

            if (string.IsNullOrWhiteSpace(SiglaEstado))
                throw new ArgumentException("Sigla do estado é obrigatória.", nameof(SiglaEstado));
        }
    }
}

