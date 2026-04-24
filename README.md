# Sistema de Gestión de Librería - Libreria_AMN

¡Hola! He desarrollado este sistema de administración de librería siguiendo tus requerimientos. A continuación, te explico qué hice y cómo funciona.

## 🚀 Lo que se implementó

### 1. Estructura de Datos (CRUD Completo)
He implementado los tres módulos principales solicitados utilizando **Entity Framework Core**:
- **Usuarios**: Registro de socios de la librería con validaciones de email y datos personales.
- **Libros**: Gestión del catálogo (ISBN, Autor, Stock, etc.).
- **Préstamos**: Lógica para vincular un usuario con un libro, estableciendo fechas de salida y vencimiento.

### 2. Base de Datos
La base de datos se llama `Libreria_AMN`. 
- Se configuró para usar **MySQL**. 
- La creación de las tablas se realiza mediante **Migrations** de EF Core.
- El archivo `appsettings.json` contiene la cadena de conexión.

### 3. Interfaz de Usuario (Premium UI)
Para que el sistema se vea profesional y moderno, apliqué un diseño de **Aesthetics de Alto Nivel**:
- **Glassmorphism**: Paneles con efectos de transparencia y desenfoque (blur).
- **Dark Mode**: Un esquema de colores oscuro elegante (`#0f172a`).
- **Navegación Intuitiva**: Sidebar lateral fija para cambiar entre módulos sin perder el contexto.
- **Responsivo**: Tablas y formularios que se adaptan a la pantalla.
- **Micro-animaciones**: Transiciones suaves al cargar cada vista.

## 🛠️ Cómo se hizo (Aspectos Técnicos)

- **Backend**: C# con ASP.NET Core 9.0 MVC.
- **ORM**: Entity Framework Core con el proveedor `Pomelo.EntityFrameworkCore.MySql`.
- **Frontend**: HTML5 Semántico, CSS3 Personalizado (Vanilla CSS) y FontAwesome para la iconografía.
- **Configuración**: Se agregaron los paquetes de EF Core mediante la terminal y se configuró el `LibraryContext` en `Program.cs`.

## 📖 Instrucciones para Ejecutar

### Requisitos:
- Tener un servidor **MySQL** (como XAMPP, WAMP o Docker) corriendo localmente.
- El usuario configurado por defecto es `root` sin contraseña. Si tienes una contraseña, cámbiala en `appsettings.json`.

### Pasos:
1. Abre una terminal en la carpeta del proyecto.
2. Ejecuta las migraciones para crear la base de datos:
   ```bash
   dotnet ef database update
   ```
3. Inicia la aplicación:
   ```bash
   dotnet run
   ```

## ✨ Conclusión
Este proyecto no solo cumple con la lógica de negocio (CRUD), sino que ofrece una experiencia de usuario (UX) superior, facilitando el trabajo del administrador con formularios claros y tablas bien presentadas.

¡Espero que este sistema te sea de gran utilidad!
