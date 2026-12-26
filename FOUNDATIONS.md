# Fundamentos y objetivos del emulador web

**Estado:** borrador de alcance 0.1. Define una primera etapa; no inicia todavía la migración.

## Propósito

Crear una versión web, reproducible y comprensible del emulador de perspectiva que ya existe en C#. El proyecto sirve para explorar cómo cambia una representación visual cuando cambia la posición del observador, y para poder inspeccionar los supuestos, los parámetros y las transformaciones que producen cada imagen.

El resultado debe permitir repetir el mismo estado y distinguir con claridad entre el modelo geométrico, su representación visual y cualquier interpretación que se quiera proponer.

## Primera unidad de trabajo

La versión inicial se limita al emulador que acompaña a este repositorio:

- Disco sintético de 4.500 estrellas generado con semilla fija.
- Observador en una órbita ondulada: `(15 cos t, 15 sin t, 3 + h sin 3t)`.
- Tres representaciones coordinadas: cielo aparente, planta XY y perfil XZ.
- Movimiento del observador y giro del disco como controles separados.
- Controles equivalentes para amplitud, zoom y reinicio.

La geometría, los parámetros, la semilla y el significado de cada vista deben quedar documentados. Si la implementación web cambia una convención del C#, el cambio se registra y se explica.

## Qué queremos conseguir

1. **Repetibilidad.** Una semilla y unos parámetros determinados producen las mismas estrellas y posiciones.
2. **Correspondencia verificable.** Las transformaciones de cámara y proyección web se pueden contrastar con las ecuaciones y comprobaciones del programa C#.
3. **Separación clara.** El estado y la geometría no dependen del dibujo ni de los controles de la página.
4. **Lectura simultánea.** Las vistas aparente, XY y XZ representan el mismo estado de la simulación.
5. **Uso accesible.** Los controles tienen etiquetas y valores visibles, funcionan con teclado y se adaptan a pantallas pequeñas.
6. **Publicación sencilla.** La primera versión funciona como sitio estático, sin servidor ni ejecución de .NET en el navegador.
7. **Procedencia explícita.** Se conserva el vínculo al código C# de referencia, junto con diferencias y cambios introducidos durante la adaptación.

## Alcance científico y límites

Este emulador usa unidades arbitrarias, tres brazos y una rotación rígida. Ilustra perspectiva geométrica. No calcula gravedad, propagación de la luz ni distancias astronómicas reales, y no es una simulación validada de una galaxia.

Las imágenes generadas muestran las consecuencias del modelo implementado; por sí solas no prueban que ese modelo describa un objeto astronómico. Toda hipótesis añadida después debe presentarse separada de los datos sintéticos, indicar sus condiciones y permitir comparar casos favorables y desfavorables.

## Propuesta técnica inicial

- HTML, CSS y JavaScript en módulos pequeños.
- Canvas 2D para las estrellas animadas; elementos HTML para controles, texto y estado.
- Una capa de modelo para semilla, geometría, cámara y evolución temporal.
- Una capa de renderizado para las tres vistas.
- Una capa de interfaz para controles y accesibilidad.
- Pruebas numéricas para la orientación de la cámara, la proyección, los límites y la repetibilidad. No se añade infraestructura hasta que el prototipo la necesite.

El C# permanece como referencia de comportamiento durante esta etapa. No se modifican ni se reemplazan los proyectos fuente de `C:\Users\Propietario\Code`.

## Secuencia de trabajo

1. **Fijar la especificación:** ecuaciones, convenciones de coordenadas, unidades, semilla y controles.
2. **Separar el modelo:** reproducir las funciones de cámara y proyección sin interfaz.
3. **Comparar resultados:** comprobar las invariantes numéricas frente al C#.
4. **Dibujar las tres vistas:** mantenerlas sincronizadas y sensibles al tamaño de pantalla.
5. **Añadir interacción:** movimiento, giro, amplitud, zoom, pausa y reinicio con controles accesibles.
6. **Documentar y publicar:** indicar diferencias, límites y estado de comprobación.

## Criterios de aceptación de la primera versión web

- La página carga sin instalar .NET ni iniciar un servidor de aplicación.
- Con la semilla y parámetros iniciales documentados, las tres vistas muestran un mismo estado reproducible.
- El usuario puede pausar y reanudar el movimiento del observador y del disco de forma independiente.
- Amplitud, zoom y reinicio tienen el comportamiento descrito y valores visibles.
- Las comprobaciones geométricas pasan en el flujo automatizado del repositorio.
- La página identifica el modelo como exploración conceptual de perspectiva y declara sus límites.

## Fuera de alcance por ahora

- Migrar todos los formularios o prototipos de `C:\Users\Propietario\Code` de una vez.
- Añadir gravedad, datos astronómicos, propagación óptica o nuevas fuerzas.
- Afirmar que el emulador reproduce una galaxia real.
- Elegir todavía una licencia para el código o incorporar materiales de terceros sin revisar su procedencia y condiciones.

## Decisiones abiertas

- ¿Conservamos la apariencia actual o mantenemos sólo geometría y comportamiento mientras adaptamos el diseño al sitio?
- ¿La animación debe comenzar en pausa para facilitar la inspección o continuar automática como en el C#?
- ¿La primera publicación vive sólo en este repositorio o se enlaza después desde Galaxiaplanismo Lab?

Estas decisiones se pueden cerrar antes de empezar el renderizador web.
