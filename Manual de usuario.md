# 📘 Manual de Usuario

## **Capturador de Imágenes ESALUD**

---

## 1. Introducción

El **Capturador de Imágenes ESALUD** es una aplicación de escritorio desarrollada para permitir la **captura de imágenes desde cámaras físicas, cámaras virtuales o ventanas específicas del sistema operativo**, con la posibilidad de almacenar dichas imágenes tanto en **disco local** como en **base de datos**.

Esta aplicación es utilizada principalmente a través de la **sección de imágenes del sistema web de ESALUD**, permitiendo el **anexo de imágenes a la historia clínica del paciente** de forma segura y controlada, cumpliendo con los flujos operativos establecidos por la organización.

---

## 2. Requisitos del sistema

Para el correcto funcionamiento de la aplicación, se requieren los siguientes elementos:

* Sistema operativo **Windows 10 o superior**
* Cámara USB o cámara virtual (OBS, DroidCam, etc.)
* Permisos para capturar ventanas del sistema operativo
* Conexión a base de datos **SQL Server** (opcional, según el flujo de almacenamiento)
* Acceso a una ruta local para almacenamiento de imágenes

---

## 3. Inicio de la aplicación

Al iniciar la aplicación se mostrará la **ventana principal**, compuesta por las siguientes secciones:

<img src="./Inicial.png" />

* Barra superior con opciones de **Configuración**, **Acerca de** y **Salir**
* Sección de **datos del paciente**
* Área principal de **previsualización (Live)**
* Panel lateral de **imágenes capturadas**
* Controles para **Live, captura y almacenamiento de imágenes**

---

## 4. Configuración

La configuración se accede desde el menú **Configuración** ubicado en la barra superior.

### 4.1 Fuente de captura

<img src="./ConfiguracionCaptura.png" />

En esta sección el usuario puede seleccionar la fuente desde la cual se capturarán las imágenes.

#### 🔹 Cámara (recomendado)

* Permite capturar imágenes desde una cámara física o virtual.
* Se muestra una lista con los dispositivos disponibles en el sistema.
* Recomendado para dispositivos médicos, cámaras USB o cámaras virtuales.

#### 🔹 Ventana

* Permite capturar el contenido de una ventana específica del sistema.
* El usuario debe seleccionar una ventana activa.
* Ideal para capturar aplicaciones externas o sistemas de terceros.

---

### 4.2 Configuración de Base de Datos

<img src="./ConfiguracionDB.png" />

Permite definir la conexión a la base de datos SQL Server.

Campos requeridos:

* **Servidor**
* **Usuario**
* **Contraseña**
* **Base de datos**

El botón **“Probar conexión”** valida la conectividad antes de guardar la configuración.

---

### 4.3 Configuración General

<img src="./ConfiguracionGeneral.png" />

* Permite seleccionar la **ruta local donde se almacenarán las imágenes**.
* Esta ruta será utilizada al momento de guardar las capturas seleccionadas.
* Es obligatorio configurar esta ruta para poder almacenar imágenes en disco.

---

## 5. Uso del Live

<img src="./InicioLive.png" />

Para iniciar la captura en tiempo real:

1. Presione el botón **Iniciar Live**
2. El área de previsualización mostrará la imagen en tiempo real
3. Una vez activo el Live, es posible realizar capturas

⚠️ **Importante:**
Si el Live no está activo, el sistema **no permitirá realizar capturas**.

---

## 6. Captura de imágenes

* Haga clic sobre el área de previsualización o presione el botón **Capturar**.
* Cada imagen capturada se añadirá automáticamente al panel lateral.
* Las imágenes se almacenan de forma **temporal** hasta que sean guardadas o eliminadas.

> **Nota:** Es necesario detener el Live para interactuar libremente con la lista de imágenes capturadas.

---

## 7. Guardar imágenes

Para almacenar las imágenes capturadas:

1. Seleccione las imágenes deseadas
2. Presione **Seleccionar todo** (opcional)
3. Presione **Eliminar** para descartar imágenes no deseadas
4. Presione **Almacenar**

El sistema intentará:

* Guardar las imágenes en **disco local**
* Guardar las imágenes en **base de datos**

Al finalizar, se mostrará un **resumen del resultado del almacenamiento**.

---

## 8. Importar imágenes

La aplicación permite importar imágenes externas desde el equipo:

* Formatos permitidos: **JPG, PNG, BMP**
* Máximo **1000 imágenes por importación**
* Las imágenes importadas se agregan a la lista como capturas temporales

---

## 9. Mensajes y advertencias comunes

| Mensaje                        | Significado                                    |
| ------------------------------ | ---------------------------------------------- |
| Live no activo                 | Debe iniciar el Live antes de capturar         |
| No se pudo acceder a la cámara | El dispositivo está ocupado o no disponible    |
| Conexión exitosa               | La base de datos fue configurada correctamente |
| Ruta no configurada            | Debe definir la ruta de almacenamiento         |

---

## 10. Cierre de la aplicación

Al cerrar la aplicación:

* Se eliminan los archivos temporales
* Se liberan los recursos de captura
* Se cierra la conexión a dispositivos y servicios activos

---

## 11. Soporte y contacto

Para soporte técnico, reportes de error o solicitudes de mejora, comuníquese con el área de sistemas de **ESALUD**.

> **Nota:** Si se desea ver el flujo puede ver el video que se comparte junto con este manual.

---

**Versión del documento:** 1.0 <br/>
**Año:** 2026 <br/>
**Aplicación:** Capturador de Imágenes ESALUD <br/>
**Desarrollador** Bryan Steven Gaitan Echeverry | bgaitan@esaludsas.com.co