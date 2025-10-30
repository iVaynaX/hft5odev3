using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class Usta
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Ad { get; set; } = default!;
        public string Uzmanlik { get; set; } = default!;
        public double Puan { get; set; } = 0;
        public int MevcutIsSayisi { get; set; } = 0; // yük dengeleme için
    }
}
