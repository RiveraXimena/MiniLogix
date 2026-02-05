\# MiniLogix



\## Descripción

MiniLogix es un proyecto desarrollado con \*\*C# y ASP.NET Core\*\*, que muestra el uso de la

arquitectura \*\*MVC\*\*, \*\*repositories\*\*, \*\*controllers\*\* y manejo de datos.



Es una aplicación web que permite crear referencias y relacionarlas con una empresa

registrada en un catálogo. El proyecto es simple pero funcional.



El repositorio está preparado para revisión de código y demostración de la lógica de negocio.

Se incluye un \*\*script SQL de ejemplo\*\* para facilitar las pruebas, aunque el proyecto

también puede revisarse sin ejecutar la base de datos.



---



\## Requisitos

\- Visual Studio 2022 o superior

\- .NET 6 o superior

\- MySQL

\- Git (opcional)



---



\## Cómo ejecutar el proyecto

1\. Clonar el repositorio o descargarlo como ZIP.

2\. Abrir el archivo `MiniLogix.csproj` en Visual Studio.

3\. Restaurar los paquetes NuGet automáticamente.

4\. Configurar la cadena de conexión en `appsettings.Development.json`.

5\. Ejecutar el proyecto.



---



\## Base de datos

El proyecto incluye un archivo `ScriptSQL.sql`, el cual permite crear la base de datos de

ejemplo con sus tablas y procedimientos almacenados.



\*\*Pasos:\*\*

1\. Abrir MySQL Workbench.

2\. Ejecutar el archivo `ScriptSQL.sql`.

3\. Se creará la base de datos `minilogix`, tablas y procedimientos almacenados.

4\. Actualizar la cadena de conexión si es necesario.



---



\## Autor

Ximena Rivera



