using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1;

public class PatientsModel : PageModel
{
    private readonly ЦентрПротезированияContext _context;

    public PatientsModel(ЦентрПротезированияContext context)
    {
        _context = context;
    }

    public IList<Пациент> Patients { get; set; } = default!;

    public async Task OnGetAsync(string? searchString)
    {
        
        var query = _context.Пациент
            .Include(p => p.УстановкаПротезаs)
                .ThenInclude(u => u.КодПротезаNavigation) 
            .Include(p => p.ГарантийныйТалонs) 
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(s => s.Фио!.Contains(searchString));
        }

        Patients = await query.ToListAsync();
    }
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var patient = await _context.Пациент
            .Include(p => p.УстановкаПротезаs)
            .Include(p => p.ГарантийныйТалонs)  
            .FirstOrDefaultAsync(p => p.КодПациента == id);

        if (patient != null)
        {
     
            _context.ГарантийныйТалон.RemoveRange(patient.ГарантийныйТалонs);


            _context.УстановкаПротеза.RemoveRange(patient.УстановкаПротезаs);


            _context.Пациент.Remove(patient);

            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}