FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /app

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

RUN curl -fsSL https://go.dev/dl/go1.24.0.linux-amd64.tar.gz | tar -xz -C /usr/local
ENV PATH="/usr/local/go/bin:$PATH"

RUN curl https://sh.rustup.rs -sSf | bash -s -- -y --profile minimal
ENV PATH="/root/.cargo/bin:$PATH"

RUN chmod +x publish.sh
RUN ./publish.sh

CMD ["/bin/bash"]

# docker build --no-cache -t lang-comparison .
# docker run --rm -it lang-comparison