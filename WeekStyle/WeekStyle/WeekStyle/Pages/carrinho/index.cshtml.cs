using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeekStyle.Models;
using System.Text.Json;

namespace WeekStyle.Pages.Carrinho;

public class IndexModel : PageModel
{
    public List<CarrinhoItem> Itens { get; set; } = new();
    public decimal Total => Itens.Sum(i => i.Preco * i.Quantidade);

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("Usuario") == null)
            return RedirectToPage("/Usuarios/Login");

        CarregarCarrinho();
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        var carrinho = ObterCarrinho();

        var item = carrinho.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            carrinho.Add(new CarrinhoItem
            {
                Id = id,
                Nome = "Produto " + id,
                Preco = 99.90m,
                Quantidade = 1
            });
        }
        else
        {
            item.Quantidade++;
        }

        SalvarCarrinho(carrinho);
        return RedirectToPage();
    }

    void CarregarCarrinho()
    {
        Itens = ObterCarrinho();
    }

    List<CarrinhoItem> ObterCarrinho()
    {
        var json = HttpContext.Session.GetString("Carrinho");
        return json == null
            ? new List<CarrinhoItem>()
            : JsonSerializer.Deserialize<List<CarrinhoItem>>(json);
    }

    void SalvarCarrinho(List<CarrinhoItem> carrinho)
    {
        HttpContext.Session.SetString("Carrinho",
            JsonSerializer.Serialize(carrinho));
    }
}
