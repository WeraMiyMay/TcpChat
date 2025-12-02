start cmd /k "cd Server && dotnet run"
ping 127.0.0.1 -n 1 >nul

start cmd /k "cd Client && dotnet run --no-build"
start cmd /k "cd Client && dotnet run --no-build"
start cmd /k "cd Client && dotnet run --no-build"