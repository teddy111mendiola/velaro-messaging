using System.Collections.Generic;
using System;

namespace Velaro.Messaging.Integrations.Netsuite
{

    public class NetsuiteEstimateFields
    {
        public BillingAddress billingAddress { get; set; }
        public bool canHaveStackable { get; set; }
        public DateTime createdDate { get; set; }
        public Currency currency { get; set; }
        public bool custbody5 { get; set; }
        public bool custbody6 { get; set; }
        public CustbodyAllowCustomPriceLvlForMs custbody_allow_custom_price_lvl_for_ms { get; set; }
        public CustbodyBlockCustomPriceLevel custbody_block_custom_price_level { get; set; }
        public CustbodyEndUser custbody_end_user { get; set; }
        public CustbodyOrderType custbody_order_type { get; set; }
        public bool custbody_custom_price_is_annual_rate { get; set; }
        public bool custbody_eitf81_contingent_handlng_run { get; set; }
        public bool custbody_eitf81_cs_contingent_item_msg { get; set; }
        public bool custbody_eitf81_ise81bundle { get; set; }
        public bool custbody_eitf81_mu_isprocessed { get; set; }
        public bool custbody_eitf81_mu_needs_processing { get; set; }
        public bool custbody_manual_renewal { get; set; }
        public CustbodyNondeductibleRefTran custbody_nondeductible_ref_tran { get; set; }
        public CustbodySalesRepClass custbody_sales_rep_class { get; set; }
        public CustbodySalesRepDepartment custbody_sales_rep_department { get; set; }
        public CustomForm customForm { get; set; }
        public double discountTotal { get; set; }
        public string dueDate { get; set; }
        public Entity entity { get; set; }
        public EntityStatus entityStatus { get; set; }
        public double exchangeRate { get; set; }
        public string expectedCloseDate { get; set; }
        public ForecastType forecastType { get; set; }
        public string id { get; set; }
        public bool isTaxable { get; set; }
        public EstimateItem item { get; set; }
        public DateTime lastModifiedDate { get; set; }
        public Opportunity opportunity { get; set; }
        public Partners partners { get; set; }
        public string prevDate { get; set; }
        public string previousOpportunity { get; set; }
        public int prevRep { get; set; }
        public double probability { get; set; }
        public SalesRep salesRep { get; set; }
        public bool shipIsResidential { get; set; }
        public ShippingAddress shippingAddress { get; set; }
        public Status status { get; set; }
        public Subsidiary subsidiary { get; set; }
        public double subtotal { get; set; }
        public bool syncPartnerTeams { get; set; }
        public bool toBeEmailed { get; set; }
        public bool toBeFaxed { get; set; }
        public bool toBePrinted { get; set; }
        public double total { get; set; }
        public string tranDate { get; set; }
        public string tranId { get; set; }
        public string transactionNumber { get; set; }
        public bool visibleToCustomer { get; set; }
    }
    public class BillingAddress
    {
        public List<Link> links { get; set; }
    }

    public class Currency
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodyAllowCustomPriceLvlForMs
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodyBlockCustomPriceLevel
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodyNondeductibleRefTran
    {
        public List<Link> links { get; set; }
    }

    public class CustbodySalesRepClass
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodySalesRepDepartment
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustomForm
    {
        public List<object> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class Entity
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class EntityStatus
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class ForecastType
    {
        public List<object> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class EstimateItem
    {
        public List<EstimateLineItem> items { get; set; }
    }

    public class EstimateLineItem
    {
        public ItemRef item { get; set; }
    }

    public class ItemRef
    {
        public int id { get; set; }
    }

    public class Link
    {
        public string rel { get; set; }
        public string href { get; set; }
        public string method { get; set; }
    }

    public class Opportunity
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class Partners
    {
        public List<Link> links { get; set; }
    }

    public class SalesRep
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class ShippingAddress
    {
        public List<Link> links { get; set; }
    }

    public class Status
    {
        public List<object> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class Subsidiary
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodyEndUser
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

    public class CustbodyOrderType
    {
        public List<Link> links { get; set; }
        public string id { get; set; }
        public string refName { get; set; }
    }

}
