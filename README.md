# Constructora Web App

Aplicación web para gestión de proyectos de construcción, ventas y administración. Este es un proyecto académico de portafolio y **no está diseñado para producción**.

## Tecnologías Utilizadas
- **Framework:** ASP.NET MVC 5
- **Runtime:** .NET Framework 4.7.2
- **ORM:** Entity Framework 6 (Database First)
- **Base de Datos:** SQL Server
- **Frontend:** HTML, CSS, JavaScript, TailwindCSS (vía CDN o local), Chart.js para gráficos

## Módulos Funcionales
- **Autenticación:** Login para administradores y clientes.
- **Dashboard:** Gráficos y estadísticas principales.
- **Gestión de Inventario:** Productos, Categorías, Marcas y Unidades de Medida.
- **Contactos:** Clientes y Proveedores.
- **Ventas:** Registro de ventas y detalles de venta.

## Requisitos Previos
- Visual Studio 2019 o 2022 (con carga de trabajo ASP.NET y desarrollo web)
- SQL Server (ej. SQL Server Express)
- .NET Framework 4.7.2 SDK

## Pasos de Configuración Local

1. **Clonar el repositorio:**
   ```bash
   git clone <url-del-repositorio>
   ```

2. **Base de Datos:**
   El proyecto utiliza **Entity Framework Database First**. 
   Necesitas tener la base de datos `dbconstructora` en tu SQL Server. 
   *(Nota: Actualmente no se incluye un script SQL de inicialización. Debes restaurar o crear la base de datos con el esquema correspondiente según el modelo EDMX)*.

3. **Configurar la conexión:**
   Copia el archivo de ejemplo de configuración y renómbralo:
   ```bash
   cp Web.config.example Web.config
   ```
   Edita el archivo `Web.config` y ajusta el `connectionString` de `dbconstructoraEntities` para que apunte a tu instancia local de SQL Server. Por defecto apunta a `.\SQLEXPRESS`.

4. **Restaurar Paquetes NuGet:**
   Abre la solución `constructora.sln` en Visual Studio y restaura los paquetes NuGet.

5. **Ejecutar:**
   Inicia el proyecto (F5 o Ctrl+F5) en Visual Studio.

## Credenciales de Demostración
Al ser un proyecto académico, puedes utilizar estas credenciales (si existen en tu base de datos) o crear unas nuevas directamente en SQL Server para probar el sistema:

**Administrador:**
- Email: admin@demo.com (ejemplo)
- Password: password123 (ejemplo)

**Nota:** Verifica los datos exactos en tu base de datos local. Las contraseñas se almacenan en texto plano en este proyecto con fines puramente académicos.

## Limitaciones Conocidas
- **NO ES UN ENTORNO DE PRODUCCIÓN:** Faltan medidas de seguridad estándar (ej. hash de contraseñas, validaciones exhaustivas, protección avanzada contra CSRF/XSS).
- Depende de una base de datos existente con datos poblados para funcionar correctamente.
- Las imágenes subidas se guardan en la carpeta local `uploads/`.
