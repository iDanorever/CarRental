# CarRental  (API .NET + MySQL + Next.js)

<img src="https://github.com/iDanorever/CarRental/blob/31006a8997c02ac2991e7e5b4c669d35b5871cbd/Captura%20de%20pantalla%202026-11-30%20203403.png" alt="Descripción de la imagen" width="500">
<img src="https://github.com/iDanorever/CarRental/blob/31006a8997c02ac2991e7e5b4c669d35b5871cbd/Captura%20de%20pantalla%202026-11-30%20203426.png" alt="Descripción de la imagen" width="500">

<p align="center">
  <img src="https://github.com/iDanorever/CarRental/blob/ca2c714ae57fa4af36eda16d12b40a69b36c3e41/Captura%20de%20pantalla%202026-11-30%20203235.png" width="45%" alt="Login" />
</p>

<p align="center">
  <img src="https://github.com/iDanorever/CarRental/blob/ca2c714ae57fa4af36eda16d12b40a69b36c3e41/Captura%20de%20pantalla%202026-11-30%20203257.png" width="45%" alt="Olvido_Contraseña" />
  <img src="https://github.com/iDanorever/CarRental/blob/31006a8997c02ac2991e7e5b4c669d35b5871cbd/Captura%20de%20pantalla%202026-11-30%20203336.png" width="45%" alt="Registrar_Usuario" />
</p>

<p align="center">
  <img src="https://github.com/iDanorever/CarRental/blob/31006a8997c02ac2991e7e5b4c669d35b5871cbd/Captura%20de%20pantalla%202026-11-30%20203403.png" width="45%" alt="Gestion_Vehiculos" />
  <img src="https://github.com/iDanorever/CarRental/blob/31006a8997c02ac2991e7e5b4c669d35b5871cbd/Captura%20de%20pantalla%202026-11-30%20203426.png" width="45%" alt="Alquier_Autos" />
</p>

Proyecto de alquiler de vehículos desarrollado con una API REST en **.NET** (sin Entity Framework, usando `MySqlConnector` directamente sobre **MySQL** en XAMPP) y un frontend en **Next.js** con **shadcn/ui** (`login-03` y `table`).

## Arquitectura del proyecto

```text
CarRentalFullStack/
├── CarRental.Api/     # Backend .NET Web API (puerto http://localhost:5152)
└── car-rental-web/    # Frontend Next.js + shadcn/ui (puerto http://localhost:3000)
```
- Flujo de la aplicación: Al ingresar a ```http://localhost:3000/```, se muestra la vista de inicio de sesión. Al validar credenciales contra ```/api/auth/login```, redirige a ```/vehicles```, donde se consulta ```/api/cars``` y se muestran los vehículos en una tabla.
- Regla implementada en CarsController: Valida que el vehículo no supere los 5 años de antigüedad al momento de crearlo.

## Requisitos previos
- XAMPP con MySQL activo (en este entorno MySQL corre en el puerto ```3307``` y phpMyAdmin en ```http://localhost:8080/phpmyadmin/)```.
- .NET SDK instalado.
- Node.js y ```npm``` instalados.

## 1. Configurar la base de datos en MySQL
Abre phpMyAdmin en ```http://localhost:8080/phpmyadmin/```, entra a la pestaña SQL y ejecuta el siguiente script para crear ```car_rental_db```, las tablas y los datos iniciales:

SQL:
```
CREATE DATABASE IF NOT EXISTS car_rental_db
CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE car_rental_db;

CREATE TABLE Cars (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Brand VARCHAR(100) NOT NULL,
    Model VARCHAR(100) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    Year INT NOT NULL
);

CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL
);

CREATE TABLE Rentals (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    CarId INT NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    CONSTRAINT FK_Rentals_Users FOREIGN KEY (UserId) REFERENCES Users(Id),
    CONSTRAINT FK_Rentals_Cars FOREIGN KEY (CarId) REFERENCES Cars(Id)
);

INSERT INTO Users (Username, Email, Password) VALUES
('Alice', 'alice@test.com', '123456'),
('Bob', 'bob@test.com', '123456');

INSERT INTO Cars (Brand, Model, Price, Year) VALUES
('BMW', 'M3', 85.00, 2024),
('Mercedes-Benz', 'C300', 75.00, 2023),
('Toyota', 'Corolla', 45.00, 2025);
```

## 2. Ejecutar el backend (CarRental.Api)
Revisa que ```appsettings.json``` tenga la cadena de conexión apuntando a tu servidor y puerto de MySQL (```3307```):

JSON:
```
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3307;Database=car_rental_db;User=root;Password=;"
  }
}
```
Abre una terminal en ```CarRental.Api``` y ejecuta:

PowerShell:
```
dotnet restore
dotnet run
```
La API quedará escuchando en ```http://localhost:5152``` (puedes verificar ```http://localhost:5152/api/cars```).

## 3. Ejecutar el frontend (car-rental-web)
Abre otra terminal en ```car-rental-web```, instala dependencias y levanta el servidor de desarrollo:

PowerShell:
```
npm install
npm run dev
```
Abre ```http://localhost:3000``` en tu navegador.

Inicia sesión y verifica la redirección a ```http://localhost:3000/vehicles``` con la tabla de vehículos cargada desde la API.

## 4. Ver Contenido del Proyecto (Back & Front)
una vez iniciado los 2 backend como fronted, iniciar con el login, puedes registrar como nuevo usuario pero tambien iniciar y ver el contenido:
```
alice@test.com          |   bob@test.com

contraseña: 123456      |   123456
```
