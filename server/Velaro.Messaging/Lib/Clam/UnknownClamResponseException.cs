#nullable disable

using System;

namespace Velaro.Messaging.Lib.Clam
{
    public class UnknownClamResponseException(string response)
        : Exception(String.Format("Unable to parse the server response: {0}", response));
}