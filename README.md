# FloriApp — Gestión de Empaque de Rosas

Aplicación móvil multiplataforma desarrollada con **.NET MAUI (.NET 11)**, **C#**, **XAML** y **SQLite** para gestionar el empaque de rosas en una finca florícola, **100% sin conexión a internet**.

## Funcionalidades principales

- **Operación offline con SQLite (`sqlite-net-pcl`)**: Base de datos local (`floriapp.db3`) con relación maestro-detalle entre `Variedad`, `Caja` y `Bonche`.
- **Variedades de ejemplo precargadas**: *Freedom*, *Explorer*, *Mondial*, *Playa Blanca*, *Pink Floyd*, *Vendela*, *Brighton* y *Kahala*, cada una con su color y rango válido de longitud.
- **Reglas de negocio validadas**:
  - **Capacidad por tipo de caja**: `QB` admite máximo **4 bonches** válidos y `HB` admite máximo **8 bonches** válidos. Los bonches rechazados **no cuentan** para la capacidad.
  - **Validación de longitud**: La longitud en cm debe estar dentro del rango `[LongitudMinCm, LongitudMaxCm]` de la variedad seleccionada.
  - **Cálculo automático de tallos**: Cada bonche tiene **25 tallos**, excepto los de **80 cm o más**, que tienen **20 tallos**.
  - **Contadores en tiempo real**: Visualización inmediata de bonches válidos, total de tallos y variedades distintas por caja.
  - **Bloqueo de cajas cerradas**: No se permite editar cajas ni agregar/editar/eliminar bonches cuando la caja está en estado `Cerrada`.
  - **Reapertura con motivo obligatorio**: Para reabrir una caja cerrada se exige ingresar un motivo.
  - **Validación al cerrar**: No se permite cerrar una caja vacía o que únicamente contenga bonches rechazados.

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
```

## Cómo ejecutar en Visual Studio (Android)

1. Abre `FloriApp.slnx` en **Visual Studio 2022 / 2026** con la carga de trabajo **.NET Multi-platform App UI development (MAUI)** instalada.
2. Selecciona como proyecto de inicio `FloriApp` y como destino un **Emulador Android** o un **dispositivo Android físico** con depuración USB habilitada.
3. Presiona **F5** (o el botón **Ejecutar**) para compilar e instalar la aplicación.
