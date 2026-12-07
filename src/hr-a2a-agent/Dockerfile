FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY hr-a2a-agent.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8088
EXPOSE 8088
ENTRYPOINT ["dotnet", "hr-a2a-agent.dll"]
