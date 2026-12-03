using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_vasileva.Data;
using wt_lab12_12auth_validation_vasileva.Models;

namespace wt_lab12_12auth_validation_vasileva.Pages.Students;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public Student Student { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();

        var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
        
        if (student == null) return NotFound();
        else Student = student;

        return Page();
    }
}