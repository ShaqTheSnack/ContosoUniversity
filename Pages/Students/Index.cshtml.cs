using ContosoUniversity.Data;
using ContosoUniversity.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Pages.Students;

public class IndexModel(SchoolContext context) : PageModel
{
    private readonly SchoolContext _context = context;

    public IList<Student> Students { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Students = await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstMidName)
            .ToListAsync();
    }
}