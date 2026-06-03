# AmazonApi

A modern **RESTful Web API** built with **ASP.NET Core** for managing an e-commerce platform inspired by Amazon.

## 📋 Overview

AmazonApi is a clean, scalable backend application that provides essential e-commerce functionalities including product management, category organization, and user authentication.

This project follows **Clean Architecture** principles with proper separation of concerns using:
- Controllers
- Services
- Repositories
- DTOs
- Entity Framework Core

## ✨ Features

- **Authentication & Authorization** (`AuthController`)
- **Product Management** (`ProductsController`)
  - CRUD operations for products
  - Search and filtering capabilities
- **Category Management** (`CategoryController`)
  - Hierarchical or flat category system
- **RESTful API Design** with proper HTTP methods and status codes
- **Entity Framework Core** with migrations support
- **Repository Pattern** for data access abstraction
- **DTOs** for clean data transfer
- **Middleware** for custom request handling
- **Database Seeding** support

## 🛠 Tech Stack

- **Framework**: ASP.NET Core 8 (or latest)
- **Language**: C#
- **ORM**: Entity Framework Core
- **Database**: SQL Server / PostgreSQL / SQLite (configurable)
- **Architecture**: Clean Architecture + Repository Pattern

## 📁 Project Structure
