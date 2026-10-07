using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DEPI_Session10
{
    internal class Range<T> where T : IComparable<T>, INumber<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
            => value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

        public T Length()
            => Max - Min;

    }
}
