# InventarioWebApp

Este proyecto es una aplicación web ASP.NET Core con Razor Pages para gestionar un inventario.

## Estructura del Proyecto

- **Components**: Contiene los componentes Razor de la aplicación.
  - `Pages`: Páginas Razor para la aplicación.
    - `Home.razor`: Página principal.
    - `Weather.razor`: Página de ejemplo para pronósticos del tiempo.

- **Models**: Contiene los modelos de datos.
  - `Producto.cs`: Modelo de producto.

- **wwwroot**: Contiene los recursos estáticos.
  - `css`: Hojas de estilo.
  - `js`: Scripts de JavaScript.
  - `lib`: Librerías de terceros (Bootstrap, etc.).

- **Program.cs**: Punto de entrada de la aplicación.
- **InventarioWebApp.csproj**: Archivo de proyecto.
- **InventarioWebApp.sln**: Archivo de solución.

## Configuración

1. **Ejecutar la Aplicación**:

   ```bash
   dotnet run
   ```

## Uso

- **Páginas Razor**: La aplicación utiliza Razor Pages para gestionar las vistas y la lógica de la aplicación.
- **Componentes**: Los componentes Razor permiten reutilizar código y lógica en diferentes partes de la aplicación.

## Dependencias

- No hay dependencias adicionales configuradas en este proyecto.

## Notas

- Este proyecto está configurado para usar .NET 9.0.
- Asegúrate de tener el SDK de .NET 9.0 instalado.

## Contribuciones

Si deseas contribuir a este proyecto, por favor sigue estos pasos:

1. Haz un fork del repositorio.
2. Crea una nueva rama (`git checkout -b feature/nueva-funcionalidad`).
3. Realiza tus cambios y haz commit (`git commit -am 'Añade nueva funcionalidad'`).
4. Haz push a la rama (`git push origin feature/nueva-funcionalidad`).
5. Abre un Pull Request.

## Licencia

Este proyecto está bajo la licencia MIT. Consulta el archivo LICENSE para más detalles.
