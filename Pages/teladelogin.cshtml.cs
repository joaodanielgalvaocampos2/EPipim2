using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace feemdeus.Pages
{
    public class TeladeLoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Senha { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnGetLogout()
        {
            // Limpa as duas chaves para garantir um logout limpo
            HttpContext.Session.Remove("UsuarioLogado");
            HttpContext.Session.Remove("UsuarioEmail");
            return RedirectToPage("/Index");
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Senha))
            {
                // Padronizando o registro da sessão
                HttpContext.Session.SetString("UsuarioLogado", Email);
                HttpContext.Session.SetString("UsuarioEmail", Email);

                // 🔒 SEPARAÇÃO DE FLUXO:
                // Se o e-mail digitado for o do administrador, redireciona direto para o painel
                if (Email.ToLower() == "admin@ecommerce.com")
                {
                    return RedirectToPage("/Admin");
                }

                // Se for um usuário comum, vai para a vitrine
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(string.Empty, "Credenciais inválidas.");
            return Page();
        }
    }
}