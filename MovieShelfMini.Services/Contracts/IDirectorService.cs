using MovieShelfMini.Data.Entities;
using MovieShelfMini.Services.DTOs.Directors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.Contracts
{
    public interface IDirectorService
    {
        Task<List<DirectorsIndexDto>> GetAll();
        Task Create(DirectorsCreateDto dto);

        Task<bool> DirectorExists(string name);
    }
}
