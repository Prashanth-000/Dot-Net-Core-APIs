# 📚 Backend API

A RESTful API built with **ASP.NET Core 10** for managing a books library with full CRUD operations, Entity Framework Core integration, and SQL Server database.

---

## ✨ Features

- 📖 **Books Management** - Complete CRUD operations for books
- 🗄️ **Entity Framework Core** - Database-first approach with Code First migrations
- 🔄 **CORS Enabled** - Cross-Origin Resource Sharing configured
- 📡 **RESTful API** - Clean and intuitive API endpoints
- 🔍 **OpenAPI/Swagger** - Interactive API documentation
- 💾 **SQL Server** - Persistent data storage
- ⚡ **Async/Await** - Modern asynchronous operations

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or SQL Server Express
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or any preferred IDE

### Installation

1. **Clone the repository**
2. **Update Connection String**
   
	   Edit `appsettings.json` and update the connection string:
3. **Build the project**
4. **Run the migrations**

	   If using Code First, run the migrations to create the database schema:
	   ```bash
	   dotnet ef database update
	   ```
5. **Access the API**
   - API: `http://localhost:5168`
   - Swagger UI: `http://localhost:5168/swagger`

---

## 📋 API Endpoints

### Books

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/books` | Get all books |
| `GET` | `/api/books/{id}` | Get book by ID |
| `POST` | `/api/books` | Create a new book |
| `PUT` | `/api/books/{id}` | Update an existing book |
| `DELETE` | `/api/books/{id}` | Delete a book |

---

## 📦 Book Model

### Properties

- `Id`: Unique identifier for the book (integer)
- `Title`: Title of the book (string, required)
- `Author`: Author of the book (string, required)
- `PublishedYear`: Year the book was published (integer, optional)
- `Genre`: Genre of the book (string, optional)
- `Price`: Price of the book (decimal, optional)

---

## 🛠️ Technologies Used

- **Framework**: ASP.NET Core 10
- **Language**: C# 14.0
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **API Documentation**: OpenAPI/Swagger
- **Architecture**: MVC Pattern with Controllers

---

## 🗂️ Project Structure

---

## 🔧 Configuration

### CORS Policy

The API is configured with an open CORS policy allowing all origins:

> ⚠️ **Note**: For production, restrict CORS to specific origins.

---

## 📊 Database

The application uses **SQL Server** with Entity Framework Core migrations for schema management.

### Sample Data

The database is seeded with 5 sample books covering programming topics:
- The Silent Compiler
- Async Await Explained Like You're Human
- REST Without Regret
- The State of State
- Clean Code, Messy Reality

---

## 🧪 Testing

Use the included `Backend_api.http` file for testing endpoints with Visual Studio's HTTP client.

Example requests:

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

---

## 👨‍💻 Author

Built with ❤️ using ASP.NET Core

---

## 📞 Support

If you have any questions or run into issues, please open an issue in the repository.