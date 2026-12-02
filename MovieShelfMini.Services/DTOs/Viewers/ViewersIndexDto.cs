using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieShelfMini.Services.DTOs.Viewers
{
    public class ViewersIndexDto
    {
        public Guid ViewerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int RentalsCount { get; set; }
    }
}
