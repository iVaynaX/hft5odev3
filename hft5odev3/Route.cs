using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    using System.Collections;
    using System.Collections.Generic;

    public class Route : IEnumerable<(int X, int Y)>
    {
        private readonly List<(int X, int Y)> _points = new();

        public void Add(int X, int Y) => _points.Add((X, Y));

        public IEnumerator<(int X, int Y)> GetEnumerator() => _points.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString() => string.Join(" -> ", _points.Select(p => $"({p.X},{p.Y})"));
    }

}
