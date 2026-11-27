using MovieShelfMini.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.Contracts
{
    public interface IDirectorService
    {
        Task<IEnumerable<Director>> GetAll();
        Task Create(string name);
    }
}
