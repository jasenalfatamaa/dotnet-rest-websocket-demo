# WebSocketApp (WebSocket Server)

This application is a simple real-time server that echoes back any messages sent by the client.

## Key Features
- **Bidirectional Communication**: Real-time two-way communication.
- **Asynchronous Handling**: Uses `async/await` to ensure server responsiveness.
- **Protocol Support**: Supports the standard WebSocket protocol (RFC 6455).

## Key Code Explanation (`Program.cs`)
- `app.UseWebSockets()`: Mandatory middleware to allow the server to accept WebSocket connections.
- `app.Map("/ws", ...)`: Defines the specific route for WebSocket connections.
- `Echo(WebSocket webSocket)`: The core function that asynchronously waits for incoming messages in a loop and sends them back.

## How to Run

```bash
cd WebSocketApp
dotnet run --urls=http://localhost:5001
```

## How to Test via Postman

For reliable and visual testing, **Postman** is recommended:

1.  **Open Postman**: Go to **New** > **WebSocket Request**.
2.  **Enter URL**: Type `ws://localhost:5001/ws`.
3.  **Connect**: Click the **Connect** button.
4.  **Send Message**: 
    - Select the **Message** tab.
    - Enter your text (e.g., "Hello Server!").
    - Click **Send**.
5.  **View Response**: You will see the "Echo: Hello Server!" message in the Response/Messages panel.

## Best Practices
1. **Resource Management**: Uses `using` blocks for WebSocket to ensure connections are properly disposed of.
2. **Asynchronous I/O**: Implements non-blocking operations for high performance on Linux.
3. **Graceful Closure**: Handles connection termination with a proper closing handshake.
4. **Clean Code**: Implementation using top-level statements and implicit usings.
