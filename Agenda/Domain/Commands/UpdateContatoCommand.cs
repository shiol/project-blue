namespace Agenda.Domain.Commands;

public record UpdateContatoCommand(int Id, string Nome, string Email, string Telefone);
