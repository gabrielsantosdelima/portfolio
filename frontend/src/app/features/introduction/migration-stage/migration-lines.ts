export interface MigrationLine {
  readonly legacy: string;
  readonly modern: string;
}

export const MIGRATION_LINES: readonly MigrationLine[] = [
  { legacy: '[ApiController, Route("api/accounts")]', modern: 'public static class AccountEndpoints' },
  { legacy: 'public class AccountsController', modern: '{' },
  { legacy: '  : ControllerBase', modern: '  public static void MapAccounts(' },
  { legacy: '{', modern: '    this IEndpointRouteBuilder routes) =>' },
  { legacy: '  private readonly IAccountService _service;', modern: '    routes.MapGet("/api/accounts/{id:int}",' },
  { legacy: '', modern: '      async Task<Results<Ok<Account>, NotFound>>(' },
  { legacy: '  public AccountsController(', modern: '        int id,' },
  { legacy: '    IAccountService service)', modern: '        HybridCache cache,' },
  { legacy: '  {', modern: '        IAccountReader reader,' },
  { legacy: '    _service = service;', modern: '        CancellationToken token) =>' },
  { legacy: '  }', modern: '      {' },
  { legacy: '', modern: '        var account = await cache.GetOrCreateAsync(' },
  { legacy: '  [HttpGet("{id}")]', modern: '          $"account:{id}",' },
  { legacy: '  public IActionResult Get(int id)', modern: '          async cancel =>' },
  { legacy: '  {', modern: '            await reader.FindAsync(id, cancel),' },
  { legacy: '    var account =', modern: '          cancellationToken: token);' },
  { legacy: '      _service.GetById(id).Result;', modern: '' },
  { legacy: '    if (account == null)', modern: '        return account is null' },
  { legacy: '      return NotFound();', modern: '          ? TypedResults.NotFound()' },
  { legacy: '    return Ok(account);', modern: '          : TypedResults.Ok(account);' },
  { legacy: '  }', modern: '      });' },
  { legacy: '}', modern: '}' },
];
