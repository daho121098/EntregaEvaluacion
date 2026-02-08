Instrucciones para correr el proyecto

**************************************************************************************
1. Requisitos
**************************************************************************************
.NET SDK 8

SQL Server Express 2019

Visual Studio 2022

--------------------------------------------------------------------------------------

**************************************************************************************
2. Base de datos
**************************************************************************************
Ejecutar el script:

ProyectoTickets.sql ubicado dentro de la carpeta recursos.

Esto crea:

-Tablas

-Catálogos

-Índices

-Usuarios de prueba


Usuarios demo:

Correo: juan@sindominio.com 
Password: 12345	
Rol: user

Correo: ana@sindominio.com
Password: 12345
Rol: agent

Password: Correo: admin@sindominio.com
12345
Rol: admin
--------------------------------------------------------------------------------------

**************************************************************************************
3. Configuración
**************************************************************************************
En appsettings.json se deberá cambiar la cadena de conexión por la base de datos que este utilizando:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ProyectoTickets;User Id=sa;Password=12345;TrustServerCertificate=True;"
}


Y JWT deberá cambiarse la clave:

"Jwt": {
  "Key": "clave-prueba",
  "Issuer": "Servicios.API",
  "Audience": "Servicios.API",
  "ExpireMinutes": 60
}
--------------------------------------------------------------------------------------

**************************************************************************************
4. Ejecutar
**************************************************************************************

Desde la carpeta del proyecto:

dotnet run


Swagger disponible en:

https://localhost:xxxx/swagger


CONSIDERACIONES

Se piensa la API como un servicio de uso interno.

Los usuarios y roles se cargan inicialmente con el script SQL.

Las contraseñas están en texto plano solo para pruebas.

La clave JWT se almacena en appsettings.json solo para efectos de pruebas.
--------------------------------------------------------------------------------------

**************************************************************************************
Autor: Denilson Antonio Hi Ordoñez
**************************************************************************************

