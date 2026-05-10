using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1;

public class StaffModel : PageModel
{
    private readonly ЦентрПротезированияContext _context;

    public StaffModel(ЦентрПротезированияContext context)
    {
        _context = context;
    }

    public IList<Сотрудник> Staff { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Staff = await _context.Сотрудникs.ToListAsync();
    }
}