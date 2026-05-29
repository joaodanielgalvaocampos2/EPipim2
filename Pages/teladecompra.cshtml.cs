using feemdeus.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace epi.Pages
{
    public class TeladecompraModel : PageModel
    {
        [BindProperty]
        public ProdutoAdmin Produto { get; set; }

        private List<ProdutoAdmin> CarregarProdutosDoJson()
        {
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "produtos.json");

            if (!System.IO.File.Exists(jsonPath))
            {
                return new List<ProdutoAdmin>();
            }

            try
            {
                string jsonString = System.IO.File.ReadAllText(jsonPath);
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<ProdutoAdmin>>(jsonString, jsonOptions) ?? new List<ProdutoAdmin>();
            }
            catch
            {
                return new List<ProdutoAdmin>();
            }
        }

        private void SalvarProdutosNoJson(List<ProdutoAdmin> produtos)
        {
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "produtos.json");
            var jsonOptionsWrite = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = null };
            string jsonString = JsonSerializer.Serialize(produtos, jsonOptionsWrite);
            System.IO.File.WriteAllText(jsonPath, jsonString);
        }

        public IActionResult OnGet(int id)
        {
            Produto = CarregarProdutosDoJson().FirstOrDefault(p => p.Id == id);

            if (Produto == null)
            {
                return RedirectToPage("/Index");
            }
            return Page();
        }

        public IActionResult OnPost(int id, int quantidade)
        {
            int qtdComprada = quantidade > 0 ? quantidade : 1;
            var listaProdutos = CarregarProdutosDoJson();
            var produtoData = listaProdutos.FirstOrDefault(p => p.Id == id);

            if (produtoData == null)
            {
                return RedirectToPage("/Index");
            }

            // 1. ATUALIZA O ESTOQUE
            if (produtoData.Estoque >= qtdComprada)
            {
                produtoData.Estoque -= qtdComprada;
            }
            else
            {
                produtoData.Estoque = 0;
            }
            SalvarProdutosNoJson(listaProdutos);

            // 2. REGISTRA A VENDA PARA O GRÁFICO
            string jsonPathVendas = Path.Combine(Directory.GetCurrentDirectory(), "vendas.json");
            List<RegistroVenda> historicoVendas = new List<RegistroVenda>();

            if (System.IO.File.Exists(jsonPathVendas))
            {
                string jsonVendasExistentes = System.IO.File.ReadAllText(jsonPathVendas);
                var jsonOptionsVendas = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                historicoVendas = JsonSerializer.Deserialize<List<RegistroVenda>>(jsonVendasExistentes, jsonOptionsVendas) ?? new List<RegistroVenda>();
            }

            historicoVendas.Add(new RegistroVenda
            {
                DataVenda = DateTime.Now,
                ProdutoId = produtoData.Id,
                NomeProduto = produtoData.Nome ?? "Produto",
                Quantidade = qtdComprada,
                ValorTotal = produtoData.Preco * qtdComprada
            });

            System.IO.File.WriteAllText(jsonPathVendas, JsonSerializer.Serialize(historicoVendas, new JsonSerializerOptions { WriteIndented = true }));

            // 3. ADICIONA NA SESSÃO DO CARRINHO
            var carrinhoJson = HttpContext.Session.GetString("Carrinho");
            List<ItemCarrinho> listaCarrinho = string.IsNullOrEmpty(carrinhoJson)
                ? new List<ItemCarrinho>()
                : JsonSerializer.Deserialize<List<ItemCarrinho>>(carrinhoJson);

            var existente = listaCarrinho.FirstOrDefault(i => i.Id == id);
            if (existente != null)
            {
                existente.Quantidade += qtdComprada;
            }
            else
            {
                listaCarrinho.Add(new ItemCarrinho
                {
                    Id = produtoData.Id,
                    Nome = produtoData.Nome,
                    Preco = produtoData.Preco,
                    ImagemUrl = produtoData.ImagemUrl,
                    Quantidade = qtdComprada
                });
            }

            HttpContext.Session.SetString("Carrinho", JsonSerializer.Serialize(listaCarrinho));

            return RedirectToPage("/Carrinho");
        }
    }
}