using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace WeekStyle.Pages.Usuarios;

public class CadastroModel : PageModel
{
    private readonly IConfiguration _config;

    public CadastroModel(IConfiguration config)
    {
        _config = config;
    }

    [BindProperty] public string Email { get; set; } = "";
    [BindProperty] public string Senha { get; set; } = "";

    public IActionResult OnPost()
    {
        var connStr = _config.GetConnectionString("WeekStyleConnection");

        using var conn = new SqlConnection(connStr);
        conn.Open();

        var sql = @"INSERT INTO usuario (email, senha)
                    VALUES (@Email, @Senha)";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", Email);
        cmd.Parameters.AddWithValue("@Senha", Senha);

        cmd.ExecuteNonQuery();

        TempData["msg"] = "Conta criada com sucesso!";
        return RedirectToPage("/Usuarios/Login");
    }
}
