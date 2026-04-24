using ExamenViernesApi.Helpers;
using ExamenViernesApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExamenViernesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestingFilesController : ControllerBase
    {
        private HelperFotoTransform helperFoto;
        private IWebHostEnvironment hostEnvironment;

        public TestingFilesController(HelperFotoTransform helperfoto, IWebHostEnvironment hostEnvironment)
        {
            this.helperFoto = helperfoto;
            this.hostEnvironment = hostEnvironment;
        }

        [HttpGet("Images")]
        public ActionResult GetImagenes()
        {
            string path = Path.Combine(this.hostEnvironment.ContentRootPath, "Imagenes");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            string[] files = Directory.GetFiles(path);
            List<UploadImage> imagenes = new List<UploadImage>();
            
            string baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            foreach (var file in files)
            {
                string fileName = Path.GetFileName(file);
                imagenes.Add(new UploadImage
                {
                    FileName = fileName,
                    UrlPath = $"{baseUrl}/Imagenes/{fileName}"
                });
            }
            return Ok(imagenes);
        }

        // 1) MÉTODO OFICIAL DE LA PRÁCTICA (Para Angular con Base64)
        [HttpPost]
        public async Task<ActionResult> InsertarImagen([FromBody] FileModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.FileContent))
            {
                return BadRequest("No se proporcionó ninguna imagen u ocurrió un error");
            }

            // Convertir de base64 a byte[]
            byte[] imagenBytes = Convert.FromBase64String(model.FileContent);
            
            // Guardar archivo
            string nombreArchivo = await this.helperFoto.GuardarArchivoByteAsync(imagenBytes, model.FileName, "Imagenes");

            string baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return Ok(new
            {
                mensaje = "Imagen subida correctamente desde Angular",
                archivoGuardado = nombreArchivo,
                url = $"{baseUrl}/Imagenes/{nombreArchivo}"
            });
        }

        // 2) MÉTODO V2 EXCLUSIVO PARA PROBAR TÚ MANUALMENTE EN SCALAR (Multipart File)
        [HttpPost("v2")]
        public async Task<ActionResult> InsertarImagenScalar([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se proporcionó ninguna imagen");
            }

            // Usamos el método del Helper para convertir de IFormFile a byte[]
            byte[] imagenBytes = await this.helperFoto.ConvertirImagenABytesAsync(file);
            
            // Guardar archivo
            string nombreArchivo = await this.helperFoto.GuardarArchivoByteAsync(imagenBytes, file.FileName, "Imagenes");

            string baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return Ok(new
            {
                mensaje = "Imagen subida correctamente (Modo Test Scalar)",
                archivoGuardado = nombreArchivo,
                url = $"{baseUrl}/Imagenes/{nombreArchivo}"
            });
        }
    }
}
