using System;

[Serializable]
public class Farm
{
    public string Id;
    public string OrganizationId;

    public string Name;
    public string Description;
    public string ImageUrl;

    public FarmLocation Location;

    public double Area;
    public AreaUnit AreaUnit;

    public FarmStatus Status;

    public DateTime CreatedAt;
    public DateTime UpdatedAt;
}

[Serializable]
public class FarmLocation
{
    public string Country;
    public string City;
    public string Address;

    public double Latitude;
    public double Longitude;
}

public enum AreaUnit
{
    Feddan,
    Hectare,
    SquareMeter,
    Acre
}

public enum FarmStatus
{
    Active,
    Inactive,
    Archived
}