using Netcompany.Net.DomainDrivenDesign.Models;
using RoutePlanning.Domain.Users;

namespace RoutePlanning.Application.Users.Queries.AuthenticatedUser;

public sealed record AuthenticatedUser(
    EntityId<Guid, User> Id, string Username);
