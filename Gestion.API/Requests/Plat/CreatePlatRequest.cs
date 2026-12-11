using Gestion.Domain.Entities;

namespace Gestion.API.Requests.Plat
{
    public record CreatePlatRequest(string Name, decimal Price, Guid RecettesId, Recettes recettes);
}
