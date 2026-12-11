namespace Gestion.API.Requests.Ingredient
{
    public record CreateIngredientRequest(string Name, decimal Price, string Types);
}
