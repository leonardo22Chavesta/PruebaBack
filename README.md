# Plataforma Educativa D-insides

## Descripción General

**Plataforma Educativa D-insides** es una API backend diseñada para gestionar una plataforma de e-learning. Proporciona funcionalidades para administrar escuelas, materias, cursos, estudiantes y un sistema de evaluación adaptativo. La API está construida con .NET 8 siguiendo los principios de Arquitectura Limpia para asegurar un código mantenible, escalable y desacoplado.

## Características Principales

- **Gestión Académica Completa**: Administración de Escuelas, Grados, Materias, Cursos y Lecciones.
- **Sistema de Evaluación Adaptativo**: Un motor de preguntas que se ajusta al nivel de conocimiento del estudiante, ofreciendo una experiencia de aprendizaje personalizada.
- **Seguimiento del Progreso**: Endpoints para monitorear el rendimiento y progreso de los estudiantes.
- **Autenticación y Autorización**: Sistema seguro basado en JWT para proteger los endpoints.
- **Arquitectura Limpia**: Código organizado en capas (Dominio, Aplicación, Infraestructura y Presentación) para una alta cohesión y bajo acoplamiento.

## Stack Tecnológico

La solución está construida sobre **.NET 8** y sigue los principios de **Arquitectura Limpia (Clean Architecture)**. Las principales tecnologías y librerías utilizadas son:

- **Frameworks y Plataformas**
  - ASP.NET Core 8: Para la creación de la API web.
  - Entity Framework Core 8: ORM para la interacción con la base de datos.
  - Microsoft.ML: Para las funcionalidades de Machine Learning.

- **Bases de Datos**
  - SQL Server: Como motor de base de datos relacional.

- **Herramientas y Librerías**
  - **Swagger (Swashbuckle)**: Para la documentación interactiva de la API.
  - **AutoMapper**: Para el mapeo de objetos entre capas.
  - **FluentValidation**: Para la validación de datos de entrada.
  - **Serilog**: Para un registro de logs estructurado.
  - **Autofac**: Como contenedor de Inversión de Control (IoC) para la inyección de dependencias.

## Estructura del Proyecto

El proyecto está organizado en una solución de Visual Studio (`.sln`) que contiene varios proyectos, cada uno con una responsabilidad específica, siguiendo los principios de la Arquitectura Limpia:

- `DinsidesBack.sln`: Archivo de la solución que agrupa todos los proyectos.

