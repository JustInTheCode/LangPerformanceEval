# Build stage
FROM rustlang/rust:nightly-slim AS build
WORKDIR /app
COPY . .
RUN cargo build --release

# Final stage (slim but functional)
FROM debian:bookworm-slim
COPY --from=build /app/target/release/RustWorkload /usr/local/bin/RustWorkload
ENTRYPOINT ["RustWorkload"]