using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace WeekStyle.Pages.Usuarios;

public class LoginModel : PageModel
{
    private readonly IConfiguration _config;

    public LoginModel(IConfiguration config)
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

        var sql = @"SELECT id FROM usuario
                    WHERE email = @Email AND senha = @Senha";

        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", Email);
        cmd.Parameters.AddWithValue("@Senha", Senha);

        var result = cmd.ExecuteScalar();

        if (result == null)
        {
            TempData["error"] = "Email ou senha inválidos.";
            return Page();
        }

        HttpContext.Session.SetString("Usuario", Email);
        return RedirectToPage("/Index");
    }
}
