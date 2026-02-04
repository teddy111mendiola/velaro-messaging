using System.Collections.Generic;
using System;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteReturnAuthorizationFields
    {
        public NetSuiteAddress billingAddress { get; set; }
        public bool canHaveStackable { get; set; }
        public DateTime createdDate { get; set; }
        public NetSuiteRef currency { get; set; }
        public string custbody3 { get; set; }
        public bool custbody5 { get; set; }
        public bool custbody6 { get; set; }
        public NetSuiteRef custbody_allow_custom_price_lvl_for_ms { get; set; }
        public NetSuiteRef custbody_bill_to_tier { get; set; }
        public NetSuiteRef custbody_block_custom_price_level { get; set; }
        public bool custbody_custom_price_is_annual_rate { get; set; }
        public bool custbody_eitf81_contingent_handlng_run { get; set; }
        public bool custbody_eitf81_cs_contingent_item_msg { get; set; }
        public bool custbody_eitf81_ise81bundle { get; set; }
        public bool custbody_eitf81_mu_isprocessed { get; set; }
        public bool custbody_eitf81_mu_needs_processing { get; set; }
        public NetSuiteRef custbody_end_user { get; set; }
        public string custbody_end_user_email_address { get; set; }
        public bool custbody_manual_renewal { get; set; }
        public string custbody_nondeductible_ref_tran { get; set; }
        public NetSuiteRef custbody_order_type { get; set; }
        public string custbody_report_timestamp { get; set; }
        public NetSuiteRef custbody_ship_to_tier { get; set; }
        public double custbody_tran_term_in_months { get; set; }
        public NetSuiteRef customForm { get; set; }
        public double deferredRevenue { get; set; }
        public double discountTotal { get; set; }
        public string email { get; set; }
        public NetSuiteRef entity { get; set; }
        public double exchangeRate { get; set; }
        public bool excludeCommission { get; set; }
        public string id { get; set; }
        public bool isCrossSubTransaction { get; set; }
        public Item item { get; set; }
        public DateTime lastModifiedDate { get; set; }
        public NetSuiteRef orderStatus { get; set; }
        public string originator { get; set; }
        public string partners { get; set; }
        public string prevDate { get; set; }
        public double recognizedRevenue { get; set; }
        public string revCommitStatus { get; set; }
        public string revenueStatus { get; set; }
        public bool revRecOnRevCommitment { get; set; }
        public string salesEffectiveDate { get; set; }
        public bool shipIsResidential { get; set; }
        public bool shipOverride { get; set; }
        public NetSuiteAddress shippingAddress { get; set; }
        public NetSuiteRef source { get; set; }
        public NetSuiteRef status { get; set; }
        public NetSuiteRef subsidiary { get; set; }
        public double subtotal { get; set; }
        public bool syncPartnerTeams { get; set; }
        public bool toBeEmailed { get; set; }
        public bool toBeFaxed { get; set; }
        public bool toBePrinted { get; set; }
        public double total { get; set; }
        public string tranDate { get; set; }
        public string tranId { get; set; }
        public bool tranIsVsoeBundle { get; set; }
        public string transactionNumber { get; set; }
        public bool vsoeAutoCalc { get; set; }
    }

    public class NetSuiteAddress
    {
        public string addrText { get; set; }
        public NetSuiteRef country { get; set; }
        public bool @override { get; set; }
    }

    public class Item
    {
        public List<Items> items { get; set; }
    }

    public class Items
    {
        public double amount { get; set; }
        public NetSuiteRef custcol_item_category { get; set; }
        public NetSuiteRef custcol_item_pricing_type { get; set; }
        public bool custcol_opt_out_ms { get; set; }
        public bool custcol_out_of_synch { get; set; }
        public NetSuiteRef custcol_product_line { get; set; }
        public NetSuiteRef custcol_quantity_type { get; set; }
        public bool custcol_renewals_exclusion { get; set; }
        public bool custcol_reset_renewal_data { get; set; }
        public double custcol_statistical_value_base_curr { get; set; }
        public bool deferRevRec { get; set; }
        public bool isClosed { get; set; }
        public bool isDropShipment { get; set; }
        public bool isOpen { get; set; }
        public NetSuiteRef item { get; set; }
        public NetSuiteRef itemSubtype { get; set; }
        public NetSuiteRef itemType { get; set; }
        public int line { get; set; }
        public bool linked { get; set; }
        public bool marginal { get; set; }
        public NetSuiteRef price { get; set; }
        public bool printItems { get; set; }
        public double quantity { get; set; }
        public double quantityBilled { get; set; }
        public double rate { get; set; }
        public string rateSchedule { get; set; }
        public string revrec_recurrencetype { get; set; }
        public string revRecEndDate { get; set; }
        public NetSuiteRef revRecSchedule { get; set; }
        public string revRecStartDate { get; set; }
    }

    public class NetSuiteRef
    {
        public string id { get; set; }
        public string refName { get; set; }
    }
}
