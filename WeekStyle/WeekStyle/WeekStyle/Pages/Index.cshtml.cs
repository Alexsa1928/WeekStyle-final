using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Data;
using WeekStyle.Models;

namespace WeekStyle.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProdutoData _produtoData;

        public List<Produto> Produtos { get; set; } = new();

        // INJEÇÃO DE DEPENDÊNCIA
        public IndexModel(ProdutoData produtoData)
        {
            _produtoData = produtoData;
        }

        public void OnGet()
        {
            Produtos = _produtoData.Listar();
        }
    }
}
