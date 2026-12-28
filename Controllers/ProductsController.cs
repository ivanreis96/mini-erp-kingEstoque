using KingEstoque.Data;
using KingEstoque.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KingEstoque.Controllers;

public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .Where(product => product.IsActive)
            .OrderBy(product => product.Name)
            .AsNoTracking()
            .ToListAsync();

        ViewData["Title"] = "Produtos";
        ViewData["ActiveSection"] = "Produtos";
        return View(products);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (product is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Detalhes do produto";
        ViewData["ActiveSection"] = "Produtos";
        return View(product);
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Novo produto";
        ViewData["ActiveSection"] = "Produtos";
        return View(new Product { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Novo produto";
            ViewData["ActiveSection"] = "Produtos";
            return View(product);
        }

        _context.Add(product);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Produto cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id.Value);
        if (product is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Editar produto";
        ViewData["ActiveSection"] = "Produtos";
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Editar produto";
            ViewData["ActiveSection"] = "Produtos";
            return View(product);
        }

        _context.Update(product);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Produto atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (product is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Excluir produto";
        ViewData["ActiveSection"] = "Produtos";
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Produto \"{product.Name}\" excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
