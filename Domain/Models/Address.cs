namespace Examples.Domain.Models
{
    public class Address
    {
        public string Street { get; }
        public string City { get; }
        public string Country { get; }

        public Address(string street, string city, string country)
        {
            Street = street;
            City = city;
            Country = country;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Street)
                && !string.IsNullOrWhiteSpace(City)
                && !string.IsNullOrWhiteSpace(Country);
        }

        public override string ToString() => $"{Street}, {City}, {Country}";
    }
}
