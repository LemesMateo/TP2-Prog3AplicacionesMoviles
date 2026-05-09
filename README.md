# TP2 Blazor WebAssembly - Programación III: Aplicaciones Moviles

Este proyecto es una aplicación web moderna desarrollada con **Blazor WebAssembly (WASM)** y **.NET 9.0**. Implementa componentes reutilizables, gestión de modelos de datos y lógica de validación del lado del cliente.

##  Tecnologías
- **Framework:** .NET 9.0 (Standalone WASM)
- **UI:** Bootstrap 5 (Custom Modern Palette)
- **Lenguaje:** C# / Razor

##  Pantallas Principales

1. **Home (`/`)**: 
   - Sección interactiva "Hero" de bienvenida.
   - Implementación de componentes reutilizables `<Saludo>` instanciados 4 veces con parámetros únicos.

2. **Lista de Personas (`/lista-personas`)**:
   - Visualización de datos dinámicos mediante una tabla responsive.
   - Uso de modelos de datos (Clase `Persona`).
   - Gestión del ciclo de vida del componente (`OnInitialized`).

3. **Iniciar Sesión (`/login`)**:
   - Formulario de control de acceso con validación lógica.
   - Feedback visual mediante alertas de Bootstrap.
   - Redirección automática tras éxito y gestión de estado de sesión (Servicio Scoped).

##  Diseño UI
La aplicación utiliza una paleta de colores moderna:
- `Prussian Blue (#0A2342)` para estructura.
- `Seagrass (#2CA58D)` para acciones.
- Diseño **Mobile-first** con navegación adaptativa.

---
*Proyecto académico desarrollado para Programación III: Aplicaciones Moviles.*
