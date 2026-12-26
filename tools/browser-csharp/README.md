# C# in the browser

Build it with the .NET 10 SDK:

```
dotnet publish -c Release -o out
```

Then copy `out/wwwroot/_framework` and `worker.js` into `docs/assets/cs/`.
