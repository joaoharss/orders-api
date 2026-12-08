namespace orders_api.Models;

public class Order
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime CreateOrder { get; set; }
}