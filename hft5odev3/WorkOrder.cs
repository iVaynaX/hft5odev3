using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class WorkOrder
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Talep Talep { get; init; }
        public Usta AtananUsta { get; set; } = default!;
        public decimal Fiyat { get; set; }
        public Route Rota { get; set; } = new Route();  
        
         public WorkOrder(Talep talep)
        {
            Talep = talep ?? throw new ArgumentNullException(nameof(talep));
        }
    }
}
