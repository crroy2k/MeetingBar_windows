# Versión 0.1.0.14 — Menos movimientos del widget

- El widget de la barra de tareas solo se reposiciona si su posición o tamaño reales difieren de los previstos.
- El widget sigue ajustándose al mover la barra de tareas, cambiar de monitor o cambiar el ancho del texto.

# Versión 0.1.0.13 — Redibujado de la agenda

La agenda se abre y oculta directamente desde WPF, con fondo sólido. Se elimina el desplazamiento nativo de apertura y cierre que podía dejar partes de la lista y los botones sin dibujar. Actualiza desde Configuración → General → Buscar actualizaciones.

# Versión 0.1.0.12 — Aviso del título legible al pasar el mouse

- Corrige el aviso blanco casi ilegible que aparecía al colocar el mouse sobre el título o la hora de la barra de tareas.
- Usa un panel oscuro con texto claro, borde sutil y ancho limitado. Los títulos largos se muestran completos en varias líneas, encima del widget.
- Conserva la tipografía compacta y los dos renglones de la versión 0.1.0.11.

## Cómo actualizar

Configuración → General → Buscar actualizaciones. Se conservan tus ajustes y la integración con Outlook clásico.

## Historial

### Versión 0.1.0.11 — Título compacto en dos renglones

- El título de la barra de tareas usa un tamaño compacto constante de 10 puntos, sin crecer cuando cabe en una sola línea.
- El ancho se calcula para aprovechar dos renglones antes de extender el widget. Se respeta el ancho máximo configurado y se limita el crecimiento de la columna del título.
- La hora mantiene una columna independiente y se recorta si el espacio es muy reducido, sin superponerse al título.
- Los títulos largos tienen dos líneas de 14 puntos de alto, con un máximo total de 28. El texto completo sigue disponible al colocar el cursor encima.
- Se conserva la segunda línea de información cuando no hay citas próximas y se corrige la referencia explícita a los recursos de emojis.
- Se mantienen Outlook clásico, los registros de diagnóstico y las actualizaciones exclusivamente manuales.

## Cómo actualizar

Configuración → General → Buscar actualizaciones. No es necesario cambiar tus ajustes de ancho ni reinstalar manualmente.

## Historial

### Versión 0.1.0.10 — Diagnóstico de cierres

- Registra la versión, PID e identificador de cada ejecución, además del motivo y código de salida cuando se conocen.
- Distingue Salir desde la bandeja, órdenes de cierre locales (incluido el PID del cliente), cierre de sesión o apagado de Windows y solicitudes de instalación desde Ajustes.
- Guarda cada minuto la última actividad del proceso y de la interfaz. Al arrancar detecta si la ejecución anterior terminó sin confirmar una salida limpia.
- Registra excepciones fatales, tipos, HRESULT, métodos de la pila y excepciones internas, excluyendo mensajes libres y datos del calendario de esos nuevos detalles técnicos.
- Corrige la rotación de registros para que siga funcionando aunque existan archivos anteriores; conserva tres archivos rotados y el marcador de la ejecución anterior.
- Los registros son locales, no se generan volcados de memoria y no se envían a terceros. No cambia la integración con Outlook ni las actualizaciones manuales.

## Cómo actualizar

Abre Configuración → General → Buscar actualizaciones y confirma la descarga e instalación.

Los registros se guardan en `%APPDATA%\MeetingBar`: `meetingbar.log`, sus archivos `.1` a `.3` y `diagnostic-session.json`.

Si Windows termina el proceso a la fuerza o se corta la energía, no siempre es posible conocer la causa exacta. En ese caso se detectará la falta de salida confirmada al volver a abrir la aplicación. Esta mejora no reconstruye cierres de versiones anteriores.

## Historial

### Versión 0.1.0.9 — Eventos programados en la agenda

- La vista inicial mantiene la tarjeta de la próxima cita y agrega debajo «Programados», con una separación sutil.
- Muestra los eventos posteriores en orden cronológico, sin repetir la cita principal. Cada fila incluye título, fecha y hora, calendario y contador del tiempo restante.
- La lista se actualiza con la sincronización habitual del calendario. Los contadores se refrescan con el reloj de la aplicación, sin consultas adicionales a Outlook.
- Los eventos finalizados desaparecen de la lista y, al avanzar la próxima cita, se actualizan los eventos que aparecen debajo.
- Conserva la navegación por días desde la línea de tiempo, los filtros de calendario, los servicios configurables y las actualizaciones exclusivamente manuales.

## Cómo actualizar

