using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Data;

namespace WeekStyle.Pages.administrador
{
    public class excluirModel : PageModel
    {
        private readonly CompraData _compra;

        public excluirModel(CompraData compra)
        {
            _compra = compra;
        }

        // Usar POST para exclusão
        public IActionResult OnPost(int id)
        {
            try
            {
                _compra.Excluir(id);
                TempData["msg"] = "Venda excluída com sucesso.";
            }
            catch (Exception ex)
            {
                // opcional: logar ex.Message
                TempData["error"] = "Erro ao excluir: " + ex.Message;
            }

            return RedirectToPage("vendas");
        }
    }
}
