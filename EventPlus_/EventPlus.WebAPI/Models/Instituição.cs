using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EventPlus.WebAPI.Models;

[Table("Instituição")]
public partial class Instituição
{
    [Key]
    public Guid IdInstituição { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string NomeFatansia { get; set; } = null!;

    [Column("CNPJ")]
    [StringLength(14)]
    [Unicode(false)]
    public string Cnpj { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Endereco { get; set; } = null!;

    [InverseProperty("IdInstituiçãoNavigation")]
    public virtual ICollection<Evento> Eventos { get; set; } = new List<Evento>();
}
