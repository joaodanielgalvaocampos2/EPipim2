using System;

namespace epi.Pages
{
    public class ItemCarrinho
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;
        public int Quantidade { get; set; }
    }

    public class RegistroVenda
    {
        public DateTime DataVenda { get; set; }
        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal ValorTotal { get; set; }
    }
}