using Microsoft.EntityFrameworkCore;
using Ordering.API.Domain.Aggregates;
using Ordering.API.Domain.Repositories;
using Shared.EntityFrameworkCore.Repositories;

namespace Ordering.API.Infrastructure.Persistence;

public class CustomerRepository : GenericRepository<Customer, OrderDbContext>, ICustomerRepository
{
    public CustomerRepository(OrderDbContext context) : base(context) { }

    public Task<Customer?> GetByKeycloakSubAsync(string keycloakSub, CancellationToken cancellationToken = default)
        => Set.FirstOrDefaultAsync(c => c.KeycloakSub == keycloakSub, cancellationToken);
}
