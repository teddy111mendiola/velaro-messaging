namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteResponse<T>
    {
        public T Response { get; set; }
        public NetsuiteError NetsuiteError { get; set; }
        public bool HasError => NetsuiteError != null;
    }
}