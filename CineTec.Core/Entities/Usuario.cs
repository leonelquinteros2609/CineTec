using System;
using System.Collections.Generic;

namespace CineTec.Core.Entities;

public partial class Usuario: BaseEntity
{

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }
}