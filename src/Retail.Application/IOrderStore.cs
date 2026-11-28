using Retail.Domain;
namespace Retail.Application;
public interface IOrderStore {
 Task<List<Order>> List(CancellationToken ct);
 Task<Order?> Find(Guid id, CancellationToken ct);
 Task Add(Order order, CancellationToken ct);
 Task Save(CancellationToken ct);
 Task Delete(Order order, CancellationToken ct);
 Task<bool> Ready(CancellationToken ct);
}
