using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Data;
using WeekStyle.Models;

namespace WeekStyle.Pages.administrador
{
    public class cadAdministradorModel : PageModel
    {
        public override void OnPageHandlerExecuting(
    Microsoft.AspNetCore.Mvc.Filters.PageHandlerExecutingContext context)
        {
            if (HttpContext.Session.GetString("admin") != "true")
            {
                context.Result = RedirectToPage("/login/login");
            }

            base.OnPageHandlerExecuting(context);
        }


        private readonly ProdutoData _produtoData;

        public cadAdministradorModel(ProdutoData produtoData)
        {
            _produtoData = produtoData;
        }

        public IActionResult OnPost(string Nome, decimal Preco)
        {
            Produto p = new Produto
            {
                Nome = Nome,
                Preco = Preco
            };

            _produtoData.Inserir(p);
            return RedirectToPage("/administrador/cadAdministrador");
        }
        public void OnGet()
        {
        }
    }
}
