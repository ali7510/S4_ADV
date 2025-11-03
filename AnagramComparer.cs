using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S4_ADV
{
    internal class AnagramComparer : IEqualityComparer<char[]>
    {
        public bool Equals(char[]? x, char[]? y)
        {
            return x.OrderBy(c => c).SequenceEqual(y.OrderBy(c => c));
        }

        public int GetHashCode(char[] obj)
        {
            return obj.GetHashCode();
        }
    }
}
