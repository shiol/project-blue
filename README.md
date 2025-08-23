dotnet ef migrations add InitialCreate -p Agenda.Api -s Agenda.Api

dotnet ef database update -p Agenda.Api -s Agenda.Api

docker-compose up --build

https://localhost:5130/swagger

http://localhost:15672/#/queues

http://localhost:5173/