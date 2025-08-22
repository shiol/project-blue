namespace Agenda.Domain.Events;

public record ContatoCriadoEvent(int Id, string Nome, string Email, string Telefone, DateTime CriadoEm);
