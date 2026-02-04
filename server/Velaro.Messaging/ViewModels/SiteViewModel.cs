using Velaro.Messaging.Data.v10Config;

namespace Velaro.Messaging.ViewModels;

public class SiteViewModel(Site site)
{
    public int SiteID { get; set; } = site.SiteId;
    public string CompanyName { get; set; } = site.CompanyName;
}