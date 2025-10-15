## Docker
### Image
```
docker build -t signal-api:1.1 ./projects/net-projects/signalr-api/SignalR.Api/
```

### Container

```
docker run -d -p 8083:8080 --name signal-api-container-1 signal-api:1.1
```