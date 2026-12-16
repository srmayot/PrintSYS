-- =============================================
-- 01_usuarios.sql
-- Convierte TB_ReclamadoPor en la tabla de usuarios del sistema.
-- Ejecutado en la BD local el 2026-12-15.
-- =============================================
USE PRINTER;
GO

-- Columnas nuevas: usuario de Windows, rol admin y baja lógica
ALTER TABLE TB_ReclamadoPor ADD
    UsuarioWindows varchar(100) NULL,
    EsAdmin bit NOT NULL CONSTRAINT DF_ReclamadoPor_EsAdmin DEFAULT 0,
    Activo  bit NOT NULL CONSTRAINT DF_ReclamadoPor_Activo  DEFAULT 1;
GO

-- Un mismo usuario de Windows no puede estar en dos filas
CREATE UNIQUE INDEX UX_ReclamadoPor_UsuarioWindows
    ON TB_ReclamadoPor(UsuarioWindows)
    WHERE UsuarioWindows IS NOT NULL;
GO