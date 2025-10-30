using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public static class Guard
    {
        public static void NotNull(object? obj, string name)
        {
            if (obj is null) throw new ArgumentNullException(name);
        }
    }

    public static class MoneyFormatter
    {
        public static string Format(decimal value) => string.Format("{0:C2}", value); // culture'a göre format değişir
    }

}
