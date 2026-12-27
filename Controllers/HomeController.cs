using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using KingEstoque.Models;

namespace KingEstoque.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult ComingSoon(string? id)
    {
        var section = id?.ToLowerInvariant() switch
        {
            "produtos" => "Produtos",
            "clientes" => "Clientes",
            "estoque" => "Estoque",
            "vendas" => "Vendas",
            "relatorios" => "Relatórios",
            _ => null
        };

        if (section is null)
        {
            return NotFound();
        }

        ViewData["Title"] = section;
        ViewData["ActiveSection"] = section;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
