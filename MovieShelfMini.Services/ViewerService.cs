using MovieShelfMini.Data.Entities;
using MovieShelfMini.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace MovieShelfMini.Services
{
    public class ViewerService:IViewerService
    {
        private readonly MovieDbContext _context;

        public ViewerService(MovieDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Viewer>> GetAll()
        {
            return await _context.Viewers
                .Include(v => v.Rentals)
                .ToListAsync();
        }

        public async Task Create(string fullName)
        {
            var viewer = new Viewer
            {
                ViewerId = Guid.NewGuid(),
                FullName = fullName
            };

            await _context.Viewers.AddAsync(viewer);
            await _context.SaveChangesAsync();
        }
    }
}
