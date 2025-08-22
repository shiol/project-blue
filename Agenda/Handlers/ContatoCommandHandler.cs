using Agenda.Data;
using Agenda.Domain.Commands;
using Agenda.Domain.Entities;
using Agenda.Domain.Events;
using Agenda.Domain.Queries;
using Agenda.Infra.Messaging;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Handlers;

public class ContatoCommandHandler
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IMessagePublisher _publisher;

    public ContatoCommandHandler(AppDbContext db, IMapper mapper, IMessagePublisher publisher)
    {
        _db = db;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<Contato> Handle(CreateContatoCommand cmd)
    {
        var contato = _mapper.Map<Contato>(cmd);
        _db.Contatos.Add(contato);
        await _db.SaveChangesAsync();

        var @event = new ContatoCriadoEvent(contato.Id, contato.Nome, contato.Email, contato.Telefone, DateTime.UtcNow);
        _publisher.Publish("contatos.criados", @event);

        return contato;
    }

    public async Task<Contato?> Handle(UpdateContatoCommand cmd)
    {
        var contato = await _db.Contatos.FindAsync(cmd.Id);
        if (contato == null) return null;
        _mapper.Map(cmd, contato);
        await _db.SaveChangesAsync();
        return contato;
    }

    public async Task<bool> Handle(DeleteContatoCommand cmd)
    {
        var contato = await _db.Contatos.FindAsync(cmd.Id);
        if (contato == null) return false;
        _db.Contatos.Remove(contato);
        await _db.SaveChangesAsync();
        return true;
    }
}

public class ContatoQueryHandler
{
    private readonly AppDbContext _db;
    public ContatoQueryHandler(AppDbContext db) => _db = db;

    public Task<List<Contato>> Handle(GetAllContatosQuery _) =>
        _db.Contatos.AsNoTracking().ToListAsync();

    public Task<Contato?> Handle(GetContatoByIdQuery q) =>
        _db.Contatos.AsNoTracking().FirstOrDefaultAsync(c => c.Id == q.Id);
}
