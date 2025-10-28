using System.ComponentModel.DataAnnotations;

namespace MvcApp.Models
{
    public class ProdutoModel
    {
        public int Id { get; set; }

        [Display(Name = "Nome")]
        [Required(ErrorMessage = "O campo Nome é obrigatório.")]
        public string Nome { get; set; } = null!;

        [Display(Name = "Preço")]
        [Required(ErrorMessage = "O campo Preço é obrigatório.")]
        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Display(Name = "Descrição")]
        [Required(ErrorMessage = "O campo Descrição é obrigatório.")]
        public string Descricao { get; set; } = null!;

        // Nova propriedade para armazenar o nome do arquivo da imagem.
        // O `?` torna a propriedade opcional, pois a imagem não é obrigatória para o cadastro.
        public string? ImagemUrl { get; set; }
    }
}