En Configuración → General → Buscar actualizaciones, descarga y confirma la nueva versión. Se conservan los calendarios y tus ajustes.

## Historial

### Versión 0.1.0.8 — Servicios configurables y ajustes integrados

- «Buscar actualizaciones» comprueba GitHub y muestra el resultado en Configuración → General. La descarga, el progreso y la confirmación de instalación permanecen en esa misma ventana.
- Las comprobaciones siguen siendo exclusivamente manuales. No se busca ni descarga al iniciar o en segundo plano.
- «Crear reunión» muestra un menú con los servicios que configures en Configuración → Reuniones. Puedes agregar, editar y quitar nombres y URLs HTTPS después de instalar; no hay direcciones empresariales fijadas en el código.
- El enlace único de versiones anteriores se conserva como «Servicio existente», que puedes renombrar. Una instalación nueva empieza sin servicios predefinidos.
- El color personalizado del widget incluye una muestra y un selector visual; también permite introducir el hexadecimal y previsualizarlo.
- Se conserva la integración con Outlook clásico, los calendarios y los ajustes personales.

## Cómo actualizar

Desde la versión 0.1.0.7, abre Configuración → General → Actualizar… y confirma la descarga e instalación. Después de actualizar, el botón se llama «Buscar actualizaciones» y todo se muestra dentro de General.

Para configurar tus servicios, abre Reuniones → Agregar servicio, escribe un nombre y su URL para programar reuniones, y pulsa Guardar. Elegir un servicio abre esa página en el navegador configurado; no envía invitaciones ni crea citas automáticamente.

El SHA-256 verifica la integridad respecto a los metadatos publicados en GitHub; no sustituye una firma digital independiente. La distribución sigue sin firma Authenticode.

## Historial

### Versión 0.1.0.7 — Actualizaciones bajo demanda

- Nuevo botón «Actualizar…» en Configuración → General.
- Consulta la versión marcada como Latest en este repositorio únicamente al pulsar el botón. No hay búsquedas ni descargas automáticas.
- Compara las versiones numéricamente, muestra las novedades y permite descargar e instalar una versión posterior.
- Verifica origen, tamaño, SHA-256 y versión del instalador antes de ejecutarlo; rechaza versiones anteriores y descargas incompletas.
- Conserva los calendarios y la configuración, y vuelve a abrir MeetingBar después de actualizar.
- La agenda y la ventana de configuración muestran la versión instalada en pequeño.

## Instalación

Descarga **MeetingBar-Windows-v0.1.0.7-Setup.exe** y ejecútalo. La versión 0.1.0.6 necesita esta primera instalación para incorporar el actualizador. A partir de la 0.1.0.7, usa Configuración → General → Actualizar…

El manifiesto `update.json` se publica junto al instalador en cada versión. El SHA-256 verifica la integridad respecto a los metadatos de GitHub; no sustituye una firma digital independiente. La distribución sigue sin firma Authenticode.

## Cambios anteriores

### Versión 0.1.0.6 — Outlook clásico y español

- «Abrir calendario» usa Outlook clásico directamente y abre el calendario de la fuente del evento.
- Traducción al español de la agenda, los detalles, los recordatorios, los ajustes y el instalador.
- Fechas, horas, estados vacíos, ayudas de accesibilidad y nombres predeterminados coherentes en español.
- Se conservan los ajustes existentes y se respeta la elección de acceso automático a las reuniones.
- La sincronización de Outlook conserva su lógica y el formato regional utilizado para consultar las citas.

Versión optimizada con instalador para Windows de 64 bits.

## Descargar e instalar

Descarga **MeetingBar-Windows-v0.1.0.6-Setup.exe** y ejecútalo. Instala MeetingBar para tu usuario, incluye las dependencias de la ventana de ajustes, crea un acceso en Inicio y permite desinstalar desde Windows. No requiere permisos de administrador.

Cierra MeetingBar y su ventana de ajustes antes de actualizar. Se conserva la configuración existente, incluida tu elección de acceso automático a las reuniones. Esta función está desactivada de forma predeterminada en instalaciones nuevas. La configuración anterior se respalda en `%APPDATA%\MeetingBar\settings.json.before-install.bak`. El inicio automático se habilita en instalaciones nuevas y respeta la preferencia existente al actualizar.

También se incluye el ZIP portable y `SHA256SUMS.txt`.

## Selección de monitor

- Configuración → Widget → Monitor permite seleccionar la pantalla donde aparece el widget.
- Recuerda la selección; si se desconecta usa la principal y vuelve al reconectarla.
- La agenda se abre en la pantalla elegida. El ocultamiento por pantalla completa considera ese monitor.

