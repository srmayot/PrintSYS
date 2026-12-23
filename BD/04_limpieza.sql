USE PRINTER;
GO

-- Limpieza de objetos viejos que la app ya no usa

-- Sistema de usuarios con contraseña que nunca se usó
-- (reemplazado por TB_ReclamadoPor + usuario de Windows)
DROP PROCEDURE IF EXISTS SP_INSERTAR_USUARIO, SP_BAJA_USUARIO, SP_LISTAR_USUARIOS;
DROP TABLE IF EXISTS TB_USUARIO;

-- Reemplazado por SP_CAMBIAR_ACTIVO_SUCURSAL (activa y desactiva)
DROP PROCEDURE IF EXISTS SP_BAJA_SUCURSAL;

-- Tabla vacía sin uso
DROP TABLE IF EXISTS TB_DIAS_ATRASOSojO;
GO