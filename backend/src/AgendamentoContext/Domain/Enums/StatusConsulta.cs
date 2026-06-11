namespace VetBook.AgendamentoContext.Domain.Enums;

public enum StatusConsulta
{
    Agendada   = 1, // Consulta criada, aguardando confirmação
    Confirmada = 2, // Confirmada pela clínica ou veterinário
    Cancelada  = 3, // Cancelada pelo dono ou pelo administrador
    Finalizada = 4  // Atendimento concluído
}
