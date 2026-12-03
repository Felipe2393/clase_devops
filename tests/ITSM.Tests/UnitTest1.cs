
using ITSM.Domain.Entities;

namespace ITSM.Tests;

public class IncidenciaTests
{
    [Fact]
    public void NuevaIncidencia_DebeIniciarEnEstadoAbierto()
    {
        // Arrange
        var incidencia = new Incidencia
        {
            Codigo = "INC-TEST-001",
            Titulo = "Equipo no enciende",
            Descripcion = "El equipo no inicia",
            Prioridad = "Alta"
        };

        // Assert
        Assert.Equal("Abierto", incidencia.Estado);
    }
}
