using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;

namespace project_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReflexionApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetApiDocumentation()
        {
            var apiDescription = new List<object>();

            var assembly = Assembly.GetExecutingAssembly();
            var controllers = assembly.GetTypes();

            foreach (var controller in controllers)
            {
                var routeAttr = controller.GetCustomAttribute<RouteAttribute>();
                string baseRoute = "";

                if (routeAttr != null && routeAttr.Template != null)
                {
                    baseRoute = routeAttr.Template;
                }
                else
                {
                    baseRoute = "api/[controller]";
                }

                string realControllerName = controller.Name.Replace("Controller", "");
                baseRoute = baseRoute.Replace("[controller]", realControllerName);

                var methods = controller.GetMethods();

                foreach (var method in methods)
                {
                    var httpMethodAttr = method.GetCustomAttribute<HttpMethodAttribute>();

                    if (httpMethodAttr == null)
                    {
                        continue;
                    }

                    string fullRoute = baseRoute;

                    if (httpMethodAttr.Template != null)
                    {
                        fullRoute = fullRoute + "/" + httpMethodAttr.Template;
                    }

                    var parameterList = new List<object>();

                    foreach (var p in method.GetParameters())
                    {
                        string parameterSource = "URL (Adresa)";

                        if (p.GetCustomAttribute<FromBodyAttribute>() != null)
                        {
                            parameterSource = "Body (JSON Tělo)";
                        }
                        parameterList.Add(new
                        {
                            Name = p.Name,
                            Type = p.ParameterType.Name,
                            Source = parameterSource
                        });
                    }

                    apiDescription.Add(new
                    {
                        Controller = controller.Name,
                        Action = method.Name,
                        Route = fullRoute,
                        Parameters = parameterList,
                        ReturnType = method.ReturnType.Name
                    });
                }
            }

            return Ok(apiDescription);
        }
    }
}
