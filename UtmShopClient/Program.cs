using System.Globalization;
using System.Net.Security;
using UtmShopClient.Api;

static string Prompt(string label, string? defaultValue = null)
{
    while (true)
    {
        Console.Write(defaultValue is null ? $"{label}: " : $"{label} [{defaultValue}]: ");
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s))
            return s.Trim();
        if (defaultValue is not null)
            return defaultValue;
    }
}

static long PromptLong(string label)
{
    while (true)
    {
        var s = Prompt(label);
        if (long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value > 0)
            return value;
        Console.WriteLine("Valoare invalidă. Introdu un număr > 0.");
    }
}

static decimal PromptDecimal(string label)
{
    while (true)
    {
        var s = Prompt(label);
        if (decimal.TryParse(s.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0)
            return value;
        Console.WriteLine("Valoare invalidă. Introdu un număr (ex: 12.50).");
    }
}

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== UtmShop HTTP Client =====");
    Console.WriteLine("1) Listează categorii");
    Console.WriteLine("2) Detalii categorie (după id)");
    Console.WriteLine("3) Creează categorie nouă");
    Console.WriteLine("4) Șterge categorie");
    Console.WriteLine("5) Modifică titlul categoriei");
    Console.WriteLine("6) Creează produs în categorie");
    Console.WriteLine("7) Listează produse din categorie");
    Console.WriteLine("0) Ieșire");
    Console.Write("Alege opțiunea: ");
}

var baseUrl = Prompt("Base URL", "https://localhost:44370/");
if (!baseUrl.EndsWith("/"))
    baseUrl += "/";

var handler = new HttpClientHandler();

// Swagger screenshot shows IIS Express HTTPS (self-signed dev cert).
// Allow it for localhost to avoid TLS handshake failures.
if (baseUrl.StartsWith("https://localhost", StringComparison.OrdinalIgnoreCase))
{
    handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;
}

using var http = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
var api = new ShopApiClient(http);

while (true)
{
    PrintMenu();
    var choice = (Console.ReadLine() ?? "").Trim();
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
            {
                var cats = await api.GetCategories();
                if (cats is null || cats.Count == 0)
                {
                    Console.WriteLine("Nu există categorii (sau serverul a întors răspuns gol).");
                    break;
                }

                foreach (var c in cats)
                    Console.WriteLine($"- Id={c.Id}  Name={c.Name}  ItemsCount={c.ItemsCount}");
                break;
            }

            case "2":
            {
                var id = PromptLong("Category id");
                var cat = await api.GetCategory(id);
                if (cat is null || cat.Count == 0)
                {
                    Console.WriteLine("Categoria nu a fost găsită.");
                    break;
                }

                foreach (var c in cat)
                    Console.WriteLine($"Id={c.Id}  Name={c.Name}  ItemsCount={c.ItemsCount}");
                break;
            }

            case "3":
            {
                var title = Prompt("Titlu categorie");
                var (ok, status, created) = await api.CreateCategory(title);
                if (!ok)
                {
                    Console.WriteLine($"Eroare la creare categorie. HTTP {(int)status} ({status}).");
                    break;
                }

                Console.WriteLine($"Creat: Id={created?.Id}  Name={created?.Name}  ItemsCount={created?.ItemsCount}");
                break;
            }

            case "4":
            {
                var id = PromptLong("Category id");
                var (ok, status) = await api.DeleteCategory(id);
                Console.WriteLine(ok
                    ? "Șters cu succes."
                    : $"Nu s-a putut șterge. HTTP {(int)status} ({status}).");
                break;
            }

            case "5":
            {
                var id = PromptLong("Category id");
                var newTitle = Prompt("Titlu nou");
                var (ok, status, updated) = await api.UpdateCategoryTitle(id, newTitle);
                if (!ok)
                {
                    Console.WriteLine($"Nu s-a putut modifica titlul. HTTP {(int)status} ({status}).");
                    break;
                }

                Console.WriteLine($"Actualizat: Id={updated?.Id}  Name={updated?.Name}  ItemsCount={updated?.ItemsCount}");
                break;
            }

            case "6":
            {
                var categoryId = PromptLong("Category id");
                var title = Prompt("Titlu produs");
                var price = PromptDecimal("Preț");
                var (ok, status, created) = await api.CreateProduct(categoryId, title, price);
                if (!ok)
                {
                    Console.WriteLine($"Eroare la creare produs. HTTP {(int)status} ({status}).");
                    break;
                }

                Console.WriteLine($"Creat produs: Id={created?.Id}  Title={created?.Title}  Price={created?.Price}  CategoryId={created?.CategoryId}");
                break;
            }

            case "7":
            {
                var categoryId = PromptLong("Category id");
                var products = await api.GetCategoryProducts(categoryId);
                if (products is null || products.Count == 0)
                {
                    Console.WriteLine("Nu există produse (sau categoria nu există).");
                    break;
                }

                foreach (var p in products)
                    Console.WriteLine($"- Id={p.Id}  Title={p.Title}  Price={p.Price}  CategoryId={p.CategoryId}");
                break;
            }

            case "0":
                return;

            default:
                Console.WriteLine("Opțiune invalidă.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Eroare de rețea: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Eroare: {ex.Message}");
    }
}
