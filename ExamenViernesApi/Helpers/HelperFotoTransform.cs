namespace ExamenViernesApi.Helpers
{
    public class HelperFotoTransform
    {
        private IWebHostEnvironment hostEnvironment;

        public HelperFotoTransform(IWebHostEnvironment hostEnvironment)
        {
            this.hostEnvironment = hostEnvironment;
        }

        // 1. Método original: Convierte IFormFile a byte[]
        public async Task<byte[]> ConvertirImagenABytesAsync(IFormFile imagen)
        {
            if (imagen == null || imagen.Length == 0) return null;

            using (MemoryStream memoryStream = new MemoryStream())
            {
                await imagen.CopyToAsync(memoryStream);
                return memoryStream.ToArray();
            }
        }

        // 2. NUEVO MÉTODO: Guarda el byte[] en un archivo físico y devuelve el nombre
        public async Task<string> GuardarArchivoByteAsync(byte[] datosImagen, string nombreOriginal, string carpeta)
        {
            if (datosImagen == null)
            {
                return null;
            }

            // Mantenemos el nombre original, eliminando la generación del GUID
            string nombreArchivo = nombreOriginal;

            // Construimos la ruta hacia la carpeta (ej. imagenes en la raíz del proyecto)
            string path = Path.Combine(this.hostEnvironment.ContentRootPath, carpeta, nombreArchivo);

            // Escribimos el arreglo de bytes directamente en un archivo físico
            await System.IO.File.WriteAllBytesAsync(path, datosImagen);

            // Retornamos el nombre para guardarlo o devolverlo
            return nombreArchivo;
        }
    }
}



