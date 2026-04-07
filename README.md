# 🌍 Blocked Countries API

A .NET Core Web API that manages blocked countries and validates IP addresses using a third-party geolocation service.

---

## 🚀 Features

- Block a country permanently
- Temporarily block a country (with expiration)
- Get all blocked countries (with pagination & filtering)
- Lookup country information by IP address
- Check if a request is blocked based on IP
- Log blocked access attempts
- Background service to remove expired temporary blocks

---

## 🏗️ Tech Stack

- ASP.NET Core Web API (.NET 8)
- In-Memory Data Storage (ConcurrentDictionary)
- HttpClient (for external API calls)
- BackgroundService
- Swagger (API Documentation)

---

## 📦 Project Structure

- Controllers → Handle HTTP requests
- Services → Business logic
- Repositories → In-memory data handling
- Models → Entities
- DTOs → Data transfer objects
- BackgroundServices → Cleanup expired blocks

---

## 🔌 Endpoints

### Countries
- `POST /api/countries/block`
- `DELETE /api/countries/block/{code}`
- `GET /api/countries/blocked`
- `POST /api/countries/temporal-block`

### IP
- `GET /api/ip/lookup`
- `GET /api/ip/check-block`

### Logs
- `GET /api/logs/blocked-attempts`

---

## 🌐 External API

This project uses:
- https://ipapi.co/

---

## ⚠️ Notes

- In-memory storage is used (no database).
- External API may return **429 Too Many Requests**.
- This is handled with basic fallback logic.

---

## ▶️ How to Run

1. Clone the repository
2. Open in Visual Studio
3. Run the project (F5)
4. Open Swagger UI and test endpoints

---

## 👨‍💻 Author

Ahmed Hammad
