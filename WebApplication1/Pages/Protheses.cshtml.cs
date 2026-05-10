using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1;

public class ProthesesModel : PageModel
{
    private readonly ЦентрПротезированияContext _context;

    public ProthesesModel(ЦентрПротезированияContext context)
    {
        _context = context;
    }

    public IList<БионическийПротез> Protheses { get; set; } = default!;

    public async Task OnGetAsync()
    {
        // Загружаем список протезов. Проверь имя коллекции в Context.cs!
        Protheses = await _context.БионическийПротез.ToListAsync();
    }
}