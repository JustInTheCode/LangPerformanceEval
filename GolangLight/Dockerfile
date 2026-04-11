# Build stage
FROM golang:1.24-alpine AS build
WORKDIR /app
COPY . .

RUN go build -o /app/GolangLight .

# Final minimal image
FROM debian:bookworm-slim
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["./GolangLight"]