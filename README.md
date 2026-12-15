# Synonpsis
 For my Final Project, I decided to make a Todo list. It uses a simple Api and has 4 functions : reading todos, creating todos, updating todos and deleitng todos. Along with each todo, the date it was created is automatically added.
 
# Tech used

I used the following,
ASP.NET Core Web API with controllers
Entity Framework Core with migrations
PostgreSQL 17 in Docker
xUnit for tests
Swagger UI for testing the API

# Project structure

TodoApiProject/
├── TodoApi/
│   ├── Controllers/TodoController.cs   endpoints
│   ├── Models/TodoItem.cs              what a todo looks like
│   ├── Data/                           AppDbContext and the repository
│   ├── Migrations/                     database building plans
│   └── Program.cs                      app setup
├── TodoApi.Tests/                      xUnit tests with a fake repository
├── Dockerfile
├── docker-compose.yaml
└── .env.example                        copy to .env and set your password