## Agenda compacta

- La barra prioriza citas con hora sobre feriados y recordatorios de todo el día.
- Mantiene la cuenta regresiva si faltan 24 horas o más; a menos de 24 horas muestra la hora de inicio en formato de 12 horas (AM/PM). Durante la reunión muestra el tiempo restante.
- La agenda separa Todo el día de Citas con hora.
- Configuración → Eventos permite incluir o excluir los eventos de todo el día de la barra sin ocultarlos de la agenda.
- Si no hay citas próximas, muestra ese estado y debajo el próximo evento de todo el día, si existe.

- Recuperación del widget al redibujarse la barra de Windows y eliminación de recargas visuales innecesarias al aplicar ajustes.

## Mejoras conservadas

- Menor memoria residente: agenda bajo demanda, diseño en caché y renderizado del widget sin contexto GPU permanente.
- Próximo evento independiente del intervalo visible de la agenda, con búsqueda hasta 90 días adelante.
- Títulos largos en dos líneas con letra más pequeña.
- Se eliminó el cuadro blanco que aparecía al poner el mouse encima del título.
- Guardado de ajustes que conserva cambios externos no editados.
- Identidad por ocurrencia para reuniones recurrentes de Outlook y conservación de eventos previos si falla la lectura.
- Validación de protocolos y detección más segura de enlaces de reunión.

## Requisitos y comprobaciones

Windows 10/11 x64, .NET Framework 4.7.2 o posterior. Para leer calendarios locales se necesita Outlook clásico.

La automatización compila desde el código del fork, ejecuta las pruebas y verifica una instalación y desinstalación silenciosas antes de publicar. Los ejecutables no tienen firma digital.

Versión optimizada con instalador para Windows de 64 bits.

## Descargar e instalar

Descargá **MeetingBar-Windows-v0.1.0.5-Setup.exe** y ejecutalo. Instala MeetingBar para tu usuario, incluye las dependencias de la ventana de ajustes, crea un acceso en Inicio y permite desinstalar desde Windows. No requiere permisos de administrador.

Cerrá MeetingBar y su ventana de ajustes antes de actualizar. Se conserva la configuración existente y se desactiva Auto-join durante la instalación. La configuración anterior se respalda en `%APPDATA%\MeetingBar\settings.json.before-install.bak`. El inicio automático se habilita en instalaciones nuevas y respeta la preferencia existente al actualizar.

También se incluye el ZIP portable y `SHA256SUMS.txt`.

## Selección de monitor

- Settings → Widget → Monitor permite seleccionar la pantalla donde aparece el widget.
- Recuerda la selección; si se desconecta usa la principal y vuelve al reconectarla.
- La agenda se abre en la pantalla elegida. El ocultamiento por pantalla completa considera ese monitor.

## Agenda compacta

- La barra prioriza citas con hora sobre feriados y recordatorios de todo el día.
- Mantiene la cuenta regresiva si faltan 24 horas o más; a menos de 24 horas muestra la hora de inicio en formato de 12 horas (AM/PM). Durante la reunión muestra el tiempo restante.
- La agenda separa Todo el día de Citas con hora.
- Settings → Events permite incluir o excluir los eventos de todo el día de la barra sin ocultarlos de la agenda.
- Si no hay citas próximas, muestra ese estado y debajo el próximo evento de todo el día, si existe.

- Recuperación del widget al redibujarse la barra de Windows y eliminación de recargas visuales innecesarias al aplicar ajustes.

## Mejoras conservadas

- Menor memoria residente: agenda bajo demanda, diseño en caché y renderizado del widget sin contexto GPU permanente.
- Próximo evento independiente del intervalo visible de la agenda, con búsqueda hasta 90 días adelante.
- Títulos largos en dos líneas con letra más pequeña.
- Se eliminó el cuadro blanco que aparecía al poner el mouse encima del título.
- Guardado de ajustes que conserva cambios externos no editados.
- Identidad por ocurrencia para reuniones recurrentes de Outlook y conservación de eventos previos si falla la lectura.
- Validación de protocolos y detección más segura de enlaces de reunión.

## Requisitos y comprobaciones

Windows 10/11 x64, .NET Framework 4.7.2 o posterior. Para leer calendarios locales se necesita Outlook clásico.

La automatización compila desde el código del fork, ejecuta las pruebas y verifica una instalación y desinstalación silenciosas antes de publicar. Los ejecutables no tienen firma digital.
