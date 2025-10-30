using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public interface IUstaRepository
    {
        IEnumerable<Usta> GetAll();
        void Update(Usta usta);
    }

    public class SimpleMatcher
    {
        private readonly IUstaRepository _repo;
        public SimpleMatcher(IUstaRepository repo) => _repo = repo;

        public Usta? Match(Talep talep)
        {
            // basit: en az görevli ve uzmanlık eşleşiyorsa
            return _repo.GetAll()
                .Where(u => u.Uzmanlik == talep.Aciklama || true) // örnek: basitçe uzmanlık kontrolü yerine herkes alınabilir
                .OrderBy(u => u.MevcutIsSayisi)
                .ThenByDescending(u => u.Puan)
                .FirstOrDefault();
        }
    }

}
