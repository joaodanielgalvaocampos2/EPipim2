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
    public class RelatoriosModel : PageModel
    {
        public string DadosDiasJson { get; set; } = "[]";
        public string ValoresDiasJson { get; set; } = "[]";
        public string DadosMesesJson { get; set; } = "[]";
        public string ValoresMesesJson { get; set; } = "[]";
        public decimal FaturamentoTotal { get; set; }

        public IActionResult OnGet()
        {
            var emailLogado = HttpContext.Session.GetString("UsuarioEmail");
            if (string.IsNullOrEmpty(emailLogado) || emailLogado.ToLower() != "admin@ecommerce.com")
            {
                return RedirectToPage("/teladelogin");
            }

            string jsonPathVendas = Path.Combine(Directory.GetCurrentDirectory(), "vendas.json");
            List<RegistroVenda> listaVendas = new List<RegistroVenda>();

            if (System.IO.File.Exists(jsonPathVendas))
            {
                string jsonString = System.IO.File.ReadAllText(jsonPathVendas);
                var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                listaVendas = JsonSerializer.Deserialize<List<RegistroVenda>>(jsonString, jsonOptions) ?? new List<RegistroVenda>();
            }

            FaturamentoTotal = listaVendas.Sum(v => v.ValorTotal);

            var vendasDiarias = listaVendas
                .GroupBy(v => v.DataVenda.ToString("dd/MM"))
                .Select(g => new { Dia = g.Key, Total = g.Sum(v => v.ValorTotal) })
                .Take(7)
                .ToList();

            var vendasMensais = listaVendas
                .GroupBy(v => v.DataVenda.ToString("MM/yyyy"))
                .Select(g => new { Mes = g.Key, Total = g.Sum(v => v.ValorTotal) })
                .ToList();

            DadosDiasJson = JsonSerializer.Serialize(vendasDiarias.Select(v => v.Dia));
            ValoresDiasJson = JsonSerializer.Serialize(vendasDiarias.Select(v => v.Total));

            DadosMesesJson = JsonSerializer.Serialize(vendasMensais.Select(v => v.Mes));
            ValoresMesesJson = JsonSerializer.Serialize(vendasMensais.Select(v => v.Total));

            return Page();
        }
    }
}