namespace Retail.Domain;
public enum OrderStatus { Pending, Completed, Cancelled }
public class Order {
 public Guid Id { get; private set; } = Guid.NewGuid();
 public string Product { get; private set; } = "";
 public int Quantity { get; private set; }
 public decimal UnitPrice { get; private set; }
 public decimal Total => Quantity * UnitPrice;
 public OrderStatus Status { get; private set; }
 private Order() {}
 public Order(string product, int quantity, decimal unitPrice) {
  if (string.IsNullOrWhiteSpace(product) || product.Length > 200 || quantity is < 1 or > 10000 || unitPrice is <= 0 or > 1000000) throw new ArgumentException("Invalid order details.");
  Product=product.Trim(); Quantity=quantity; UnitPrice=unitPrice;
 }
 public void ChangeStatus(OrderStatus status) {
  if (!Enum.IsDefined(status) || Status != OrderStatus.Pending || status == OrderStatus.Pending) throw new InvalidOperationException("Only pending orders can be completed or cancelled.");
  Status=status;
 }
}
