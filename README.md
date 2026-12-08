# FloriApp — Gestión de Empaque de Rosas

Aplicación móvil multiplataforma desarrollada con **.NET MAUI (.NET 11)**, **C#**, **XAML** y **SQLite** para gestionar el empaque de rosas en una finca florícola, **100% sin conexión a internet**.



## Estructura del proyecto

```text
FloriApp/
├── FloriApp.slnx
├── .gitignore
├── README.md
└── FloriApp/
    ├── Models/
    │   ├── Variedad.cs
    │   ├── Caja.cs
    │   ├── Bonche.cs
    │   └── Dtos.cs
    ├── Data/
    │   └── FloriAppDatabase.cs
    ├── Views/
    │   ├── CajasListPage.xaml(.cs)
    │   ├── CajaRegistroPage.xaml(.cs)
    │   ├── CajaDetallePage.xaml(.cs)
    │   ├── BoncheFormPage.xaml(.cs)
    │   └── ReporteRechazosPage.xaml(.cs)
    ├── Resources/
    │   └── Styles/
    │       ├── Colors.xaml
    │       └── Styles.xaml
    ├── App.xaml(.cs)
    └── MauiProgram.cs