- **Domain/**: El núcleo de la aplicación. Contiene las entidades del negocio, enums y la lógica de dominio más pura. No tiene dependencias de otras capas del proyecto.

- **Application/**: Contiene la lógica de la aplicación y los casos de uso. Orquesta el flujo de datos entre la capa de presentación y la de infraestructura. Aquí se definen DTOs, validaciones (FluentValidation), y se utiliza AutoMapper para los mapeos.

- **Infraestructure/**: Implementa los detalles técnicos y las dependencias externas. Se encarga del acceso a datos (repositorios con Entity Framework Core), configuración de la base de datos y la implementación de servicios externos.

- **DinsidesBack/**: Es el punto de entrada de la aplicación. Este proyecto ASP.NET Core expone la API REST, configura los middlewares, la inyección de dependencias y maneja las peticiones HTTP.

- **MLModel/**: Proyecto dedicado a los modelos de Machine Learning, su entrenamiento y las predicciones, utilizando `Microsoft.ML`.

## Guía de Inicio Rápido

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) o [Visual Studio Code](https://code.visualstudio.com/)
- Un motor de base de datos SQL Server (por ejemplo, SQL Server Express).

### Instalación

1. Clona el repositorio en tu máquina local:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   ```
2. Abre la solución `DinsidesBack.sln` con Visual Studio.
3. Restaura las dependencias de NuGet. Visual Studio debería hacerlo automáticamente al abrir la solución. Si no, haz clic derecho en la solución en el Explorador de Soluciones y selecciona "Restaurar paquetes NuGet".

### Configuración

La configuración principal de la aplicación se encuentra en el archivo `DinsidesBack/appsettings.json`. Deberás configurar tu propia cadena de conexión y clave secreta.

Crea un archivo `appsettings.Development.json` dentro del proyecto `DinsidesBack` para sobrescribir la configuración para tu entorno local. Este archivo no debe ser subido al control de versiones.

**Ejemplo de `appsettings.Development.json`:**

```json
{
  "ConnectionStrings": {
    "DbConnection": "Data Source=TU_SERVIDOR_SQL;Initial Catalog=NOMBRE_BASE_DE_DATOS;User Id=TU_USUARIO;Password=TU_CONTRASEÑA;Integrated Security=False;TrustServerCertificate=True"
  },
  "security": {
    "JwtSecretKey": "UNA_CLAVE_SECRETA_SUPER_SEGURA_Y_LARGA_AQUI"
  }
}
```

**Importante:**
- Reemplaza los valores de la cadena de conexión con tus propias credenciales de SQL Server.
- Genera una nueva clave secreta segura para `JwtSecretKey`.

## Cómo Ejecutar el Proyecto

Puedes ejecutar la aplicación de las siguientes maneras:

- **Desde Visual Studio:**
  1. Asegúrate de que `DinsidesBack` sea el proyecto de inicio.
  2. Presiona `F5` o el botón de "Iniciar" para compilar y ejecutar el proyecto.

- **Desde la línea de comandos:**
  Navega al directorio del proyecto `DinsidesBack` y ejecuta el siguiente comando:
  ```bash
  dotnet watch run
  ```
La API estará disponible en la URL que se muestra en la consola (generalmente `https://localhost:XXXX` y `http://localhost:YYYY`).

## Endpoints de la API

La API está documentada utilizando Swagger, lo que proporciona una interfaz de usuario interactiva para explorar y probar los endpoints. Una vez que la aplicación esté en ejecución, puedes acceder a la documentación de Swagger en la ruta `/swagger`.

A continuación se presenta un resumen de los principales endpoints agrupados por controlador.

### AuthController
| Método | Ruta                | Descripción                               |
|--------|---------------------|-------------------------------------------|
| POST   | `/api/Auth/Login`   | Autentica a un usuario y devuelve un token JWT. |

### EscuelaController
| Método | Ruta                | Descripción                               |
|--------|---------------------|-------------------------------------------|
| POST   | `/api/Escuela`      | Crea una nueva escuela.                   |
| PUT    | `/api/Escuela/{id}` | Actualiza la información de una escuela.  |

### CursoController
| Método | Ruta                      | Descripción                                     |
|--------|---------------------------|-------------------------------------------------|
| GET    | `/api/Curso/{id}`         | Obtiene un curso por su ID.                     |
| GET    | `/api/Curso/materia/{id}` | Obtiene la lista de cursos de una materia.      |
| GET    | `/api/Curso/leccion/{id}` | Obtiene las lecciones de un curso específico.   |
| PUT    | `/api/Curso/{id}`         | Actualiza un curso y sus lecciones.             |
| GET    | `/api/Curso/pregunta/{id}`| Obtiene todas las preguntas de una materia.     |

### GradoController
| Método | Ruta                | Descripción                               |
|--------|---------------------|-------------------------------------------|
| GET    | `/api/Grado`        | Obtiene todos los grados disponibles.     |
| GET    | `/api/Grado/{id}`   | Obtiene un grado específico por su ID.    |

### MateriaController
| Método | Ruta                      | Descripción                               |
|--------|---------------------------|-------------------------------------------|
| GET    | `/api/Materia`            | Obtiene todas las materias.               |
| GET    | `/api/Materia/{id}`       | Obtiene una materia por su ID.            |
| POST   | `/api/Materia`            | Crea una nueva materia con sus cursos.    |
| PUT    | `/api/Materia/{id}`       | Actualiza una materia y sus cursos.       |
| DELETE | `/api/Materia/{id}`       | Desactiva una materia.                    |
| DELETE | `/api/Materia/curso/{id}` | Desactiva un curso específico.            |
| DELETE | `/api/Materia/leccion/{id}`| Desactiva una lección específica.         |

### PreguntaController
| Método | Ruta                                  | Descripción                                                                 |
|--------|---------------------------------------|-----------------------------------------------------------------------------|
| GET    | `/api/Pregunta`                       | Obtiene todas las preguntas.                                                |
| GET    | `/api/Pregunta/{id}`                  | Obtiene una pregunta por su ID.                                             |
| POST   | `/api/Pregunta`                       | Crea una nueva pregunta con sus respuestas.                                 |
| PUT    | `/api/Pregunta/{id}`                  | Actualiza una pregunta.                                                     |
| DELETE | `/api/Pregunta/{id}`                  | Desactiva una pregunta.                                                     |
| GET    | `/api/Pregunta/all`                   | Obtiene una lista paginada de preguntas.                                    |
| GET    | `/api/Pregunta/materia/{id}`          | Obtiene todas las preguntas de una materia.                                 |
| POST   | `/api/Pregunta/question`              | Obtiene un conjunto de preguntas según ciertos criterios.                   |
| POST   | `/api/Pregunta/respuesta`             | Guarda la respuesta de un usuario a una pregunta.                           |
| GET    | `/api/Pregunta/respuesta/all/{id}`    | Obtiene todas las respuestas de un usuario.                                 |
| GET    | `/api/Pregunta/progresso`             | Obtiene el progreso de los estudiantes.                                     |

#### Endpoints de Test Adaptativo
| Método | Ruta                                          | Descripción                                                                 |
|--------|-----------------------------------------------|-----------------------------------------------------------------------------|
| GET    | `/api/Pregunta/iniciar-sesion-adaptativa`     | Inicia un test adaptativo para un usuario en un curso y devuelve la primera pregunta. |
| POST   | `/api/Pregunta/siguiente-pregunta-adaptativa` | Procesa la respuesta del usuario y devuelve la siguiente pregunta adaptativa. |
| POST   | `/api/Pregunta/reiniciar/{idUsuario}/{idCurso}` | Reinicia el progreso de un test adaptativo para un usuario en un curso.     |

### Gestión de Estudiantes
*Nota: Los controladores `StudensController`, `ComunicacionController`, `MatematicaController`, `MisLogrosController`, `RankinController` y `ReportsController` gestionan las operaciones CRUD para los estudiantes.*

| Método | Ruta                      | Descripción                               |
|--------|---------------------------|-------------------------------------------|
| GET    | `/api/[controller]`       | Obtiene todos los estudiantes.            |
| GET    | `/api/[controller]/{id}`  | Obtiene un estudiante por su ID.          |
| POST   | `/api/[controller]`       | Crea un nuevo estudiante.                 |
| PUT    | `/api/[controller]/{id}`  | Actualiza la información de un estudiante.|
| DELETE | `/api/[controller]/{id}`  | Desactiva un estudiante.                  |
| GET    | `/api/[controller]/all`   | Obtiene una lista paginada de estudiantes.|

### UsuarioController
| Método | Ruta                | Descripción                               |
|--------|---------------------|-------------------------------------------|
| GET    | `/api/Usuario`      | Obtiene todos los usuarios del sistema.   |
| GET    | `/api/Usuario/{id}` | Obtiene un usuario por su ID.             |
| POST   | `/api/Usuario`      | Crea un nuevo usuario con un rol.         |
| PUT    | `/api/Usuario/{id}` | Actualiza el rol de un usuario.           |

