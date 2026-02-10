# 🖼️ Capturador de Imágenes ESALUD

Aplicación de escritorio desarrollada en **WPF (.NET)** para la captura de imágenes desde **cámaras físicas/virtuales** o **ventanas del sistema**, con almacenamiento en **disco local** y **base de datos SQL Server**.

Diseñada para integrarse con el flujo clínico de **ESALUD**, permitiendo anexar imágenes directamente a la historia del paciente.

---

## ✨ Características principales

- 📷 Captura desde cámara USB o virtual (OBS, DroidCam, etc.)
- 🪟 Captura de ventanas específicas del sistema
- 🔴 Vista en vivo (Live)
- ✂️ Selección de región visible
- 📸 Captura múltiple de imágenes
- 📂 Almacenamiento en disco
- 🗄️ Almacenamiento en base de datos SQL Server
- 📥 Importación de imágenes externas
- 🧹 Limpieza automática de archivos temporales
- ⚙️ Configuración persistente

---

## 🧱 Arquitectura general

El proyecto está basado en una arquitectura modular:

- `MainWindow` → Interfaz principal
- `ConfigWindow` → Ventana de configuración
- `ICaptureSource` → Abstracción de fuentes de captura
- `CameraCaptureSource` → Captura por cámara (OpenCV)
- `WindowCaptureSource` → Captura por ventana (GDI / PrintWindow)
- `ConfigService` → Persistencia de configuración
- `DatabaseImageService` → Almacenamiento en base de datos

---

## 🖥️ Requisitos del sistema

- Windows 10 o superior
- .NET compatible con WPF
- Cámara física o virtual (opcional)
- Permisos para capturar ventanas del sistema
- SQL Server (opcional, para almacenamiento en DB)

---

## ⚙️ Configuración

La aplicación incluye una ventana de configuración con tres secciones:

### 📷 Captura
- Selección de cámara
- Selección de ventana activa del sistema

### 🗄️ Base de datos
- Servidor
- Usuario
- Contraseña
- Base de datos
- Prueba de conexión

### 📁 General
- Ruta local para almacenamiento de imágenes

---

## 🚀 Uso general

1. Abrir la aplicación
2. Configurar fuente de captura
3. Presionar **Iniciar Live**
4. Capturar imágenes desde el preview
5. Seleccionar imágenes
6. Almacenar en disco y/o base de datos

---

## 📚 Documentación incluida

Este repositorio incluye documentación completa:

### 👤 Manual de Usuario
- Guía paso a paso para el personal operativo
- Uso de Live, capturas, importación y guardado

📄 `Manual de usuario.pdf`  
📄 `Manual de usuario.odt`

---

### 🛠️ Documentación Técnica
- Arquitectura
- Flujo de captura
- Manejo de errores
- Persistencia
- Consideraciones de seguridad

📄 `Documentación Técnica.md`

---

## 📂 Estructura del repositorio

```

CapturadoraWpf/
│
├─ CapturadoraWpf/          → Código fuente WPF
├─ CapturadoraWpf.sln       → Solución Visual Studio
│
├─ Documentación Técnica.md
├─ Manual de usuario.pdf
├─ Manual de usuario.odt
├─ Manual de desarrollo.odt
│
├─ Inicial.png
├─ InicioLive.png
├─ ConfiguracionCaptura.png
├─ ConfiguracionDB.png
├─ ConfiguracionGeneral.png
│
├─ captura.config
├─ instalar-protocolo.bat
├─ ProtocolHandler.ps1

```

---

## ⚠️ Archivos especiales en la raíz del ejecutable

Estos archivos **no forman parte del código**, pero son esenciales en producción:

### `captura.config`
Archivo de configuración persistente que almacena:
- Fuente de captura
- Cámara seleccionada
- Ventana seleccionada
- Región de captura
- Ruta de almacenamiento
- Configuración de base de datos

---

### `instalar-protocolo.bat`
Script por lotes que registra el protocolo personalizado en Windows.

Permite que la aplicación sea invocada desde enlaces externos (por ejemplo, desde una aplicación web).

---

### `ProtocolHandler.ps1`
Script PowerShell que:
- Registra el protocolo personalizado
- Permite abrir la aplicación pasando parámetros clínicos
- Facilita la integración con sistemas externos

---

## 🔐 Consideraciones de seguridad

- No se exponen credenciales en UI
- Limpieza automática de archivos temporales
- Liberación segura de recursos gráficos
- Uso de `Freeze()` en imágenes WPF

---

## 🔮 Extensiones futuras

- Captura mediante DXGI Desktop Duplication
- Grabación de video
- Firmado digital de imágenes
- Soporte multi-monitor
- Logs estructurados

---

## 👨‍💻 Autor

**Bryan Steven Gaitan Echeverry**  
ESALUD SAS  
2026
```
