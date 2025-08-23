using Agenda.Data;
using Agenda.Domain.Commands;
using Agenda.Handlers;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ContatoCommandHandlerTests
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly ContatoCommandHandler _handler;

    public ContatoCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        _db = new AppDbContext(options);

        var config = new MapperConfiguration(cfg => cfg.AddProfile(new Agenda.Mappings.ContatoProfile()));
        _mapper = config.CreateMapper();

        _handler = new ContatoCommandHandler(_db, _mapper, new Moq.Mock<Agenda.Infra.Messaging.IMessagePublisher>().Object);
    }

    [Fact]
    public async Task CreateContatoCommand_ShouldAddContato()
    {
        var command = new CreateContatoCommand("Jose", "jose@teste.com", "123456789");
        var result = await _handler.Handle(command);

        result.Should().NotBeNull();
        result.Nome.Should().Be("Jose");
        (await _db.Contatos.CountAsync()).Should().Be(1);
    }
}
