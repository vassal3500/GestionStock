FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Auth.API/Auth.API.csproj", "Auth.API/"]
COPY ["Service/Service.csproj", "Service/"]
COPY ["DAL/DAL.csproj", "DAL/"]
COPY ["Core/Core.csproj", "Core/"]

RUN dotnet restore "Auth.API/Auth.API.csproj"

COPY . .

WORKDIR "/src/Auth.API"
RUN dotnet publish "Auth.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Auth.API.dll"]
