using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuzikalenMagazinProekt.Data
{
    public class InstrumentType
    {
        public int Id { get; set; }
        public string NameType { get; set; }
        public ICollection<Instrument> Instruments { get; set; }

    }
}
