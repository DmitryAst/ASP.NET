using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromoCodeFactory.DataAccess.Data
{
    public class DbInitialiser
    {
        private readonly ApplicationDbContext _context;

        public DbInitialiser(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Run()
        {
            _context.Database.EnsureDeleted();
            _context.Database.EnsureCreated();
            // Здесь можно добавить заполнение базы тестовыми данными (seeding)
        }
    }
}
