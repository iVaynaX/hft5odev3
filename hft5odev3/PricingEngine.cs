using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class PricingEngine
    {
        private readonly List<IPricingRule> _rules = new();

        public void LoadRulesFromFolder(string folder)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var dll in Directory.GetFiles(folder, "*.dll"))
            {
                try
                {
                    var asm = Assembly.LoadFrom(dll);
                    var types = asm.GetTypes().Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                    foreach (var type in types)
                    {
                        var instance = Activator.CreateInstance(type) as IPricingRule;
                        if (instance != null) _rules.Add(instance);
                    }
                }
                catch
                {
                    // log; hataya dayanıklı olmalı
                }
            }
        }

        public decimal CalculatePrice(WorkOrder workOrder)
        {
            decimal price = 0;
            foreach (var rule in _rules)
            {
                price = rule.Apply(price, workOrder);
            }
            return price;
        }

        // Test amaçlı: kuralları manuel ekleme olanağı
        public void AddRule(IPricingRule rule) => _rules.Add(rule);
    }

}
