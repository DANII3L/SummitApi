# SummitApi

Este proyecto es una API REST desarrollada en .NET 9 llamada **SummitApi**, donde el módulo principal es **User.Api**. 
Permite la gestión de usuarios en memoria y dando los siguientes endpoints:

## Endpoints principales

- **GET /api/User/GetUsers?username={username}**  
  Devuelve el usuario o los usuarios registrados.

- **POST /api/User/SaveUser**  
  Guarda un usuario en la base de datos en memoria.  
  Recibe un objeto `User` en el cuerpo de la petición.

- **POST /api/User/ValidateUser**  
  Valida usuario y contraseña.  
  Recibe un objeto con `Username` y `Password`.  
  Devuelve 200 si es correcto, 403 si la contraseña es incorrecta, 404 si el usuario no existe.

- **POST /api/User/GenerateUser**  
  Genera un usuario aleatorio usando la API [randomuser.me](https://randomuser.me/api/) y lo guarda en memoria.

## Características técnicas

- Base de datos en memoria (`MemoryDatabase`), inicializada al arrancar la API.
- Hash seguro de contraseñas.

## Notas

- Los usuarios se almacenan solo en memoria, por lo que se pierden al reiniciar la API.
- El proyecto está preparado para pruebas rápidas.