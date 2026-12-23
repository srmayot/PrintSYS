USE PRINTER;
GO

-- Lista las sucursales activas para el combo "Sucursal".
-- @IdIncluir (opcional): agrega también esa sucursal aunque esté inactiva,
-- para poder mostrarla al editar un reclamo viejo.
ALTER PROCEDURE SP_LISTAR_SUCURSALES
    @IdIncluir int = NULL
AS
BEGIN
    SELECT IdSuc, Sucursal
    FROM TB_SUCURSAL
    WHERE activo = 1 OR IdSuc = @IdIncluir
    ORDER BY Sucursal;
END
GO

-- Lista TODAS las sucursales (activas e inactivas) para la pantalla de administración.
CREATE PROCEDURE SP_LISTAR_TODAS_SUCURSALES
AS
BEGIN
    SELECT IdSuc, Sucursal, activo AS Activo
    FROM TB_SUCURSAL
    ORDER BY activo DESC, Sucursal;
END
GO

-- Agrega una sucursal y devuelve su Id. Avisa si el nombre ya existe.
ALTER PROCEDURE SP_INSERTAR_SUCURSAL
    @Sucursal varchar(50)
AS
BEGIN
    -- Existe pero desactivada: conviene activarla en vez de crearla de nuevo
    IF EXISTS (SELECT 1 FROM TB_SUCURSAL WHERE Sucursal = @Sucursal AND activo = 0)
        THROW 50002, 'Esa sucursal ya existe pero está desactivada. Buscala en la lista y activala.', 1;

    IF EXISTS (SELECT 1 FROM TB_SUCURSAL WHERE Sucursal = @Sucursal)
        THROW 50001, 'Ya existe una sucursal con ese nombre.', 1;

    INSERT INTO TB_SUCURSAL (Sucursal, activo)
    OUTPUT INSERTED.IdSuc
    VALUES (@Sucursal, 1);
END
GO

-- Activa (1) o desactiva (0) una sucursal. Es baja lógica: no se borra nada.
CREATE PROCEDURE SP_CAMBIAR_ACTIVO_SUCURSAL
    @IdSuc int,
    @Activo bit
AS
BEGIN
    UPDATE TB_SUCURSAL SET activo = @Activo WHERE IdSuc = @IdSuc;
END
GO