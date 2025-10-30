using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hft5odev3
{
    public class Schedule
    {
        private readonly Dictionary<DateOnly, List<WorkOrder>> _byDay = new();

        public void Add(DateOnly day, WorkOrder workOrder)
        {
            if (!_byDay.TryGetValue(day, out var list))
            {
                list = new List<WorkOrder>();
                _byDay[day] = list;
            }
            list.Add(workOrder);
        }

        public List<WorkOrder> this[DateOnly day]
        {
            get
            {
                if (!_byDay.TryGetValue(day, out var list))
                    return new List<WorkOrder>();
                return list;
            }
        }
    }


}
