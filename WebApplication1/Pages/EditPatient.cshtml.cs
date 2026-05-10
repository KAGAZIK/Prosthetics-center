using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1; 
public class EditPatientModel : PageModel
{
    private readonly ЦентрПротезированияContext _context;

    public EditPatientModel(ЦентрПротезированияContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Пациент Patient { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        Patient = await _context.Пациент.FirstOrDefaultAsync(m => m.КодПациента == id);

        if (Patient == null)
        {
            return NotFound();
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }


        _context.Attach(Patient).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Пациент.Any(e => e.КодПациента == Patient.КодПациента))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Patients");
    }
}