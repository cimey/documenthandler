using System.ComponentModel;

namespace Models.Enums;

public enum EventType : short
{
    [Description("Vehicle Purchase")]
    VehiclePurchase = 0,
    [Description("Property Purchase")]
    PropertyPurchase,
    [Description("Medical")]
    Medical,
    [Description("Travel")]
    Travel,
    [Description("Job")]    
    Job,
    [Description("Renovation")]
    Renovation,
    [Description("Other")]
    Other
}

public enum EventStatus : short
{
    [Description("Active")]
    Active = 0,
    [Description("Completed")]
    Completed,
    [Description("Pending")]
    Pending,
    [Description("Archived")]
    Archived
}

public enum EventAttachmentPurpose
{
    SupportingDocument = 0,
    Photo = 1
}