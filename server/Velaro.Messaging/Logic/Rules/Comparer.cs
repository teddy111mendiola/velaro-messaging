using System;
using System.Collections.Generic;

namespace Velaro.Messaging.Logic.Rules
{
    public static class Comparer
    {
        public static bool Compare(string a, string b, string comparator)
        {
            return comparator switch
            {
                "equals" => string.Equals(a, b, StringComparison.Ordinal),
                "notEquals" => !string.Equals(a, b, StringComparison.Ordinal),
                "contains" => a.Contains(b, StringComparison.Ordinal),
                "notContains" => !a.Contains(b, StringComparison.Ordinal),
                "greaterThan" or "lessThan" => CompareNumeric(a, b, comparator),
                "exists" => !string.IsNullOrEmpty(a),
                "notExists" => string.IsNullOrEmpty(a),
                _ => throw new ComparatorException("Unknown string comparator type")
            };
        }

        public static bool Compare(DateTime a, DateTime b, string comparator)
        {
            return comparator switch
            {
                "equals" => a == b,
                "notEquals" => a != b,
                "greaterThan" => a > b,
                "lessThan" => a < b,
                _ => throw new ComparatorException("Unknown date comparator type")
            };
        }

        public static bool Compare<T>(List<T> a, T b, string comparator)
        {
            if (a == null || b == null)
                throw new ComparatorException("Inputs cannot be null");

            return comparator switch
            {
                "equals" => a.Contains(b),
                "notEquals" => !a.Contains(b),
                _ => throw new ComparatorException("Unknown list comparator type")
            };
        }

        private static bool CompareNumeric(string a, string b, string comparator)
        {
            if (!long.TryParse(a, out var numA) || !long.TryParse(b, out var numB))
                throw new ComparatorException("Invalid string comparison for numeric values");

            return comparator switch
            {
                "greaterThan" => numA > numB,
                "lessThan" => numA < numB,
                _ => throw new ComparatorException("Invalid numeric comparator")
            };
        }
    }

    public class ComparatorException(string message) : Exception(message);
}