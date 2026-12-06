using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CityBreaks.Web.Pages
{
    public class EditPropertyModel : PageModel
    {
        private readonly CityBreaksContext _context;
        public EditPropertyModel(CityBreaksContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Property Property { get; set; } = null!;
        public async Task<IActionResult> OnGet(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null)
            {
                return NotFound();

            }
            Property = property;
            return Page();
        }
        public async Task<IActionResult> OnPost(int id)
        {
            var propertyToUpdate = await _context.Properties.FindAsync(id);
            if (propertyToUpdate == null)
            {
                return NotFound();
            }
            if (await TryUpdateModelAsync<Property>(
                propertyToUpdate,
                nameof(Property),
                p => p.Name,
                p => p.PricePerNight))
            {
                await _context.SaveChangesAsync();
                return RedirectToPage("/Index");
            }
            return Page();
        }
    }
}