# BookshopApi

Backend for the Paper & Forest bookshop (Software Engineering project).

A small ASP.NET Core Web API that serves the book catalogue and stores orders.

## Run
1. Open BookshopApi.csproj in Visual Studio.
2. Press Ctrl+F5.
3. Open http://localhost:5000

## Endpoints
| Method | Path | What it does |
|---|---|---|
| GET | /api/books | Returns the 8 books |
| POST | /api/orders | Saves an order and returns its number (PF-0001) |
| GET | /api/orders | Returns all saved orders |

## How the front end uses it
- wwwroot/index.html loads the books with fetch("/api/books").
- On checkout it sends the order with fetch("/api/orders", POST).

## Where orders are stored
orders.json, next to the running app (bin/Debug/net8.0).

## Stack
.NET 8, minimal APIs, no database.
