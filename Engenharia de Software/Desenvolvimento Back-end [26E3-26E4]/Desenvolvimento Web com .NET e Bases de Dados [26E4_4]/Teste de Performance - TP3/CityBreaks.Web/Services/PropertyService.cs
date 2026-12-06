using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly CityBreaksContext _context;

        public PropertyService(CityBreaksContext context)
        {
            _context = context;
        }

        public async Task DeleteAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);

            if (property == null)
            {
                return;
            }

            // Exclusão lógica: apenas preenche DeletedAt.
            property.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
        public async Task<List<Property>> GetFilteredAsync(
            decimal? minPrice,
            decimal? maxPrice,
            string? cityName,
            string? propertyName)
        {
            IQueryable<Property> query = _context.Properties
                .Include(p => p.City)
                .Where(p => p.DeletedAt == null);
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PricePerNight >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PricePerNight <= maxPrice.Value);
            }
            if (!string.IsNullOrWhiteSpace(cityName))
            {
                var city = cityName.Trim();
                query = query.Where(p =>
                    EF.Functions.Collate(p.City.Name, "NOCASE") == city);
            }
            if (!string.IsNullOrWhiteSpace(propertyName))
            {
                var pattern = $"%{propertyName.Trim()}%";
                query = query.Where(p => EF.Functions.Like(p.Name, pattern));
            }
            return await query
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
