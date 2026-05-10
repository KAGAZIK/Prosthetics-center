using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1;

public class CreatePatientModel : PageModel
{
    private readonly ЦентрПротезированияContext _context;

    public CreatePatientModel(ЦентрПротезированияContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Пациент NewPatient { get; set; } = default!;

    [BindProperty]
    public int SelectedProthesisId { get; set; }

    [BindProperty]
    public DateTime WarrantyDate { get; set; } = DateTime.Now.AddYears(1);

    public List<SelectListItem> ProthesisList { get; set; } = new();

    public async Task OnGetAsync()
    {

        ProthesisList = await _context.БионическийПротез
            .Select(p => new SelectListItem
            {
                Value = p.КодПротеза.ToString(),
                Text = $"{p.Модель} — {p.Стоимость:C}"
            }).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("NewPatient.КодПациента");

        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }


        var patientToSave = new Пациент
        {
            Фио = NewPatient.Фио,
            ДатаРождения = NewPatient.ДатаРождения,
            КонтактныеДанные = NewPatient.КонтактныеДанные,
            Адрес = NewPatient.Адрес,
            МедицинскийДиагноз = NewPatient.МедицинскийДиагноз,
            Статус = NewPatient.Статус
        };

        _context.Пациент.Add(patientToSave);
        await _context.SaveChangesAsync(); 


        var defaultDoctor = await _context.Сотрудникs.FirstOrDefaultAsync();
        string doctorName = defaultDoctor != null ? defaultDoctor.Фио : "Не назначен";

        var installation = new УстановкаПротеза
        {
            КодПациента = patientToSave.КодПациента,
            КодПротеза = SelectedProthesisId,
            ДатаУстановки = DateOnly.FromDateTime(DateTime.Now),
            ВрачОтветственный = doctorName,
            Статус = patientToSave.Статус
        };

        _context.УстановкаПротеза.Add(installation);
        await _context.SaveChangesAsync();

        var warranty = new ГарантийныйТалон
        {
            КодУстановки = installation.КодУстановки,
            КодПациента = patientToSave.КодПациента,
            КодПротеза = SelectedProthesisId,
            ДатаОкончанияГарантии = DateOnly.FromDateTime(WarrantyDate),
            УсловияГарантии = "Стандартная"
        };

        _context.ГарантийныйТалон.Add(warranty);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Patients");
    }
}
