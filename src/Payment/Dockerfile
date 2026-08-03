# Build context: repository root (enterprise-application-bus-ticketing-system/)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/Payment/Payment.Api/Payment.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV RECEIPT_STORAGE_PATH=/app/data/receipts
RUN mkdir -p /app/data/receipts && chown -R $APP_UID:$APP_UID /app/data
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Payment.Api.dll"]
