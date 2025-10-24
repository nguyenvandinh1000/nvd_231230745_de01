using Microsoft.EntityFrameworkCore;
using nvd_231230745_de01.Models;
using System;
namespace nvd_231230745_de01.Models
{

    public class NvdDbContact : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<NvdComputer> NvdComputer { get; set; }
    }
}
