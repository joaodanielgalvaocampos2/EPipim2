using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace epi.Pages
{
    public class ConfirmacaoModel : PageModel
    {
        public void OnGet()
        {
             HttpContext.Session.Remove("Carrinho");
        }
      
    }
}
