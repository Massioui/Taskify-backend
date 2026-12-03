using Microsoft.AspNetCore.Mvc;

namespace Taskify.WebApi.Controllers;

[ApiController]
[Produces("application/json")]
[ApiExplorerSettings(IgnoreApi = true)]
public abstract class ApiControllerBase : ControllerBase
{ }
