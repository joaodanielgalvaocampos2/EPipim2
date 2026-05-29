using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace feemdeus.Pages
{
    public class TeladeCadastroModel : PageModel
    {
        [BindProperty] public string Nome { get; set; }
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string Senha { get; set; }
        [BindProperty] public string ConfirmarSenha { get; set; }
        [BindProperty] public string Cpf { get; set; }
        [BindProperty] public string Telefone { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Validação simples: senhas devem coincidir
            if (Senha != ConfirmarSenha)
            {
                ModelState.AddModelError(string.Empty, "As senhas não conferem.");
                return Page();
            }

            // Validação básica: campos obrigatórios
            if (string.IsNullOrEmpty(Nome) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Senha))
            {
                ModelState.AddModelError(string.Empty, "Preencha todos os campos obrigatórios.");
                return Page();
            }

            // Aqui você faria a lógica de salvar no banco de dados
            // Exemplo simples: redireciona para a tela de login
            return RedirectToPage("/TeladeLogin");
        }
    }
}
