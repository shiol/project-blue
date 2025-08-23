dotnet ef migrations add InitialCreate -p Agenda.Api -s Agenda.Api

dotnet ef database update -p Agenda.Api -s Agenda.Api

https://localhost:5001/swagger

http://localhost:15672/#/queues

http://localhost:5173/