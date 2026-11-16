namespace OrderProcessing.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }

    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    private Customer() { }

    public Customer(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.");

        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
    }
}