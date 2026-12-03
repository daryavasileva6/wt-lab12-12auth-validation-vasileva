using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_vasileva.Data;
using wt_lab12_12auth_validation_vasileva.Models;

namespace wt_lab12_12auth_validation_vasileva.Pages.Students;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<Student> Students { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Students.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            // Ищем по полю FullName (ФИО)
            query = query.Where(p => p.FullName.Contains(Search));
        }

        Students = await query.ToListAsync();
    }
}