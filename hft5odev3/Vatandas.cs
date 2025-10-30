using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class Vatandas
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Ad { get; set; } = default!;
        public string Adres { get; set; } = default!;
    }
}
