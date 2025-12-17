using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using WeekStyle.Models;

namespace WeekStyle.Pages.Checkout;

public class IndexModel : PageModel
{
    [BindProperty] public string Nome { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Endereco { get; set; }
    [BindProperty] public string Cidade { get; set; }
    [BindProperty] public string Pagamento { get; set; }

    public List<CarrinhoItem> Itens { get; set; } = new();
    public decimal Total { get; set; }

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("Usuario") == null)
            return RedirectToPage("/Usuarios/Login");

        CarregarCarrinho();
        return Page();
    }

    public IActionResult OnPost()
    {
        CarregarCarrinho();

        if (!Itens.Any())
        {
            TempData["error"] = "Carrinho vazio.";
            return RedirectToPage("/Carrinho/Index");
        }

        // 🔥 AQUI depois você liga no BANCO
        // SalvarVenda(Itens, Total);

        // Limpar carrinho
        HttpContext.Session.Remove("Carrinho");

        TempData["msg"] = "Compra realizada com sucesso!";
        return RedirectToPage("/Index");
    }

    void CarregarCarrinho()
    {
        var json = HttpContext.Session.GetString("Carrinho");
        Itens = json == null
            ? new List<CarrinhoItem>()
            : JsonSerializer.Deserialize<List<CarrinhoItem>>(json);

        Total = Itens.Sum(i => i.Preco * i.Quantidade);
    }
}
