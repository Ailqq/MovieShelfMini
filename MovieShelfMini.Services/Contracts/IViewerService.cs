using MovieShelfMini.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieShelfMini.Services.DTOs.Viewers;

namespace MovieShelfMini.Services.Contracts
{
    public interface IViewerService
    {
        Task<List<ViewersIndexDto>> GetAll();
        Task Create(ViewersCreateDto dto);
        Task<bool> ViewerExists(string fullName);
    }
}
