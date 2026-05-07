using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using UtmShopClient.Models;

namespace UtmShopClient.Api;

public sealed class ShopApiClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json;

    public ShopApiClient(HttpClient http)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _json = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
    }

    public async Task<IReadOnlyList<CategoryShortDto>?> GetCategories(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<CategoryShortDto>>("api/Category/categories", _json, ct);

    public async Task<IReadOnlyList<CategoryShortDto>?> GetCategory(long id, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<CategoryShortDto>>($"api/Category/categories/{id}", _json, ct);

    public async Task<IReadOnlyList<ProductShortDto>?> GetCategoryProducts(long categoryId, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<ProductShortDto>>($"api/Category/categories/{categoryId}/products", _json, ct);

    public async Task<(bool ok, HttpStatusCode status, CategoryShortDto? created)> CreateCategory(string title, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("api/Category/categories", new CreateCategoryDto { Title = title }, _json, ct);
        if (!res.IsSuccessStatusCode)
            return (false, res.StatusCode, null);

        var dto = await res.Content.ReadFromJsonAsync<CategoryShortDto>(_json, ct);
        return (true, res.StatusCode, dto);
    }

    public async Task<(bool ok, HttpStatusCode status)> DeleteCategory(long id, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"api/Category/categories/{id}", ct);
        return (res.IsSuccessStatusCode, res.StatusCode);
    }

    public async Task<(bool ok, HttpStatusCode status, CategoryShortDto? updated)> UpdateCategoryTitle(long id, string newTitle, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"api/Category/{id}", new CreateCategoryDto { Title = newTitle }, _json, ct);
        if (!res.IsSuccessStatusCode)
            return (false, res.StatusCode, null);

        var dto = await res.Content.ReadFromJsonAsync<CategoryShortDto>(_json, ct);
        return (true, res.StatusCode, dto);
    }

    public async Task<(bool ok, HttpStatusCode status, ProductShortDto? created)> CreateProduct(long categoryId, string title, decimal price, CancellationToken ct = default)
    {
        var payload = new ProductShortDto
        {
            Id = 0,
            Title = title,
            Price = price,
            CategoryId = categoryId,
        };

        var res = await _http.PostAsJsonAsync($"api/Category/categories/{categoryId}/products", payload, _json, ct);
        if (!res.IsSuccessStatusCode)
            return (false, res.StatusCode, null);

        var dto = await res.Content.ReadFromJsonAsync<ProductShortDto>(_json, ct);
        return (true, res.StatusCode, dto);
    }
}

