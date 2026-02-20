# MenuRestaurante

Aplicación móvil multiplataforma del **Restaurante Doña Olga**, desarrollada con **.NET MAUI** (.NET 9). Muestra el menú (platos y bebidas) y permite enviar pedidos por WhatsApp.

## Características

- **Inicio**: Pantalla de bienvenida con logo, nombre del restaurante y acceso rápido a Platos y Bebidas.
- **Platos fuertes**: Lista de platos con nombre y precio (RD$). Al seleccionar un plato se abre WhatsApp con un mensaje prellenado para realizar el pedido.
- **Bebidas**: Sección de bebidas (en desarrollo).
- **Navegación**: Menú lateral (Shell) con Inicio, Bebidas y Platos Fuertes.
- **Diseño**: Paleta naranja/azul, tarjetas con sombra y estilos reutilizables.

## Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Para **Windows**: Windows 10 SDK (10.0.17763.0 o superior)
- Para **Android**: API 21+
- Para **iOS/macOS**: iOS 15+ / Mac Catalyst 15+

## Estructura del proyecto

```
MenuRestaurante/
├── MenuRestaurante.sln
└── MenuRestaurante/
    ├── MenuRestaurante.csproj
    ├── App.xaml / AppShell.xaml
    ├── Models/
    │   └── Producto.cs          # Nombre, Precio
    ├── Views/
    │   ├── HomePage.xaml        # Inicio - Doña Olga
    │   ├── PlatosPage.xaml      # Lista de platos + WhatsApp
    │   └── BebidasPage.xaml     # Bebidas
    └── Resources/
        ├── Styles/
        │   ├── Colors.xaml
        │   └── Styles.xaml
        ├── Images/
        └── Fonts/
```

## Cómo ejecutar

1. Clonar el repositorio y abrir la carpeta del proyecto.
2. Restaurar dependencias y compilar:

   ```bash
   dotnet restore
   dotnet build
   ```

3. Ejecutar según plataforma:

   - **Windows**: `dotnet run -f net9.0-windows10.0.19041.0`
   - **Android**: Conectar dispositivo o emulador y ejecutar el proyecto desde Visual Studio o:
     `dotnet build -t:Run -f net9.0-android`
   - **iOS/macOS**: Abrir la solución en Visual Studio para Mac o en Windows con el workload correspondiente.

## Plataformas soportadas

| Plataforma   | Framework                    |
|-------------|------------------------------|
| Windows     | net9.0-windows10.0.19041.0   |
| Android     | net9.0-android               |
| iOS         | net9.0-ios                   |
| Mac Catalyst| net9.0-maccatalyst           |

## Tecnologías

- **.NET MAUI** (Multi-platform App UI)
- **C#** con XAML
- **Shell** para navegación y menú lateral
- **CollectionView** para listas de platos
- Integración con **WhatsApp** para pedidos (Launcher)

## Licencia

Proyecto académico / uso interno. Reservados todos los derechos.
