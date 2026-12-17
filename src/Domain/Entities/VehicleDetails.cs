namespace Domain.Entities;

public sealed class VehicleDetails
{
    private VehicleDetails() { }

    internal VehicleDetails(Guid assetId, string? make, string? model, int? modelYear, string? registrationPlate)
    {
        AssetId = assetId;
        Update(make, model, modelYear, registrationPlate);
    }

    public Guid AssetId { get; private set; }
    public string? Make { get; private set; }
    public string? Model { get; private set; }
    public int? ModelYear { get; private set; }
    public string? RegistrationPlate { get; private set; }

    internal void Update(string? make, string? model, int? modelYear, string? registrationPlate)
    {
        Make = make;
        Model = model;
        ModelYear = modelYear;
        RegistrationPlate = registrationPlate;
    }
}
