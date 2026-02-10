# 📙 Documentación Técnica

**Capturador de Imágenes ESALUD**

---

## 1. Arquitectura general

La aplicación está basada en una arquitectura modular orientada a separación de responsabilidades:

* `MainWindow` → Interfaz principal de usuario
* `ConfigWindow` → Gestión de configuración
* `ICaptureSource` → Abstracción de fuente de captura
* `CameraCaptureSource` → Captura por cámara (OpenCV)
* `WindowCaptureSource` → Captura de ventanas del sistema
* `ConfigService` → Persistencia de configuración local

---

## 2. Fuentes de captura

### 2.1 Cámara

Implementada usando **OpenCvSharp**.

Características:

* Selección por índice de dispositivo
* Soporte para cámaras físicas USB
* Soporte parcial para cámaras virtuales (dependiente del backend DirectShow)
* Captura en tiempo real a ~30 FPS

Limitaciones conocidas:

* Algunas cámaras virtuales (OBS, NDI) pueden no abrirse dependiendo del driver
* El backend usado es `DirectShow`

---

### 2.2 Ventana

Implementada mediante captura directa del sistema operativo:

* API `PrintWindow`
* GDI / BitBlt
* Captura del buffer de la ventana

Compatible con:

* Aplicaciones Win32
* WPF
* Chromium / Electron
* OBS Preview

Notas técnicas:

* No depende de OpenCV
* No requiere que la ventana esté en primer plano
* La ventana debe existir y no estar minimizada

---

## 3. Captura en vivo (Live)

* Implementada con `DispatcherTimer`
* Intervalo aproximado: **33 ms (~30 FPS)**
* Renderizado directo en `Image.Source`
* Conversión segura a `BitmapSource` con `Freeze()` para evitar problemas de threading

---

## 4. Manejo de región de captura

* El usuario puede hacer **zoom y pan** sobre el preview
* La región visible se traduce a coordenadas reales del bitmap
* La región se persiste en configuración
* Se reaplica automáticamente al reiniciar el Live

Clases involucradas:

* `CaptureRegion`
* `WindowCaptureSource.SetRegion(...)`

---

## 5. Almacenamiento

### 5.1 Almacenamiento en disco

* Copia directa a la ruta configurada
* Nombres únicos basados en:

  * Paciente
  * Historia
  * Historia temporal
  * Admisión
* No sobrescribe imágenes existentes

---

### 5.2 Almacenamiento en base de datos

* Inserción de imágenes como `VARBINARY`
* Servicio dedicado: `DatabaseImageService`
* El guardado en disco y base de datos son **independientes**
* Se permite guardado parcial

---

## 6. Manejo de errores

* Fallos de cámara → mensaje controlado
* Fallos de ventana → captura ignorada
* Fallos de base de datos → no bloquean guardado en disco
* Limpieza automática de temporales al cerrar la aplicación

---

## 7. Versionado

La versión se obtiene dinámicamente desde el ensamblado:

```csharp
Assembly.GetExecutingAssembly().GetName().Version
```

La versión mostrada corresponde a:

```
Major.Minor.Build
```

---

## 8. Consideraciones de seguridad

* Las credenciales de base de datos no se exponen en logs
* Los archivos temporales se almacenan en `%TEMP%`
* Limpieza automática al cerrar la aplicación
* Uso de `Freeze()` en imágenes WPF para evitar fugas de memoria

---

## 9. Extensiones futuras

* Captura mediante **DXGI Desktop Duplication**
* Grabación de video
* Firma digital de imágenes
* Captura multi-monitor
* Compresión configurable

---

## 10. Archivos auxiliares en la raíz del ejecutable

En la carpeta raíz donde se encuentra el ejecutable se incluyen **archivos auxiliares críticos** para la integración con el sistema y con la aplicación web de ESALUD.

### 10.1 `captura.config`

Archivo de configuración persistente de la aplicación.

Contiene:

* Fuente de captura seleccionada
* Índice de cámara
* Ventana seleccionada
* Región de captura
* Configuración de base de datos
* Ruta de almacenamiento de imágenes

Características:

* Se genera automáticamente al guardar configuración
* Se lee al iniciar la aplicación
* No debe ser eliminado manualmente

---

### 10.2 `instalar-protocolo.bat`

Script de instalación del **protocolo personalizado de ESALUD**.

Función:

* Registra el protocolo personalizado en Windows
* Permite que la aplicación sea invocada desde el navegador web
* Asocia el protocolo con `ProtocolHandler.exe`

Uso:

* Debe ejecutarse **una sola vez** con permisos de administrador
* Normalmente se ejecuta durante la instalación inicial

---

### 10.3 `ProtocolHandler.exe`

Ejecutable auxiliar encargado de manejar el **protocolo personalizado**.

Responsabilidades:

* Recibir parámetros enviados desde la web (paciente, historia, admisión, etc.)
* Lanzar el ejecutable principal de la capturadora
* Transferir los parámetros por línea de comandos

Este archivo permite la integración directa con:

* Aplicación web ESALUD
* Flujo clínico sin ingreso manual de datos

---

## 11. Flujo de integración web

1. El usuario presiona **Agregar imágenes** desde la web
2. Se invoca el protocolo personalizado
3. `ProtocolHandler.exe` recibe los parámetros
4. Se lanza el capturador con argumentos
5. La aplicación precarga los datos del paciente
6. El usuario captura y almacena las imágenes

