using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class Talep
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Aciklama { get; set; } = default!;
        public string Adres { get; set; } = default!;
        public DateTime TalepZamani { get; init; } = DateTime.UtcNow;
        public bool Acil { get; set; } = false;
    }
}
