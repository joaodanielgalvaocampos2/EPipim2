using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System;

namespace epi.Pages
{
    public class AdminModel : PageModel
    {
        private readonly string _jsonPath;

        [BindProperty]
        public ProdutoAdmin NovoProduto { get; set; } = new ProdutoAdmin();

        public List<ProdutoAdmin> ListaProdutos { get; set; } = new List<ProdutoAdmin>();

        public AdminModel(IWebHostEnvironment webHostEnvironment)
        {
            _jsonPath = Path.Combine(webHostEnvironment.ContentRootPath, "produtos.json");
        }

        public IActionResult OnGet()
        {
            var emailLogado = HttpContext.Session.GetString("UsuarioEmail");
            if (string.IsNullOrEmpty(emailLogado) || emailLogado.ToLower() != "admin@ecommerce.com")
            {
                return RedirectToPage("/teladelogin");
            }

            ListaProdutos = CarregarProdutos();
            return Page();
        }

        public IActionResult OnPost()
        {
            ListaProdutos = CarregarProdutos();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            int novoId = 1;
            if (ListaProdutos.Any())
            {
                novoId = ListaProdutos.Max(p => p.Id) + 1;
            }

            NovoProduto.Id = novoId;

            // Define valores padrão para descrição e código caso venham vazios do formulário antigo
            if (string.IsNullOrEmpty(NovoProduto.Descricao)) NovoProduto.Descricao = "Sem descrição.";
            if (string.IsNullOrEmpty(NovoProduto.Codigo)) NovoProduto.Codigo = "p" + novoId;

            ListaProdutos.Add(NovoProduto);
            SalvarProdutos(ListaProdutos);

            return RedirectToPage("/Admin");
        }

        public IActionResult OnPostExcluir(int id)
        {
            var produtos = CarregarProdutos();
            var produtoParaRemover = produtos.FirstOrDefault(p => p.Id == id);

            if (produtoParaRemover != null)
            {
                produtos.Remove(produtoParaRemover);
                SalvarProdutos(produtos);
            }

            return RedirectToPage("/Admin");
        }

        private List<ProdutoAdmin> CarregarProdutos()
        {
            if (!System.IO.File.Exists(_jsonPath))
            {
                return new List<ProdutoAdmin>();
            }

            try
            {
                string jsonString = System.IO.File.ReadAllText(_jsonPath);
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<ProdutoAdmin>>(jsonString, jsonOptions) ?? new List<ProdutoAdmin>();
            }
            catch
            {
                return new List<ProdutoAdmin>();
            }
        }

        private void SalvarProdutos(List<ProdutoAdmin> produtos)
        {
            var jsonOptionsWrite = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = null };
            string jsonString = JsonSerializer.Serialize(produtos, jsonOptionsWrite);
            System.IO.File.WriteAllText(_jsonPath, jsonString);
        }
    }

    public class ProdutoAdmin
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int Estoque { get; set; }

        // 🎯 PROPRIEDADES ADICIONADAS PARA ACABAR COM O ERRO CS1061:
        public string Descricao { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
    }
}