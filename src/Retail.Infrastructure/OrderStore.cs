using Microsoft.EntityFrameworkCore;
using Retail.Domain;
using Retail.Application;
namespace Retail.Infrastructure;
public class OrderDb(DbContextOptions<OrderDb> options):DbContext(options) {
 public DbSet<Order> Orders => Set<Order>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<Order>().Property(x=>x.UnitPrice).HasPrecision(18,2);
  b.Entity<Order>().Property(x=>x.Product).HasMaxLength(200);
  b.Entity<Order>().Ignore(x=>x.Total);
  b.Entity<Order>().Property(x=>x.Status).IsConcurrencyToken();
 }
}
public class OrderStore(OrderDb db):IOrderStore {
 public Task<List<Order>> List(CancellationToken ct)=>db.Orders.AsNoTracking().OrderBy(x=>x.Id).Take(100).ToListAsync(ct);
 public Task<Order?> Find(Guid id,CancellationToken ct)=>db.Orders.SingleOrDefaultAsync(x=>x.Id==id,ct);
 public async Task Add(Order order,CancellationToken ct){db.Add(order);await Save(ct);}
 public async Task Save(CancellationToken ct)=>await db.SaveChangesAsync(ct);
 public async Task Delete(Order order,CancellationToken ct){db.Remove(order);await Save(ct);}
 public Task<bool> Ready(CancellationToken ct)=>db.Database.CanConnectAsync(ct);
}
