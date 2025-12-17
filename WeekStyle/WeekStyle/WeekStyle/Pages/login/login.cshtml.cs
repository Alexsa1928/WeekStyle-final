using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WeekStyle.Pages.login
{
    public class loginModel : PageModel
    {
        public IActionResult OnPost(string usuario, string senha)
        {
            if (usuario == "admin" && senha == "123")
            {
                HttpContext.Session.SetString("admin", "true");
                HttpContext.Session.SetString("usuario", usuario); // ✅ agora salva
                return RedirectToPage("/administrador/vendas");
            }

            TempData["error"] = "Usuário ou senha inválidos";
            return Page();
        }
    }
}
