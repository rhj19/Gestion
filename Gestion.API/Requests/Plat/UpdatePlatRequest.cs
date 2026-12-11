using Gestion.Domain.Entities;

namespace Gestion.API.Requests.Plat
{
    public record UpdatePlatRequest(string Name, decimal Price);
}
