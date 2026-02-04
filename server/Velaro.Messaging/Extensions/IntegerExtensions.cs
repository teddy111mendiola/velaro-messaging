using System;

namespace Velaro.Messaging.Extensions;

public static class IntegerExtensions
{
    public static int GetValueOrThrow(this int? value)
    {
        if (value.HasValue)
        {
            return value.Value;
        }
        throw new Exception("integer cannot be null");
    }
}