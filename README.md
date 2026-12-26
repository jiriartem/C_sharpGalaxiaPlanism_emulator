# Galaxiaplanism · Emulador en C#

¿Cómo cambia la silueta de una galaxia fija al mover el observador? La aplicación muestra las mismas 4.500 estrellas desde la cámara, en planta (XY) y de perfil (XZ). El punto verde señala al observador y el dorado marca el centro.

Antes de ampliar o portar el modelo, consulta el [borrador de fundamentos y objetivos](FOUNDATIONS.md). La [especificación de la escena celeste de referencia](FIRST_SCENE.md) fija la época inicial y el alcance del primer mapa.

## Primer prototipo web

La [carta celeste estática](web/index.html) dibuja estrellas guía de Osa Mayor, Osa Menor y Orión, además de la elipse de catálogo de Andrómeda. Los datos con sus fuentes están en [reference-objects.json](web/data/reference-objects.json). La escena está fijada al 20 de mayo de 2026, 00:00 UTC; las estrellas usan posiciones de catálogo J2000 sin propagación a esa fecha. Aún no incluye Sol, Luna ni planetas.

Para verla localmente, sirve la carpeta del repositorio con cualquier servidor estático y abre `/web/`.

## Ejecución del emulador C#

En Windows con el SDK de .NET 8 o compatible y el entorno de escritorio de .NET 8, abre Galaxiaplanism.csproj en Visual Studio o ejecuta desde la carpeta del proyecto:

```powershell
dotnet run
```

## Experimento

1. Observa el disco fijo mientras la cámara recorre una órbita ondulada. Cuando el punto verde cruza el plano del disco, la espiral se ve de canto.
2. Pulsa **O** para detener la cámara y **G** para girar el disco. Compara el perfil con la vista aparente.
3. Pulsa **O** de nuevo para combinar ambos movimientos. Usa **↑ / ↓** para ajustar la amplitud vertical, **+ / −** para el zoom y **R** para reiniciar.

## Geometría

La cámara apunta al origen desde (15 cos t, 15 sin t, 3 + h sin 3t). Cada estrella se expresa en los ejes de la cámara y sus coordenadas horizontales y verticales se dividen por la profundidad. El zoom modifica la escala de la imagen. La semilla fija permite repetir el experimento.

El modelo usa unidades arbitrarias, tres brazos y rotación rígida. Ilustra perspectiva geométrica. No calcula gravedad, propagación de la luz ni distancias astronómicas reales.

## Comprobación

`dotnet run -- --test` verifica la orientación de la cámara en 360 posiciones y dibuja un fotograma en memoria. Termina con código 0 si todas las comprobaciones pasan.
