using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Data;
using System.Linq;

namespace WeekStyle.Pages.administrador
{
    public class vendasModel : PageModel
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


        private readonly CompraData _compraData;

        public List<(int id, string produto, decimal preco)> Vendas { get; set; } = new();
        public decimal Total { get; set; }

        public vendasModel(CompraData compraData)
        {
            _compraData = compraData;
        }

        public void OnGet()
        {
            Vendas = _compraData.Listar();
            Total = Vendas.Sum(v => v.Item3);   // ✅ CORRETO
        }

        public IActionResult OnPostExcluir(int id)
        {
            _compraData.Excluir(id);
            return RedirectToPage();
        }
    }
}
