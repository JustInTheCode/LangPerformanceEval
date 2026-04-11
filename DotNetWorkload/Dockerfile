# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .

ENV NUGET_PACKAGES=/tmp/nuget-packages

RUN apt-get update && apt-get install -y \
    clang \
    gcc \
    zlib1g-dev \
    libkrb5-dev \
    libssl-dev \
    procps \
    curl

RUN dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o /app

# Final minimal image
FROM mcr.microsoft.com/dotnet/runtime-deps:8.0-jammy-chiseled
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["./DotNetWorkload"]