# Intramural Sports Management Service

## Competency

This project demonstrates my ability to build a database-backed web service using ASP.NET Core Web API, Entity Framework Core, SQL Server LocalDB, and Swagger. It shows my understanding of API routing, CRUD operations, database relationships, JSON request/response bodies, and testing web service endpoints.

## Context

This project was completed as part of my Web Services final project. The goal was to design and build a practical web service that could manage intramural sports leagues. The service was created to help organize sports, teams, players, games, scores, and standings in one centralized system.

## Action

I designed and built an ASP.NET Core Web API for an intramural sports management system. I created models for Sports, Teams, Players, Games, and Standings. I used Entity Framework Core to connect the models to a SQL Server LocalDB database.

I created API controllers for each main part of the application and added CRUD operations so users can create, view, update, and delete records. I also added custom endpoints to make the service more realistic, including:

- Viewing a team roster
- Viewing upcoming games
- Viewing completed games
- Viewing games by sport
- Entering a final game score
- Automatically updating team standings after a score is entered

I tested the API using Swagger and used JSON request bodies to create and update data.

## Result

The final project successfully provides a working web service for managing intramural sports. The API can create sports, add teams to sports, add players to teams, schedule games, enter game scores, and update standings automatically.

The project demonstrates how multiple database tables can work together through relationships. It also shows how a web service can be tested through Swagger and expanded with custom routes beyond basic CRUD operations.

## Reflection

This project helped me improve my skills with ASP.NET Core Web API, Entity Framework Core, SQL Server, Swagger testing, and database relationships. It also helped me better understand how controllers, models, DTOs, and the database context work together in a real web service.

If I continued working on this project, I would improve it by adding user authentication, a front-end interface, admin roles, referee access, and more advanced standings features such as ties, playoff brackets, and team statistics.