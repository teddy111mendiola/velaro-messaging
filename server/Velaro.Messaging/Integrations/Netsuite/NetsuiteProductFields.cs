using System;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteProductFields
    {
        public string AssetAccount { get; set; }
        public string AtpMethod { get; set; }
        public bool AvailableToPartners { get; set; }
        public bool CopyDescription { get; set; }
        public decimal Cost { get; set; }
        public string CostingMethod { get; set; }
        public string CostingMethodDisplay { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool CreateJob { get; set; }
        public string CurrencyPage { get; set; }
        public DateTime? DateLastModified { get; set; }
        public string Description { get; set; }
        public string DisplayName { get; set; }
        public bool DontShowPrice { get; set; }
        public bool EnforceMinQtyInternally { get; set; }
        public bool ExcludeFromSitemap { get; set; }
        public string ExpenseAccount { get; set; }
        public bool FroogleProductFeed { get; set; }
        public string FullName { get; set; }
        public decimal FxCost { get; set; }
        public bool GenerateAccruals { get; set; }
        public string Id { get; set; }
        public bool IncludeChildren { get; set; }
        public string IncomeAccount { get; set; }
        public bool IsDonationItem { get; set; }
        public bool IsDropShipItem { get; set; }
        public bool IsFulfillable { get; set; }
        public bool IsInactive { get; set; }
        public bool IsOnline { get; set; }
        public bool IsSpecialOrderItem { get; set; }
        public string ItemId { get; set; }
        public string ItemType { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public bool MatchBillToReceipt { get; set; }
        public string MetaTagHtml { get; set; }
        public bool NextagProductFeed { get; set; }
        public string OutOfStockBehavior { get; set; }
        public string Parent { get; set; }
        public decimal Price { get; set; }
        public string PriceLevel { get; set; }
        public string PriceLevelName { get; set; }
        public bool PrintItems { get; set; }
        public string PurchaseDescription { get; set; }
        public bool ShipIndividually { get; set; }
        public bool ShoppingProductFeed { get; set; }
        public bool ShopzillaProductFeed { get; set; }
        public bool ShowDefaultDonationAmount { get; set; }
        public string StoreDescription { get; set; }
        public string StoreDetailedDescription { get; set; }
        public string StoreDisplayImage { get; set; }
        public string StoreDisplayName { get; set; }
        public string StoreDisplayThumbnail { get; set; }
        public string Subsidiary { get; set; }
        public string SupplyReplenishmentMethod { get; set; }
        public int TotalQuantityOnHand { get; set; }
        public bool UseMarginalRates { get; set; }
        public bool VsoeDelivered { get; set; }
        public bool YahooProductFeed { get; set; }
    }
}
