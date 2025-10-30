using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
        public interface IPricingRule
        {
            /// <summary>Kurallar sırayla uygulanır. input temel fiyat, context ek bilgiler içerir.</summary>
            decimal Apply(decimal currentPrice, WorkOrder context);
        }

        public class BaseFareRule : IPricingRule
        {
            private readonly decimal _baseFare;
            public BaseFareRule(decimal baseFare) => _baseFare = baseFare;

            public decimal Apply(decimal currentPrice, WorkOrder context) => currentPrice + _baseFare;
        }

        public class WeekendSurchargeRule : IPricingRule
        {
            public decimal Apply(decimal currentPrice, WorkOrder context)
            {
                var day = context.Talep.TalepZamani;
                if (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
                    return currentPrice * 1.20m; // %20 hafta sonu artışı
                return currentPrice;
            }
        }

        public class EmergencyFeeRule : IPricingRule
        {
            public decimal Apply(decimal currentPrice, WorkOrder context) => context.Talep.Acil ? currentPrice + 50m : currentPrice;
        }

}
