using MovieShelfMini.Data.Entities;
using MovieShelfMini.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using MovieShelfMini.Services.DTOs.Viewers;

namespace MovieShelfMini.Services
{
    public class ViewerService:IViewerService
    {
        private readonly MovieDbContext _context;

        public ViewerService(MovieDbContext context)
        {
            _context = context;
        }

        public  Task<List<ViewersIndexDto>> GetAll()
        {
            return _context.Viewers
                .OrderBy(v => v.FullName)
                .Select(v => new ViewersIndexDto
                {
                    ViewerId = v.ViewerId,
                    FullName = v.FullName,
                    RentalsCount = v.Rentals.Count
                })
                .ToListAsync();
        }

        public async Task Create(ViewersCreateDto dto)
        {
            var viewer = new Viewer
            {
                ViewerId = Guid.NewGuid(),
                FullName = dto.FullName
            };

            await _context.Viewers.AddAsync(viewer);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ViewerExists(string fullName)
        {
            return await _context.Viewers.AnyAsync(v => v.FullName == fullName);
        }
    }
}
