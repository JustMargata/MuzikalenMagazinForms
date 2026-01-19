using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuzikalenMagazinProekt.Data
{
    public class MusicStoreDbContext : DbContext
    {
        public MusicStoreDbContext() : base("MusicStoreDbContext")
        {
        }

        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<InstrumentType> InstrumentTypes { get; set; }
        public DbSet<Users> Users { get; set; }
        
    }
}
