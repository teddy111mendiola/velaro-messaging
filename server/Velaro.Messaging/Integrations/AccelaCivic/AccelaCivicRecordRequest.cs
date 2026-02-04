using System;
using System.Collections.Generic;

namespace Accela.Models
{
    public class AccelaCivicRecordRequest
    {
        public int ActualProductionUnit { get; set; }
        public List<Address> Addresses { get; set; }
        public DateTime AppearanceDate { get; set; }
        public string AppearanceDayOfWeek { get; set; }
        public DateTime AssignedDate { get; set; }
        public string AssignedToDepartment { get; set; }
        public string AssignedUser { get; set; }
        public decimal Balance { get; set; }
        public bool Booking { get; set; }
        public string ClosedByDepartment { get; set; }
        public string ClosedByUser { get; set; }
        public DateTime ClosedDate { get; set; }
        public DateTime CompleteDate { get; set; }
        public string CompletedByDepartment { get; set; }
        public string CompletedByUser { get; set; }
        public List<Condition> ConditionOfApprovals { get; set; }
        public List<Condition> Conditions { get; set; }
        public CodeValue ConstructionType { get; set; }
        public List<Contact> Contacts { get; set; }
        public decimal CostPerUnit { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedByCloning { get; set; }
        public string CustomId { get; set; }
        public string Description { get; set; }
        public string Module { get; set; }
        public string Name { get; set; }
        public CodeValue Priority { get; set; }
        public List<Owner> Owners { get; set; }
        public List<Parcel> Parcels { get; set; }
        public bool PublicOwned { get; set; }
        public string RecordClass { get; set; }
        public RenewalInfo RenewalInfo { get; set; }
        public CodeValue ReportedChannel { get; set; }
        public CodeValue ReportedType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public CodeValue Severity { get; set; }
        public string ShortNotes { get; set; }
        public CodeValue Status { get; set; }
        public CodeValue StatusReason { get; set; }
        public string StatusType { get; set; }
        public RecordType Type { get; set; }
    }

    public class Address
    {
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public CodeValue AddressTypeFlag { get; set; }
        public string City { get; set; }
        public CodeValue Country { get; set; }
        public string PostalCode { get; set; }
        public CodeValue State { get; set; }
        public CodeValue Status { get; set; }
        public string StreetAddress { get; set; }
        public string StreetName { get; set; }
        public CodeValue StreetSuffix { get; set; }
        public CodeValue Type { get; set; }
        public string UnitStart { get; set; }
        public string UnitEnd { get; set; }
        public CodeValue UnitType { get; set; }
        public double XCoordinate { get; set; }
        public double YCoordinate { get; set; }
    }

    public class Condition
    {
        public CodeValue ActionByDepartment { get; set; }
        public CodeValue ActionByUser { get; set; }
        public CodeValue ActiveStatus { get; set; }
        public string AdditionalInformation { get; set; }
        public DateTime AppliedDate { get; set; }
        public CodeValue AppliedByDepartment { get; set; }
        public CodeValue AppliedByUser { get; set; }
        public bool DisplayNoticeInAgency { get; set; }
        public string LongComments { get; set; }
        public string Name { get; set; }
        public CodeValue Priority { get; set; }
        public CodeValue Severity { get; set; }
        public CodeValue Status { get; set; }
        public DateTime StatusDate { get; set; }
        public CodeValue Type { get; set; }
    }

    public class CodeValue
    {
        public string Text { get; set; }
        public string Value { get; set; }
    }

    public class Contact
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone1 { get; set; }
        public string Fax { get; set; }
        public CodeValue Status { get; set; }
        public CodeValue Type { get; set; }
    }

    public class Owner
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public CodeValue Status { get; set; }
        public string Type { get; set; }
    }

    public class Parcel
    {
        public string ParcelNumber { get; set; }
        public CodeValue Status { get; set; }
        public CodeValue Subdivision { get; set; }
    }

    public class RenewalInfo
    {
        public DateTime ExpirationDate { get; set; }
        public CodeValue ExpirationStatus { get; set; }
    }

    public class RecordType
    {
        public string Alias { get; set; }
        public string Category { get; set; }
        public string Group { get; set; }
        public string Type { get; set; }
        public string SubType { get; set; }
        public string Text { get; set; }
        public string Value { get; set; }
    }
}
