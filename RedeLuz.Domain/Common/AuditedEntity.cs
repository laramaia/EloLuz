namespace RedeLuz.Domain.Common;
public class AuditedEntity : Entity
{
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
    public string AtualizadoPor { get; set; } = string.Empty;
}