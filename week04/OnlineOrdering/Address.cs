namespace OnlineOrdering;

public class Address
{
    private readonly string _street;
    private readonly string _city;
    private readonly string _stateOrProvince;
    private readonly string _postalCode;
    private readonly string _country;

    public Address(
        string street,
        string city,
        string stateOrProvince,
        string postalCode,
        string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _postalCode = postalCode;
        _country = country;
    }

    public bool IsInUSA()
    {
        return _country.Equals("USA", StringComparison.OrdinalIgnoreCase)
            || _country.Equals("United States", StringComparison.OrdinalIgnoreCase)
            || _country.Equals("United States of America", StringComparison.OrdinalIgnoreCase);
    }

    public string GetFullAddress()
    {
        return $"{_street}{Environment.NewLine}{_city}, {_stateOrProvince} {_postalCode}{Environment.NewLine}{_country}";
    }
}
