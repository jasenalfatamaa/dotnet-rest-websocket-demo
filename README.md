# C# Assessment Projects

This repository contains two main applications designed to run in a Linux environment using .NET 8.

## Project Structure

- **[RestApiApp](./RestApiApp/README.md)**: REST API application for product management using Minimal APIs.
- **[WebSocketApp](./WebSocketApp/README.md)**: WebSocket Server (Echo Server) application.
- **[Assignment Report](./ASSIGNMENT_REPORT.md)**: Final synthesis of the project for submission.

---

## Prerequisites

- **.NET 8 SDK**
- **Linux OS** (Ubuntu/Debian recommended)
- **curl** (for API testing)
- **Postman** (recommended for WebSocket testing)

## Quick Start Guide

### REST API
```bash
cd RestApiApp && dotnet run --urls=http://localhost:5000
```

### WebSocket
```bash
cd WebSocketApp && dotnet run --urls=http://localhost:5001
```

For detailed technical information, code explanations, and comprehensive testing steps, please refer to the README files in each respective application folder.
