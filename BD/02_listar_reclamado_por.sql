USE PRINTER;
GO

-- Lista los reclamadores activos para el combo "Reclamado Por".
-- @IdIncluir (opcional): agrega también a esa persona aunque esté inactiva,
-- para poder mostrarla al editar un reclamo viejo.
ALTER PROCEDURE SP_LISTAR_RECLAMADO_POR
    @IdIncluir int = NULL
AS
BEGIN
    SELECT IdReclamadoPor, ReclamadoPor
    FROM TB_ReclamadoPor
    WHERE Activo = 1 OR IdReclamadoPor = @IdIncluir
    ORDER BY ReclamadoPor;
END
GO