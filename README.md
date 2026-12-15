# Enigma Systems — Control de Ventas e Inventario

Sistema web de gestión de ventas, clientes e inventario desarrollado con **ASP.NET MVC 5 (C#)** y **SQL Server**, estructurado con procedimientos almacenados para las operaciones CRUD y el registro transaccional de ventas.

## Tecnologías utilizadas

* **Backend:** C#, ASP.NET MVC 5 (.NET Framework 4.7.2), ADO.NET
* **Base de datos:** SQL Server (T-SQL, Procedimientos Almacenados)
* **Frontend:** Razor Views (`.cshtml`), Bootstrap 3, jQuery, HTML5, CSS3
* **Entorno:** Visual Studio, IIS Express, SQL Server Management Studio (SSMS)

## Módulos principales

* **Autenticación:** Inicio de sesión validado por rol y estado de usuario (`usp_LoginUsuario`).
* **Seguridad:** Mantenimiento de **Roles** y **Usuarios**.
* **Catálogo e inventario:** Registro, edición y control de stock de **Categorías** y **Productos**.
* **Clientes:** Gestión de datos y documentos de identidad de clientes.
* **Ventas y consultas:** Registro de ventas con cálculo de total y vuelto, generación de documento de venta y consulta histórica.

## Estructura del proyecto

```text
├── database/
│   └── BaseDeDatosEnigmaSystemsDef.sql   # Esquema, tablas, procedimientos almacenados y usuario demo
├── ventaWeb/
│   ├── Controllers/                      # Controladores MVC
│   ├── Models/                           # Entidades del dominio
│   ├── Views/                            # Vistas Razor por módulo
│   └── Web.config                        # Cadena de conexión a SQL Server
├── .gitignore
└── ventaWeb.sln
```

## Requisitos previos

* Visual Studio (con carga de trabajo *Desarrollo de ASP.NET y web* y soporte para .NET Framework 4.7.2)
* SQL Server 2019 / 2022 Express (o superior)
* SQL Server Management Studio (SSMS)

## Instalación y ejecución local

1. **Crear la base de datos:**
   * Abre `database/BaseDeDatosEnigmaSystemsDef.sql` en SSMS y ejecútalo completo.
   * Esto creará la base de datos `EFSRT_v2`, sus 7 tablas, los procedimientos almacenados y los datos iniciales de acceso.

2. **Configurar la cadena de conexión:**
   * Abre `ventaWeb.sln` en Visual Studio.
   * Revisa `ventaWeb/Web.config` y ajusta el parámetro `server` si tu instancia local es distinta a `localhost\SQLEXPRESS`:

   ```xml
   <add name="cadena" connectionString="server=localhost\SQLEXPRESS; database=EFSRT_v2; integrated security=true;" />
   ```

3. **Restaurar paquetes, recompilar y ejecutar:**
   * Haz clic derecho en la solución `ventaWeb` y selecciona **Restaurar paquetes NuGet**.
   * Ve al menú **Compilar > Recompilar solución** y luego ejecuta con **IIS Express** (`F5`).
   * *Nota:* Si al ejecutar aparece un error indicando que falta `bin\roslyn\csc.exe`, cierra y vuelve a abrir Visual Studio, ejecuta **Compilar > Recompilar solución** nuevamente y vuelve a iniciar con `F5`.

## Credenciales de prueba

* **Correo:** `admin@enigmasystems.com`
* **Contraseña:** `123456`
