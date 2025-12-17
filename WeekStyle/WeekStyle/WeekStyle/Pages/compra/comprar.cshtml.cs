using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Data;
using WeekStyle.Models;

namespace WeekStyle.Pages.compra
{
    public class comprarModel : PageModel
    {
        private readonly ProdutoData _produtoData;
        private readonly CompraData _compraData;

        public Produto Produto { get; set; }   // ✅ AGORA EXISTE

        public comprarModel(ProdutoData produtoData, CompraData compraData)
        {
            _produtoData = produtoData;
            _compraData = compraData;
        }

        public void OnGet(int id)
        {
            Produto = _produtoData.Listar().FirstOrDefault(p => p.Id == id);
        }

        public IActionResult OnPost(int id)
        {
            TempData["msg"] = "COMPRA EXECUTADA - Produto ID = " + id;
            _compraData.Inserir(id);
            return RedirectToPage("/Index");
        }

    }
}
