using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1; 
namespace WebApplication1.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ЦентрПротезированияContext _context;

        public IndexModel(ЦентрПротезированияContext context)
        {
            _context = context;
        }

        public int TotalPatients { get; set; }
        public int InWorkCount { get; set; }
        public int ExpiringWarrantyCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<УстановкаПротеза> RecentInstallations { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Считаем общую статистику
            TotalPatients = await _context.Пациент.CountAsync();

           
            InWorkCount = await _context.Пациент
                .CountAsync(p => p.Статус.ToLower().Contains("разработк"));

            var today = DateOnly.FromDateTime(DateTime.Now);
            ExpiringWarrantyCount = await _context.ГарантийныйТалон
                .CountAsync(g => g.ДатаОкончанияГарантии < today);

          
            TotalRevenue = await _context.УстановкаПротеза
                .Include(u => u.КодПротезаNavigation)
                .Where(u => u.Статус.Contains("Выполн") || u.Статус.Contains("Готов"))
                .SumAsync(u => u.КодПротезаNavigation.Стоимость ?? 0);

            RecentInstallations = await _context.УстановкаПротеза
                .Include(u => u.КодПациентаNavigation)
                .Include(u => u.КодПротезаNavigation)
                .OrderByDescending(u => u.ДатаУстановки)
                .Take(5)
                .ToListAsync();
        }
    }
}