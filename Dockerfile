FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /project

# Восстанавливаем dotnet-ef и зависимости приложения.
COPY dotnet-tools.json ./
RUN dotnet tool restore

COPY src/BugRoom.csproj ./src/
# Файлы .razor ещё не скопированы. Явно запрашиваем ресурсы Blazor.
RUN dotnet restore src/BugRoom.csproj -p:RequiresAspNetWebAssets=true

# Собираем Blazor и проверяем, что файл заданий попал в публикацию.
COPY src/ ./src/
RUN dotnet publish src/BugRoom.csproj -c Release --no-restore -o /app \
    && test -s /app/Data/Seed/challenges.json \
    && test -s /app/wwwroot/_framework/blazor.web.js

ENV ASPNETCORE_URLS=http://0.0.0.0:8000
EXPOSE 8000

# Аналог alembic upgrade head. Если миграция не прошла, приложение не запускается.
CMD ["sh", "-c", "dotnet ef database update --project src/BugRoom.csproj --configuration Release --no-build && cd /app && exec dotnet BugRoom.dll"]
