using System;

public class AccelaCivicContactRequest
{
    public Address Address { get; set; }
    public TextValuePair BirthCity { get; set; }
    public DateTime? BirthDate { get; set; }
    public TextValuePair BirthRegion { get; set; }
    public TextValuePair BirthState { get; set; }
    public string BusinessName { get; set; }
    public string Comment { get; set; }
    public DateTime? DeceasedDate { get; set; }
    public string DriverLicenseNumber { get; set; }
    public TextValuePair DriverLicenseState { get; set; }
    public string Email { get; set; }
    public DateTime? EndDate { get; set; }
    public string Fax { get; set; }
    public string FaxCountryCode { get; set; }
    public string FederalEmployerId { get; set; }
    public string FirstName { get; set; }
    public string FullName { get; set; }
    public TextValuePair Gender { get; set; }
    public string Id { get; set; }
    public string IndividualOrOrganization { get; set; }
    public string LastName { get; set; }
    public string MiddleName { get; set; }
    public string OrganizationName { get; set; }
    public string PassportNumber { get; set; }
    public string Phone1 { get; set; }
    public string Phone1CountryCode { get; set; }
    public string Phone2 { get; set; }
    public string Phone2CountryCode { get; set; }
    public string Phone3 { get; set; }
    public string Phone3CountryCode { get; set; }
    public string PostOfficeBox { get; set; }
    public TextValuePair PreferredChannel { get; set; }
    public TextValuePair Race { get; set; }
    public TextValuePair Relation { get; set; }
    public TextValuePair Salutation { get; set; }
    public string ServiceProviderCode { get; set; }
    public string SocialSecurityNumber { get; set; }
    public string StateIdNumber { get; set; }
    public TextValuePair Status { get; set; }
    public string Suffix { get; set; }
    public string Title { get; set; }
    public string TradeName { get; set; }
    public TextValuePair Type { get; set; }
}

public class Address
{
    public string AddressLine1 { get; set; }
    public string AddressLine2 { get; set; }
    public string AddressLine3 { get; set; }
    public string City { get; set; }
    public TextValuePair Country { get; set; }
    public string PostalCode { get; set; }
    public TextValuePair State { get; set; }
}

public class TextValuePair
{
    public string Text { get; set; }
    public string Value { get; set; }
}
