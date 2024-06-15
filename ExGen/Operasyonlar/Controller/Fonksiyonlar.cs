using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Operasyonlar.Controller
{
    public class Fonksiyonlar
    {
        public static string controllerClass = "using Features.Features;\r\nusing MediatR;\r\nusing Microsoft.AspNetCore.Http;\r\nusing Microsoft.AspNetCore.Mvc;\r\n\r\n" +
            "namespace Web.Apixs.Controllers\r\n{\r\n    [Route(\"api/[controller]\")]\r\n    [ApiController]\r\n    public class AppEntitiesController : ControllerBase\r\n    {\r\n" +
            "        private readonly IMediator _mediator;\r\n\r\n        public AppEntitiesController(IMediator mediator)\r\n        {\r\n            _mediator = mediator;\r\n" +
            "        }\r\n\r\n        //@Creates\r\n\r\n        //@Getis\r\n\r\n        //@Gets\r\n\r\n        //@Updates\r\n\r\n        //@Deletes\r\n\r\n    }\r\n}";

        public static string controllerOlusturFonksiyonu = "[HttpPost]\r\n        public async Task<IActionResult> Add(AppEntityFeatureRequest req)\r\n        {\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string controllerGetirFonksiyonu = "[HttpGet(\"{id}\")]\r\n        public async Task<IActionResult> GetById(int id)\r\n        {\r\n" +
            "            AppEntityFeature2Request req = new() { id=id};\r\n\r\n            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string controllerHepsiniGetirFonksiyonu = "[HttpGet]\r\n        public async Task<IActionResult> GetAll()\r\n        {\r\n" +
            "            AppEntityFeature3Request req = new() { };\r\n\r\n            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string controllerGuncelleFonksiyonu = "[HttpPut]\r\n        public async Task<IActionResult> Update(AppEntityFeature4Request req)\r\n        {\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string controllerSilFonksiyonu = "[HttpDelete(\"{id}\")]\r\n        public async Task<IActionResult> Delete(int id)\r\n        {\r\n" +
            "            AppEntityFeature5Request req = new()\r\n            {\r\n                id = id,\r\n            };\r\n\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            if(!res.res)\r\n            {\r\n                return BadRequest(res);\r\n" +
            "            }\r\n\r\n            return Ok(res);\r\n        }";
    }
}