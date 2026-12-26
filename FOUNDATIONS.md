# Fundamentos y objetivos del proyecto

**Estado:** alcance acordado para la primera etapa. Fija propósito y límites; todavía no inicia la migración.

## Propósito

Crear un repositorio independiente, especializado en visualizaciones, para explorar cómo se representa la orientación de las galaxias desde el punto de vista de un observador.

La primera etapa partirá de modelos sencillos y controlables. El objetivo es entender qué parte de la apariencia depende de la geometría del objeto, de la orientación y de la posición del observador. Si esos modelos llegan a producir preguntas y predicciones comparables, una etapa posterior podrá estudiar qué coincide con datos astronómicos reales y qué no.

El proyecto acompaña a Galaxiaplanismo Lab, pero tiene repositorio, alcance y ciclo de desarrollo propios. Cuando la visualización tenga una primera versión clara y revisable, se podrá enlazar desde el laboratorio.

## Principios

- Separar con claridad observación, geometría del modelo, proyección, interpretación y afirmaciones físicas.
- Empezar por modelos pequeños cuyos parámetros y transformaciones se puedan inspeccionar.
- Mantener semillas, parámetros y estados reproducibles.
- Mostrar varias vistas del mismo estado, de forma que el usuario pueda relacionar el objeto, el observador y la imagen aparente.
- Registrar supuestos y límites junto a cada visualización, no sólo en documentación externa.
- Si se incorporan datos reales, conservar fuente, fecha, sistema de coordenadas, unidades, incertidumbres, transformaciones aplicadas y distinción entre cantidades medidas e inferidas.
- Buscar casos que contradigan o limiten cada explicación visual; una imagen coincidente por sí sola no valida un mecanismo.
- Mantener el código y los archivos originales en sus repositorios de origen. La migración no modifica los proyectos de `C:\Users\Propietario\Code`.

## Identidad visual y tecnología

La interfaz seguirá la estética de Galaxiaplanismo Lab: paleta, jerarquía tipográfica, tarjetas, iconografía y controles coherentes, con adaptación a escritorio y móvil. El proyecto conservará su independencia técnica y no dependerá de que la web principal esté cargada para funcionar.

Propuesta inicial de implementación: HTML, CSS y JavaScript en módulos pequeños; Canvas 2D para escenas animadas y HTML semántico para controles, leyendas y explicaciones. No se elige un framework hasta que un requisito real lo justifique.

## Primera unidad de trabajo

El punto de partida será el emulador incluido en este repositorio:

- Disco sintético de 4.500 estrellas con semilla fija.
- Observador en una órbita ondulada: `(15 cos t, 15 sin t, 3 + h sin 3t)`.
- Tres representaciones coordinadas: cielo aparente, planta XY y perfil XZ.
- Movimiento del observador y giro del disco como controles separados.
- Amplitud vertical, zoom y reinicio.

Este modelo es un primer instrumento para examinar perspectiva y orientación aparente. Sus unidades son arbitrarias, tiene tres brazos y una rotación rígida. No calcula gravedad, propagación de luz ni distancias astronómicas reales.

## Objetivos por etapas

### Etapa 1 · Reproducción geométrica

Portar el emulador actual a la web manteniendo semilla, geometría, recorrido de cámara y controles. Separar el modelo matemático del renderizado y de la interfaz.

### Etapa 2 · Orientación y perspectiva

Hacer explícitas las variables que relacionan galaxia, observador e imagen: orientación del disco, inclinación respecto a la línea de visión, posición angular aparente y posición del observador. Explorar cómo cambian las vistas al variar una condición cada vez.

### Etapa 3 · Comparación con observaciones

Sólo después de definir qué magnitudes de la visualización pueden compararse con observaciones, incorporar datos reales documentados. Registrar la procedencia, calibración, resolución, incertidumbre y selección de cada conjunto; separar las medidas originales de las reconstrucciones y de las cantidades inferidas.

### Etapa 4 · Síntesis y publicación

Documentar resultados favorables, negativos y ambiguos; exponer límites del modelo; enlazar el repositorio desde Galaxiaplanismo Lab cuando la primera visualización esté lista para revisión.

## Criterios de aceptación de la primera versión web

- La página funciona como aplicación estática, sin servidor ni ejecución de .NET en el navegador.
- La semilla y los parámetros iniciales producen un estado reproducible.
- Las tres vistas muestran el mismo estado y se actualizan de forma coordinada.
- El usuario puede pausar y reanudar por separado el observador y el disco.
- Amplitud, zoom y reinicio tienen valores visibles y funcionan con teclado y en pantallas pequeñas.
- Las transformaciones geométricas tienen comprobaciones numéricas contrastables con la implementación C#.
- La interfaz usa una estética coherente con Galaxiaplanismo Lab y distingue el modelo sintético de una observación astronómica.

## Fuera de alcance por ahora

- Migrar todos los formularios o prototipos de `C:\Users\Propietario\Code` a la vez.
- Añadir gravedad, datos astronómicos o nuevos mecanismos antes de fijar y comprobar la geometría inicial.
- Afirmar que una imagen sintética representa una galaxia real.
- Enlazar la visualización como si fuera un resultado validado antes de que exista una versión revisable.
- Elegir una licencia o incorporar materiales de terceros sin revisar su procedencia y condiciones.

## Registro de cambios de alcance

- **0.2:** repositorio independiente especializado en visualizaciones; estética coherente con Galaxiaplanismo Lab; meta de estudiar orientación aparente de galaxias desde el observador; modelos sencillos primero y comparación con datos reales sólo en una etapa posterior y documentada.
- **0.1:** propósito inicial centrado en portar el emulador de perspectiva existente.
