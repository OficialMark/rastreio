# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/TrackingConsultant.Api/TrackingConsultant.Api.csproj", "src/TrackingConsultant.Api/"]
COPY ["src/TrackingConsultant.Application/TrackingConsultant.Application.csproj", "src/TrackingConsultant.Application/"]
COPY ["src/TrackingConsultant.Domain/TrackingConsultant.Domain.csproj", "src/TrackingConsultant.Domain/"]
COPY ["src/TrackingConsultant.Infrastructure/TrackingConsultant.Infrastructure.csproj", "src/TrackingConsultant.Infrastructure/"]
RUN dotnet restore "./src/TrackingConsultant.Api/TrackingConsultant.Api.csproj"
COPY . .
WORKDIR "/src/src/TrackingConsultant.Api"
RUN dotnet build "./TrackingConsultant.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TrackingConsultant.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrackingConsultant.Api.dll"]