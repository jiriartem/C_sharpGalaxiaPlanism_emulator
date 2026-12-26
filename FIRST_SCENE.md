# Escena celeste de referencia · primera especificación

**Estado:** propuesta de alcance para la primera visualización web. Sirve para fijar qué se ve y qué significa cada control antes de programar la escena.

## Pregunta de la escena

¿Cómo cambia el aspecto aparente de objetos celestes al observarlos desde un mismo punto, y qué información podemos leer de su posición, tamaño angular y forma proyectada?

La escena parte de referencias reconocibles —Osa Mayor, Osa Menor, Orión y la Polar— y suma Sol, Luna, algunos planetas y Andrómeda. No pretende representar todos los objetos del cielo ni reconstruir todavía una historia física completa.

## Capas

### 1. Mapa celeste

Mostrar objetos en coordenadas ecuatoriales (ascensión recta y declinación), con una proyección de mapa declarada. Las constelaciones se trazan como guías visuales; no son objetos físicos unidos entre sí.

Cada objeto de referencia puede mostrar nombre, coordenadas y fuente. Las estrellas de las constelaciones sirven primero para orientar la vista, no para comunicar distancias reales.

### 2. Tamaño aparente

Cuando haya medida disponible, dibujar el diámetro angular en una unidad común (segundos o minutos de arco). Mantener distinguibles el símbolo de localización y el tamaño dibujado: si el tamaño real es demasiado pequeño para verse, se permite un mínimo visual, pero se etiqueta como ampliación gráfica.

Para los planetas hipotéticos, conservar el radio físico elegido y variar la distancia al observador. El diámetro angular se calcula a partir de ambos valores. Esta simulación enseña el efecto geométrico de alejar un objeto; no afirma que exista un planeta en esa posición ni que siga ligado al Sol.

### 3. Forma y orientación de galaxias

Andrómeda funciona como primer ejemplo galáctico. Registrar por separado:
- diámetro mayor y menor aparentes;
- ángulo de posición, orientación del eje mayor sobre el cielo;
- inclinación física, sólo si una fuente la estima y se documentan sus supuestos.

La orientación sobre el mapa no es lo mismo que la inclinación del disco respecto a nuestra línea de visión. El dibujo debe conservar esa distinción.

## Estado reproducible del observador

Toda escena que incluya posiciones del Sol, la Luna o planetas tendrá una fecha y hora UTC explícitas. Para una vista ligada al horizonte local también se necesita latitud, longitud y convención de horizonte. Una fecha como “20 de mayo” por sí sola no determina la escena.

La primera versión puede mostrar el mapa ecuatorial sin horizonte mientras se eligen el año y el lugar de referencia. Al fijar esos datos, se añade una vista local reproducible. Guardar la época y la ubicación en la URL o en un objeto de configuración permite repetir la misma escena.

## Datos mínimos por objeto

- id, nombre mostrado y tipo de objeto;
- ascensión recta y declinación, con marco y época de coordenadas;
- diámetro angular mayor/menor, unidad, banda y definición de medida cuando existan;
- ángulo de posición y convención angular cuando existan;
- tamaño físico y distancia sólo para los escenarios que los necesiten;
- fuente, fecha de consulta, incertidumbre y nota sobre si el dato es medido, compilado, derivado o hipotético.

Los campos desconocidos quedan ausentes; no se rellenan con valores inventados. Las medidas de catálogo y los valores usados para una escena hipotética se muestran con estilos o etiquetas diferentes.

## Fuentes de partida

- [SIMBAD](https://simbad.cds.unistra.fr/) para identificación, coordenadas y referencias bibliográficas.
- [HyperLEDA](https://atlas.obs-hp.fr/hyperleda/) y [NASA/IPAC NED](https://ned.ipac.caltech.edu/) para parámetros de galaxias, incluyendo tamaños aparentes, proporción de ejes y ángulo de posición según disponibilidad.
- [Aladin Lite](https://cds-astro.github.io/aladin-lite/index.html) y [Legacy Survey Viewer](https://viewer.legacysurvey.org/) para inspeccionar el campo e imágenes de referencia.

La imagen de una encuesta y el diámetro tabulado no tienen por qué coincidir exactamente: la banda, resolución y umbral de brillo superficial cambian el borde visible. Conservar ambas cosas como evidencia separada.

## Interacciones de la primera versión

- Selector de fecha y hora (UTC) y, para vista local, ubicación del observador.
- Selector de capas: referencias del cielo, Sistema Solar, galaxias.
- Control de distancia para el escenario de planeta hipotético, mostrando distancia y diámetro angular.
- Interruptor para tamaño angular real / símbolo ampliado, con leyenda clara.
- Ficha al seleccionar un objeto, con datos, procedencia y estado epistemológico.

## Límites deliberados

- No inferir una órbita sólo porque el objeto aparezca cerca de un planeta en el mapa.
- No usar la alineación bidimensional del cielo como evidencia de cercanía tridimensional.
- No presentar inclinaciones inferidas como medidas directas.
- No mezclar objetos observados, posiciones calculadas y escenarios hipotéticos sin marcarlos.
- No decidir todavía si el mapa principal es geocéntrico local o una carta ecuatorial: mantener la primera implementación preparada para ambas vistas.

## Próximo paso técnico

Preparar un conjunto de datos pequeño y trazable para las estrellas guía y Andrómeda; después generar una página estática que dibuje ese catálogo en una proyección celeste y permita inspeccionar sus metadatos. Incorporar el Sistema Solar con una época explícita cuando queden fijados año y observador.
