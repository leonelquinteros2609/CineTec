-- ============================================================================
-- CineTec - Script de creación de base de datos y datos semilla (MySQL 8.x)
-- Base de datos: cinetec_db
-- Compatible con EF Core (CineTecContext) y consultas Dapper (ReservaRepository)
-- ATENCIÓN: Elimina y recrea las tablas; usar solo en entorno de desarrollo.
-- ============================================================================

CREATE DATABASE IF NOT EXISTS cinetec_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE cinetec_db;

DROP TABLE IF EXISTS pagos;
DROP TABLE IF EXISTS entradas;
DROP TABLE IF EXISTS compras;
DROP TABLE IF EXISTS funciones;
DROP TABLE IF EXISTS butacas;
DROP TABLE IF EXISTS salas;
DROP TABLE IF EXISTS peliculas;
DROP TABLE IF EXISTS usuarios;

-- 1. Tabla: usuarios
CREATE TABLE usuarios (
    id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    rol VARCHAR(20) NOT NULL DEFAULT 'Cliente',
    fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Tabla: peliculas
CREATE TABLE peliculas (
    id INT NOT NULL AUTO_INCREMENT,
    titulo VARCHAR(150) NOT NULL,
    sinopsis TEXT NULL,
    duracion_min INT NOT NULL,
    clasificacion VARCHAR(20) NOT NULL,
    genero VARCHAR(50) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Activa',
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Tabla: salas
CREATE TABLE salas (
    id INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    filas INT NOT NULL,
    columnas INT NOT NULL,
    capacidad INT NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. Tabla: butacas
CREATE TABLE butacas (
    id INT NOT NULL AUTO_INCREMENT,
    sala_id INT NOT NULL,
    fila VARCHAR(5) NOT NULL,
    columna INT NOT NULL,
    codigo VARCHAR(10) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_butacas_sala_codigo (sala_id, codigo),
    KEY FK_butacas_salas (sala_id),
    CONSTRAINT FK_butacas_salas FOREIGN KEY (sala_id) REFERENCES salas (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Tabla: funciones
CREATE TABLE funciones (
    id INT NOT NULL AUTO_INCREMENT,
    pelicula_id INT NOT NULL,
    sala_id INT NOT NULL,
    fecha_hora_inicio DATETIME NOT NULL,
    fecha_hora_fin DATETIME NOT NULL,
    precio_base DECIMAL(10, 2) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Activa',
    PRIMARY KEY (id),
    KEY FK_funciones_peliculas (pelicula_id),
    KEY FK_funciones_salas (sala_id),
    CONSTRAINT FK_funciones_peliculas FOREIGN KEY (pelicula_id) REFERENCES peliculas (id),
    CONSTRAINT FK_funciones_salas FOREIGN KEY (sala_id) REFERENCES salas (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 6. Tabla: compras (reservas)
CREATE TABLE compras (
    id INT NOT NULL AUTO_INCREMENT,
    usuario_id INT NOT NULL,
    funcion_id INT NOT NULL,
    fecha_compra DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_expiracion DATETIME NOT NULL,
    total DECIMAL(10, 2) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    PRIMARY KEY (id),
    KEY FK_compras_usuarios (usuario_id),
    KEY FK_compras_funciones (funcion_id),
    CONSTRAINT FK_compras_usuarios FOREIGN KEY (usuario_id) REFERENCES usuarios (id),
    CONSTRAINT FK_compras_funciones FOREIGN KEY (funcion_id) REFERENCES funciones (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 7. Tabla: entradas
CREATE TABLE entradas (
    id INT NOT NULL AUTO_INCREMENT,
    compra_id INT NOT NULL,
    funcion_id INT NOT NULL,
    butaca_id INT NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    codigo_unico VARCHAR(64) NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'Reservada',
    PRIMARY KEY (id),
    UNIQUE KEY uq_entradas_codigo_unico (codigo_unico),
    KEY FK_entradas_compras (compra_id),
    KEY FK_entradas_funciones (funcion_id),
    KEY FK_entradas_butacas (butaca_id),
    CONSTRAINT FK_entradas_compras FOREIGN KEY (compra_id) REFERENCES compras (id) ON DELETE CASCADE,
    CONSTRAINT FK_entradas_funciones FOREIGN KEY (funcion_id) REFERENCES funciones (id),
    CONSTRAINT FK_entradas_butacas FOREIGN KEY (butaca_id) REFERENCES butacas (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 8. Tabla: pagos
CREATE TABLE pagos (
    id INT NOT NULL AUTO_INCREMENT,
    compra_id INT NOT NULL,
    monto DECIMAL(10, 2) NOT NULL,
    metodo_pago VARCHAR(30) NOT NULL,
    fecha_pago DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    estado VARCHAR(20) NOT NULL DEFAULT 'Completado',
    PRIMARY KEY (id),
    KEY FK_pagos_compras (compra_id),
    CONSTRAINT FK_pagos_compras FOREIGN KEY (compra_id) REFERENCES compras (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================================================
-- DATOS SEMILLA (un usuario por rol, películas, salas, butacas y funciones)
-- Nota: PasswordService migra automáticamente contraseñas iniciales a PBKDF2
--       la primera vez que cada usuario inicia sesión en /api/auth/login.
-- ============================================================================

INSERT INTO usuarios (nombre, email, password_hash, rol) VALUES
('Administrador CineTec', 'admin@cinetec.com', 'Admin123!', 'Administrador'),
('Taquillero Central', 'taquilla@cinetec.com', 'Taquilla123!', 'Taquillero'),
('Cliente Frecuente', 'cliente@cinetec.com', 'Cliente123!', 'Cliente');

INSERT INTO peliculas (titulo, sinopsis, duracion_min, clasificacion, genero, estado) VALUES
('Inception', 'Un ladrón que roba secretos corporativos a través del uso de la tecnología de compartir sueños.', 148, 'PG-13', 'Ciencia Ficción', 'Activa'),
('Interstellar', 'Un equipo de exploradores viaja a través de un agujero de gusano en el espacio en un intento por asegurar la supervivencia de la humanidad.', 169, 'PG-13', 'Aventura', 'Activa'),
('El Viaje de Chihiro', 'Una niña de diez años queda atrapada en un mundo gobernado por dioses, brujas y espíritus.', 125, 'ATP', 'Animación', 'Activa'),
('Cinta Retirada', 'Película fuera de cartelera para pruebas de filtrado por estado.', 105, '+13', 'Drama', 'Inactiva');

INSERT INTO salas (nombre, filas, columnas, capacidad) VALUES
('Sala 1 - Principal', 4, 5, 20),
('Sala 2 - VIP', 3, 4, 12);

-- Butacas Sala 1 (4 filas x 5 columnas = 20)
INSERT INTO butacas (sala_id, fila, columna, codigo) VALUES
(1, 'A', 1, 'A1'), (1, 'A', 2, 'A2'), (1, 'A', 3, 'A3'), (1, 'A', 4, 'A4'), (1, 'A', 5, 'A5'),
(1, 'B', 1, 'B1'), (1, 'B', 2, 'B2'), (1, 'B', 3, 'B3'), (1, 'B', 4, 'B4'), (1, 'B', 5, 'B5'),
(1, 'C', 1, 'C1'), (1, 'C', 2, 'C2'), (1, 'C', 3, 'C3'), (1, 'C', 4, 'C4'), (1, 'C', 5, 'C5'),
(1, 'D', 1, 'D1'), (1, 'D', 2, 'D2'), (1, 'D', 3, 'D3'), (1, 'D', 4, 'D4'), (1, 'D', 5, 'D5');

-- Butacas Sala 2 (3 filas x 4 columnas = 12)
INSERT INTO butacas (sala_id, fila, columna, codigo) VALUES
(2, 'A', 1, 'A1'), (2, 'A', 2, 'A2'), (2, 'A', 3, 'A3'), (2, 'A', 4, 'A4'),
(2, 'B', 1, 'B1'), (2, 'B', 2, 'B2'), (2, 'B', 3, 'B3'), (2, 'B', 4, 'B4'),
(2, 'C', 1, 'C1'), (2, 'C', 2, 'C2'), (2, 'C', 3, 'C3'), (2, 'C', 4, 'C4');

-- Funciones futuras relativas a la fecha de ejecución
INSERT INTO funciones (pelicula_id, sala_id, fecha_hora_inicio, fecha_hora_fin, precio_base, estado) VALUES
(1, 1, DATE_ADD(NOW(), INTERVAL 2 HOUR), DATE_ADD(NOW(), INTERVAL 268 MINUTE), 35.00, 'Activa'),
(2, 1, DATE_ADD(NOW(), INTERVAL 6 HOUR), DATE_ADD(NOW(), INTERVAL 529 MINUTE), 40.00, 'Activa'),
(3, 2, DATE_ADD(NOW(), INTERVAL 3 HOUR), DATE_ADD(NOW(), INTERVAL 305 MINUTE), 45.00, 'Activa'),
(1, 2, DATE_ADD(NOW(), INTERVAL 28 HOUR), DATE_ADD(NOW(), INTERVAL 1828 MINUTE), 45.00, 'Activa');
