# change-resolution

Pequeña aplicación de consola en C# que cambia la resolución de un monitor en la configuración de **Hyprland** (Omarchy) de forma interactiva.

El programa modifica el archivo `~/.config/hypr/monitors.lua`: restaura su contenido original desde `original.txt` y añade una línea `hl.monitor({ ... })` con el monitor y la resolución elegidos.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Linux con Hyprland / Omarchy y el archivo `~/.config/hypr/monitors.lua` presente
- El archivo `original.txt` junto al ejecutable (contiene la configuración base de monitores)

## Uso

Desde la carpeta del proyecto:

```bash
dotnet run
```

O compila y ejecuta el binario:

```bash
dotnet build
dotnet bin/Debug/net10.0/change-resolution.dll
```

El programa pregunta por dos datos:

1. **Monitor a modificar**
   - `0` → `HDMI-A-1`
   - `1` → `HDMI-A-3`
2. **Resolución**, con el formato `<ancho>x<alto>@<frecuencia>`, por ejemplo `800x600@100`.

Ejemplo de línea añadida a `monitors.lua`:

```lua
hl.monitor({ output = "HDMI-A-1", mode = "800x600@100", position = "auto", scale = 1 })
```

Si el archivo `~/.config/hypr/monitors.lua` no existe, el programa termina sin hacer cambios.

## Cómo funciona

- `Program.cs` contiene toda la lógica: valida la entrada, lee la configuración original desde `original.txt`, la escribe de vuelta en `monitors.lua` y añade la nueva configuración del monitor.
- `original.txt` es la plantilla con la configuración por defecto que se usa para "limpiar" el archivo antes de aplicar el cambio.
- `change-resolution.csproj` define un ejecutable (`net10.0`, con `ImplicitUsings` y `Nullable` activados).

> Para conocer los monitores y resoluciones disponibles en tu sistema, puedes usar `hyprctl monitors all`.

## Licencia

Este proyecto se creó con fines de aprendizaje.
