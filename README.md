# Project .NET

Projeto de agenda com API .NET e front-end web, pensado para demonstrar boas práticas de API, autenticação e mensageria em um fluxo completo ponta a ponta.

## Destaques
- Backend em **.NET 8** com **ASP.NET Core**.
- Persistência com **Entity Framework Core** e **SQLite**.
- **JWT** para autenticação e autorização de endpoints.
- **CQRS** com handlers dedicados para comandos e consultas.
- **AutoMapper** para mapeamentos e **FluentValidation** para validações.
- **RabbitMQ** para mensageria (container `rabbitmq`).
- **Swagger** para documentação da API.
- Front-end em **Vue 3 + Vite** com **PrimeVue**.
- **Dockerização** completa via `docker-compose` (API, frontend e RabbitMQ).

## Instruções rápidas

dotnet ef migrations add InitialCreate -p Agenda.Api -s Agenda.Api

dotnet ef database update -p Agenda.Api -s Agenda.Api

docker-compose up --build

http://localhost:5130/swagger

http://localhost:15672/#/queues

http://localhost:5173/
