# Запуск сервера
Start-Process powershell -ArgumentList "cd './Server'; dotnet run --no-build" 

Start-Sleep -Milliseconds 500

# Запуск 3 клиентов
for ($i = 1; $i -le 3; $i++) {
    Start-Process powershell -ArgumentList "cd './Client'; dotnet run --no-build"
}