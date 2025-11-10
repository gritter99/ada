using System.ComponentModel.DataAnnotations;

namespace ZebraBet.API.Models
{
    public class Estado
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome do estado é obrigatório.")]
        [MaxLength(20, ErrorMessage = "Nome do estado não pode ser maior que 20 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sigla do estado é obrigatória.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Sigla deve possuir exatamente DOIS caracteres.")]
        public string Sigla { get; set; } = string.Empty;

        public Estado() { }

        public Estado(int id, string nome, string sigla)
        {
            Id = id;
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
            Sigla = sigla ?? throw new ArgumentNullException(nameof(sigla));

            Validate();
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new ArgumentException("Nome do estado é obrigatório.", nameof(Nome));

            if (Nome.Length > 20)
                throw new ArgumentException("Nome do estado não pode ser maior que 20 caracteres.", nameof(Nome));

            if (string.IsNullOrWhiteSpace(Sigla))
                throw new ArgumentException("Sigla do estado é obrigatória.", nameof(Sigla));

            if (Sigla.Length != 2)
                throw new ArgumentException("Sigla deve possuir exatamente DOIS caracteres.", nameof(Sigla));
        }
    }
}

