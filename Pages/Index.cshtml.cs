using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Text.Json;
using System.IO;

namespace epi.Pages
{
    public class IndexModel : PageModel
    {
        private readonly string _jsonPath;

        public List<ProdutoVitrine> Produtos { get; set; } = new List<ProdutoVitrine>();
        public List<string> ListaCategorias { get; set; } = new List<string>();
        public string CategoriaSelecionada { get; set; } = "Todos";
        public string EmailLogado { get; set; } = string.Empty;

        public IndexModel(IWebHostEnvironment webHostEnvironment)
        {
            _jsonPath = Path.Combine(webHostEnvironment.ContentRootPath, "produtos.json");
        }

        public void OnGet(string categoria, string q)
        {
            EmailLogado = HttpContext.Session.GetString("UsuarioEmail") ?? string.Empty;
            CategoriaSelecionada = categoria ?? "Todos";

            var todosProdutos = CarregarProdutosDoJson();

            // Gera a lista de categorias única automaticamente
            ListaCategorias = todosProdutos.Select(p => p.Categoria)
                                           .Distinct()
                                           .OrderBy(c => c)
                                           .ToList();

            var query = todosProdutos.AsEnumerable();

            if (!string.IsNullOrEmpty(categoria) && categoria != "Todos")
            {
                query = query.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(q))
            {
                string termo = q.Trim();
                query = query.Where(p =>
                    p.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    p.Categoria.Contains(termo, StringComparison.OrdinalIgnoreCase)
                );
            }

            Produtos = query.ToList();
        }

        private List<ProdutoVitrine> CarregarProdutosDoJson()
        {
            if (System.IO.File.Exists(_jsonPath))
            {
                try
                {
                    string jsonString = System.IO.File.ReadAllText(_jsonPath);
                    var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<List<ProdutoVitrine>>(jsonString, jsonOptions) ?? new List<ProdutoVitrine>();
                }
                catch { return new List<ProdutoVitrine>(); }
            }
            return new List<ProdutoVitrine>();
        }
    }

    public class ProdutoVitrine
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string ImagemUrl { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
    }
}