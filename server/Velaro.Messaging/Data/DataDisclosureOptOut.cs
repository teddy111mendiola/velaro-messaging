using System;
using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.Data;

public class DataDisclosureOptOut
{
    [Key]
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string UserName { get; set; }
    public bool DataDisclosureOptOutEnabled { get; set; }
    public DateTimeOffset Date { get; set; }
}