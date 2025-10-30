using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class InMemoryUstaRepository : IUstaRepository
    {
        private readonly List<Usta> _list = new()
    {
        new Usta { Ad = "Ali", Uzmanlik = "Tesisat", Puan = 4.5, MevcutIsSayisi = 1 },
        new Usta { Ad = "Ayşe", Uzmanlik = "Elektrik", Puan = 4.9, MevcutIsSayisi = 0 }
    };

        public IEnumerable<Usta> GetAll() => _list;
        public void Update(Usta usta)
        {
            // in-memory olduğu için zaten referans güncellenir; gerçek repos update gerekir
        }
    }

}
