# WebApp
## Pasos para correr el proyecto

1. **.NET 8 o superior**  
   Asegúrate de tener instalado el SDK de .NET 8 o una versión más reciente.

2. **Clonar el repositorio**  
   Usa el siguiente comando en tu terminal:
   ```bash
   git clone url
   ```

3. **Ejecutar `dotnet restore`**  
   Esto descargará todas las dependencias del proyecto:
   ```bash
   dotnet restore
   ```

4. **Configurar el servidor y puerto de la base de datos**  
   Modifica el archivo `appsettings.json` con los valores correctos para tu entorno local (ej. `localhost`, puerto, usuario, contraseña).

5. **Ejecutar el proyecto**  
   Inicia la aplicación con:
   ```bash
   dotnet run
   ```
