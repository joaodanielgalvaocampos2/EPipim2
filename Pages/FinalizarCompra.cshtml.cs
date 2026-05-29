using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System;

namespace feemdeus.Pages
{
    public class FinalizarCompraModel : PageModel
    {
        [BindProperty] public string Cep { get; set; } = string.Empty;
        [BindProperty] public string Rua { get; set; } = string.Empty;
        [BindProperty] public string Numero { get; set; } = string.Empty;
        [BindProperty] public string Bairro { get; set; } = string.Empty;
        [BindProperty] public string Cidade { get; set; } = string.Empty;
        [BindProperty] public string Estado { get; set; } = string.Empty;
        [BindProperty] public string FormaPagamento { get; set; } = string.Empty;

        public List<ItemCarrinho> ItensCarrinho { get; set; } = new List<ItemCarrinho>();
        public decimal TotalPedido { get; set; }

        public void OnGet()
        {
            CarregarDadosCarrinho();
        }

        public IActionResult OnPost()
        {
            var sessionData = HttpContext.Session.GetString("Carrinho");
            if (!string.IsNullOrEmpty(sessionData))
            {
                var itensComprados = JsonSerializer.Deserialize<List<ItemCarrinho>>(sessionData) ?? new List<ItemCarrinho>();

                string jsonPathProdutos = Path.Combine(Directory.GetCurrentDirectory(), "produtos.json");
                string jsonPathVendas = Path.Combine(Directory.GetCurrentDirectory(), "vendas.json");

                if (itensComprados.Any())
                {

                    if (System.IO.File.Exists(jsonPathProdutos))
                    {
                        string jsonString = System.IO.File.ReadAllText(jsonPathProdutos);
                        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var listaProdutos = JsonSerializer.Deserialize<List<epi.Pages.ProdutoAdmin>>(jsonString, jsonOptions) ?? new List<epi.Pages.ProdutoAdmin>();

                        foreach (var itemCarrinho in itensComprados)
                        {
                            var produtoNoEstoque = listaProdutos.FirstOrDefault(p => p.Id == itemCarrinho.Id);

                            if (produtoNoEstoque != null)
                            {
                                if (produtoNoEstoque.Estoque >= itemCarrinho.Quantidade)
                                {
                                    produtoNoEstoque.Estoque -= itemCarrinho.Quantidade;
                                }
                                else
                                {
                                    produtoNoEstoque.Estoque = 0;
                                }
                            }
                        }

                        var jsonOptionsWrite = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = null };
                        string jsonAtualizado = JsonSerializer.Serialize(listaProdutos, jsonOptionsWrite);
                        System.IO.File.WriteAllText(jsonPathProdutos, jsonAtualizado);
                    }

                    List<RegistroVenda> historicoVendas = new List<RegistroVenda>();


                    if (System.IO.File.Exists(jsonPathVendas))
                    {
                        string jsonVendasExistentes = System.IO.File.ReadAllText(jsonPathVendas);
                        var jsonOptionsVendas = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        historicoVendas = JsonSerializer.Deserialize<List<RegistroVenda>>(jsonVendasExistentes, jsonOptionsVendas) ?? new List<RegistroVenda>();
                    }

                    foreach (var item in itensComprados)
                    {
                        historicoVendas.Add(new RegistroVenda
                        {
                            DataVenda = DateTime.Now,
                            ProdutoId = item.Id,
                            NomeProduto = item.Nome ?? "Produto sem nome",
                            Quantidade = item.Quantidade,
                            ValorTotal = item.Preco * item.Quantidade
                        });
                    }
                    var jsonOptionsWriteVendas = new JsonSerializerOptions { WriteIndented = true };
                    string jsonVendasAtualizado = JsonSerializer.Serialize(historicoVendas, jsonOptionsWriteVendas);
                    System.IO.File.WriteAllText(jsonPathVendas, jsonVendasAtualizado);
                }
            }

            if (FormaPagamento == "Credito")
            {
                return RedirectToPage("/PagamentoCartao");
            }
            else
            {
                return RedirectToPage("/PagamentoPix");
            }
        }

        private void CarregarDadosCarrinho()
        {
            var sessionData = HttpContext.Session.GetString("Carrinho");
            if (!string.IsNullOrEmpty(sessionData))
            {
                ItensCarrinho = JsonSerializer.Deserialize<List<ItemCarrinho>>(sessionData) ?? new List<ItemCarrinho>();
                TotalPedido = ItensCarrinho.Sum(i => i.Preco * i.Quantidade);
            }
        }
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