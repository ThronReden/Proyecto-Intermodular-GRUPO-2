Usuarios:
  id_usuario (PK)
  Nombre (NOT NULL)
  Email (UNIQUE, NOT NULL)
  Contrasena (NOT NULL)
  chk_email (Email debe contener @)
  chk_nombre (longitud mínima de 2 caracteres)
  chk_contrasena (mínimo 8 caracteres y al menos una mayúscula)

Visitantes:
  id_visitante (PK)
  usuario_id (FK → Usuarios) (UNIQUE, NOT NULL)
  Apellidos (NOT NULL)

Jurados:
  id_jurados (PK)
  visitante_id (FK → Visitantes) (UNIQUE, NOT NULL)

Empresas:
  id_empresa (PK)
  usuario_id (FK → Usuarios) (UNIQUE, NOT NULL)
  centro_id (NOT NULL)
  descripcion (opcional)
  telefono (opcional)
  logo_dir (opcional)
  video_dir (opcional)
  enlace_meet (opcional)

Categorías:
  id_categoria (PK)
  identificador (ENUM: PITCH / BEHIND / SPOT / SOCIO) (UNIQUE, NOT NULL)
  nombre (NOT NULL)
  hashtag (NOT NULL)
  tipo_evaluacion (ENUM: METRICAS / JURADO) (NOT NULL)
  Categorías insertadas inicialmente:
  PITCH → Elevator Pitch Comercial (#PitchLSBM2027) → METRICAS
  BEHIND → Behind the Scenes (#BehindLSBM2027) → JURADO
  SPOT → Spot Comercial (#SpotLSBM2027) → JURADO
  SOCIO → Recomienda a tu socio (#SOCIOLSBM2027) → JURADO

Participaciones:
  id_participacion (PK)
  empresa_id (FK → Empresas) (NOT NULL)
  categoria_id (FK → Categorías) (NOT NULL)
  UNIQUE (empresa_id, categoria_id)

Publicaciones:
  id_publicacion (PK)
  plataforma (ENUM: INSTAGRAM / TIKTOK) (NOT NULL)
  url_video (NOT NULL)
  participacion_id (FK → Participaciones) (NOT NULL)
  UNIQUE (participacion_id, plataforma)

Evaluaciones:
  id_evaluacion (PK)
  participacion_id (FK → Participaciones) (NOT NULL)
  jurado_id (FK → Jurados) (NOT NULL)
  nota_mensaje (DECIMAL 4,2; entre 0 y 10)
  nota_creatividad (DECIMAL 4,2; entre 0 y 10)
  nota_audiovisual (DECIMAL 4,2; entre 0 y 10)
  nota_final (generada automáticamente: 40% mensaje + 40% creatividad + 20% audiovisual)
  UNIQUE (participacion_id, jurado_id)

Catálogos:
  id_catalogo (PK)
  empresa_id (FK → Empresas) (NOT NULL)
  nombre (NOT NULL)

Productos:
  id_producto (PK, identificador interno de la BBDD)
  catalogo_id (FK → Catálogos) (NOT NULL)
  nombre (NOT NULL)
  foto_dir (ruta o dirección de la fotografía del artículo)
  precio (DECIMAL 10,2; NOT NULL)
  referencia (VARCHAR 50, UNIQUE, NOT NULL)

