namespace Velaro.Messaging.Services
{
    public class GeoLocationCityResponse
    {
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public int? Location { get; set; }
        public string PostalCode { get; set; }
        public string CityName { get; set; }
        public string Region { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
