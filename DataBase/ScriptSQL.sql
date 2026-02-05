-- ========================================
-- Script de ejemplo para el proyecto Minilogix_Backup
-- Crea base de datos, tablas y procedimientos almacenados
-- ========================================

-- Crear base de datos
CREATE DATABASE IF NOT EXISTS minilogix;
USE minilogix;

-- ========================================
-- Tablas
-- ========================================

-- Tabla empresa
CREATE TABLE IF NOT EXISTS empresa (
    id_empresa INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    rfc VARCHAR(13) NOT NULL,
    fecha_registro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- ========================================
-- Datos de ejemplo para la tabla empresa
-- ========================================
INSERT INTO empresa (nombre, rfc)
VALUES 
('Agencia Aduanal Ejemplo', 'AAA010101AAA'),
('Logística del Golfo SA de CV', 'LGO920315ABC'),
('Comercializadora Veracruzana SA de CV', 'CVS850421XYZ'),
('Importaciones del Sureste SA de CV', 'IMS990712DEF'),
('Servicios Aduanales del Puerto SA de CV', 'SAP010830GHI'),
('Transporte Internacional del Caribe SA de CV', 'TIC870604JKL'),
('Grupo Logístico Integral SA de CV', 'GLI940118MNO');


-- Tabla referencia
CREATE TABLE IF NOT EXISTS referencia (
    id_referencia INT AUTO_INCREMENT PRIMARY KEY,
    numero_referencia VARCHAR(50) NOT NULL,
    aduana VARCHAR(100) NOT NULL,
    tipo_trafico VARCHAR(50), -- AÉREO, MARÍTIMO, FRONTERIZO
    estatus VARCHAR(50),
    id_empresa INT,
    fecha_creacion DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_empresa
        FOREIGN KEY (id_empresa)
        REFERENCES empresa(id_empresa)
);

-- ========================================
-- Procedimientos almacenados
-- ========================================

-- SP para obtener todas las referencias
DELIMITER $$
CREATE PROCEDURE sp_referencia_obtener_todas()
BEGIN
    SELECT 
        r.id_referencia,
        r.numero_referencia,
        r.aduana,
        r.tipo_trafico,
        r.estatus,
        e.nombre AS empresa
    FROM referencia r
    INNER JOIN empresa e ON r.id_empresa = e.id_empresa;
END $$
DELIMITER ;

-- SP para insertar una referencia
DELIMITER $$
CREATE PROCEDURE sp_referencia_insertar(
    IN p_numero VARCHAR(50),
    IN p_aduana VARCHAR(100),
    IN p_tipo VARCHAR(50),
    IN p_estatus VARCHAR(50),
    IN p_id_empresa INT
)
BEGIN
    -- Inserta una nueva referencia y mantiene integridad referencial
    INSERT INTO referencia (
        numero_referencia,
        aduana,
        tipo_trafico,
        estatus,
        id_empresa,
        fecha_creacion
    )
    VALUES (
        p_numero,
        p_aduana,
        p_tipo,
        p_estatus,
        p_id_empresa,
        NOW()
    );
END $$
DELIMITER ;

-- ========================================
-- Fin del script
-- ========================================
