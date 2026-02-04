using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Velaro.Messaging.Extensions;

public static class IEnumerableExtensions
{
    public static async Task<T> FirstOrDefaultAsync<T>(this IEnumerable<T> list, Func<T, Task<bool>> predicate)
    {
        foreach (var item in list)
        {
            if (await predicate(item))
            {
                return item;
            }
        }

        return default;
    }

    public static async Task<bool> AllAsync<T>(this IEnumerable<T> list, Func<T, Task<bool>> predicate)
    {
        foreach (var item in list)
        {
            if (!await predicate(item))
            {
                return false;
            }
        }

        return true;
    }

    public static async Task<bool> AnyAsync<T>(this IEnumerable<T> list, Func<T, Task<bool>> predicate)
    {
        foreach (var item in list)
        {
            if (await predicate(item))
            {
                return true;
            }
        }

        return false;
    }
    
    public static async Task<IEnumerable<T>> WhereAsync<T>(this IEnumerable<T> list, Func<T, Task<bool>> predicate)
    {
        var result = new List<T>();
        foreach (var item in list)
        {
            if (await predicate(item))
            {
                result.Add(item);
            }
        }

        return result;
    }
}