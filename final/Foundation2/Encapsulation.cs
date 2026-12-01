namespace OnlineOrdering;

public class Address(string street, string city, string stateOrProvince, string country)
{
    private readonly string _street = street;
    private readonly string _city = city;
    private readonly string _stateOrProvince = stateOrProvince;
    private readonly string _country = country;

    public string Street => _street;
    public string City => _city;
    public string StateOrProvince => _stateOrProvince;
    public string Country => _country;


    public bool IsInUSA()
    {
        string normalized = _country.Trim().ToUpperInvariant();
        return normalized == "USA" || normalized == "US" || normalized == "UNITED STATES";
    }


    public string GetFullAddressString()
    {
        return $"{_street}\n{_city}, {_stateOrProvince}\n{_country}";
    }
}


public class Customer(string name, Address address)
{
    private readonly string _name = name;
    private readonly Address _address = address;

    public string Name => _name;
    public Address Address => _address;


    public bool LiveInUSA()
    {
        return _address.IsInUSA();
    }
}



public class Product(string name, string productID, decimal pricePerUnit, int quantity)
{
    private readonly string _name = name;
    private readonly string _productID = productID;
    private readonly decimal _pricePerUnit = pricePerUnit;
    private readonly int _quantity = quantity;

    public string Name => _name;
    public string ProductID => _productID;
    public decimal PricePerUnit => _pricePerUnit;
    public int Quantity => _quantity;


    public decimal GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }
}




public class Order(Customer customer)
{
    private readonly List<Product> _products = [];
    private readonly Customer _customer = customer;

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }


    public decimal CalculateTotalCost()
    {
        decimal productsTotal = 0m;
        foreach (Product product in _products)
        {
            productsTotal += product.GetTotalCost();
        }

        decimal shippingCost = _customer.LiveInUSA() ? 5m : 35m;
        return productsTotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        List<string> lines = ["PACKING LABEL:"];
        foreach (Product product in _products)
        {
            lines.Add($"- {product.Name} (ID: {product.ProductID}) x{product.Quantity}");
        }
        return string.Join("\n", lines);
    }

    public string GetShippingLabel()
    {
        return $"SHIPPING LABEL:\n{_customer.Name}\n{_customer.Address.GetFullAddressString()}";
    }
}