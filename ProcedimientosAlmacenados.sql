USE [CasoEstudioJN]
GO

CREATE PROCEDURE [dbo].[ConsultarCasas]
AS
BEGIN

    SELECT 
        IdCasa,
        DescripcionCasa,
        PrecioCasa,
        UsuarioAlquiler,
        FechaAlquiler,
        CASE 
            WHEN UsuarioAlquiler IS NULL THEN 'Disponible'
            ELSE 'Reservada'
        END AS Estado
    FROM dbo.CasasSistema
    WHERE PrecioCasa BETWEEN 115000 AND 180000
    ORDER BY 
        CASE 
            WHEN UsuarioAlquiler IS NULL THEN 0
            ELSE 1
        END

END
GO

CREATE PROCEDURE [dbo].[ConsultarCasasDisponibles]
AS
BEGIN

    SELECT 
        IdCasa,
        DescripcionCasa,
        PrecioCasa
    FROM dbo.CasasSistema
    WHERE UsuarioAlquiler IS NULL

END
GO

CREATE PROCEDURE [dbo].[AlquilarCasa]
    @IdCasa BIGINT,
    @UsuarioAlquiler VARCHAR(30)
AS
BEGIN

    UPDATE dbo.CasasSistema
    SET UsuarioAlquiler = @UsuarioAlquiler,
        FechaAlquiler = GETDATE()
    WHERE IdCasa = @IdCasa

END
GO

CREATE PROCEDURE [dbo].[ObtenerPrecioCasa]
    @IdCasa BIGINT
AS
BEGIN

    SELECT 
        IdCasa,
        DescripcionCasa,
        PrecioCasa
    FROM dbo.CasasSistema
    WHERE IdCasa = @IdCasa

END
GO
