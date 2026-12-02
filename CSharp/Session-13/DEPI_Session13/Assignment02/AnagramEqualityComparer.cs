using System.Diagnostics.CodeAnalysis;

namespace Session_13
{
    internal class AnagramEqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (x is null && y is null)
                return true;

            if (x is null || y is null)
                return false;

            return Normalize(x) == Normalize(y);
        }

        public int GetHashCode([DisallowNull] string obj)
            => Normalize(obj).GetHashCode();

        private static string Normalize(string word)
        {
            char[] chars = word.Trim().ToLowerInvariant().ToCharArray();
            Array.Sort(chars);
            return new string(chars);
        }
    }
}
