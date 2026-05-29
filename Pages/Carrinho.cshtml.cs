using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace feemdeus.Pages
{
    public class CarrinhoModel : PageModel
    {
        public List<ItemCarrinho> Itens { get; set; } = new List<ItemCarrinho>();
        public decimal Subtotal => Itens.Sum(i => i.Preco * i.Quantidade);
        public decimal Total => Subtotal;


        public void OnGet()
        {
            Itens = ObterCarrinhoDaSessao();
        }
        public IActionResult OnGetAtualizarQuantidade(int id, int quantidade)
        {
            var carrinho = ObterCarrinhoDaSessao();
            var item = carrinho.FirstOrDefault(i => i.Id == id);

            if (item != null && quantidade > 0)
            {
                item.Quantidade = quantidade;
                SalvarCarrinhoNaSessao(carrinho);
            }
            return RedirectToPage();
        }

        // 3. Método para remover item
        public IActionResult OnPostRemover(int id)
        {
            var carrinho = ObterCarrinhoDaSessao();
            carrinho.RemoveAll(x => x.Id == id);
            SalvarCarrinhoNaSessao(carrinho);

            return RedirectToPage();
        }

        private List<ItemCarrinho> ObterCarrinhoDaSessao()
        {
            var sessionData = HttpContext.Session.GetString("Carrinho");
            if (string.IsNullOrEmpty(sessionData))
            {
                return new List<ItemCarrinho>();
            }
            return JsonSerializer.Deserialize<List<ItemCarrinho>>(sessionData);
        }

        private void SalvarCarrinhoNaSessao(List<ItemCarrinho> carrinho)
        {
            var data = JsonSerializer.Serialize(carrinho);
            HttpContext.Session.SetString("Carrinho", data);
        }
    }

    public class ItemCarrinho
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Categoria { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string ImagemUrl { get; set; }
    }
}