using System.Collections.Generic;

namespace Velaro.Messaging.Services.CRM.NetSuite;

public class NetSuiteApiResult
{
    public List<NetSuiteCustomerItem> Items { get; set; }
}

public class NetSuiteCustomerItem
{
    public string Id { get; set; }

    public string SearchStage { get; set; }
}