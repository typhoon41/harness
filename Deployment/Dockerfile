# The build context is the repository's root.
ARG DOTNET_SDK=11.0.101-resolute
ARG NODE_VERSION=26.13.1

FROM node:${NODE_VERSION}-trixie-slim AS page
WORKDIR /source
COPY GMForce.AI.Harness.App/package.json GMForce.AI.Harness.App/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY GMForce.AI.Harness.App/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK} AS service
WORKDIR /source
COPY Directory.Build.props Directory.Build.targets Directory.Packages.props BannedSymbols.txt .editorconfig ./
COPY GMForce.AI.Harness.Agents/GMForce.AI.Harness.Agents.csproj GMForce.AI.Harness.Agents/packages.lock.json GMForce.AI.Harness.Agents/
COPY GMForce.AI.Harness.Domain/GMForce.AI.Harness.Domain.csproj GMForce.AI.Harness.Domain/packages.lock.json GMForce.AI.Harness.Domain/
COPY GMForce.AI.Harness.Services/GMForce.AI.Harness.Services.csproj GMForce.AI.Harness.Services/packages.lock.json GMForce.AI.Harness.Services/
COPY GMForce.AI.Harness.Infrastructure/GMForce.AI.Harness.Infrastructure.csproj GMForce.AI.Harness.Infrastructure/packages.lock.json GMForce.AI.Harness.Infrastructure/
COPY GMForce.AI.Harness.Claude/GMForce.AI.Harness.Claude.csproj GMForce.AI.Harness.Claude/packages.lock.json GMForce.AI.Harness.Claude/
COPY GMForce.AI.Harness.Codex/GMForce.AI.Harness.Codex.csproj GMForce.AI.Harness.Codex/packages.lock.json GMForce.AI.Harness.Codex/
COPY GMForce.AI.Harness.GitHub/GMForce.AI.Harness.GitHub.csproj GMForce.AI.Harness.GitHub/packages.lock.json GMForce.AI.Harness.GitHub/
COPY GMForce.AI.Harness.Api/GMForce.AI.Harness.Api.csproj GMForce.AI.Harness.Api/packages.lock.json GMForce.AI.Harness.Api/
RUN dotnet restore GMForce.AI.Harness.Api --locked-mode
COPY GMForce.AI.Harness.Agents/ GMForce.AI.Harness.Agents/
COPY GMForce.AI.Harness.Domain/ GMForce.AI.Harness.Domain/
COPY GMForce.AI.Harness.Services/ GMForce.AI.Harness.Services/
COPY GMForce.AI.Harness.Infrastructure/ GMForce.AI.Harness.Infrastructure/
COPY GMForce.AI.Harness.Claude/ GMForce.AI.Harness.Claude/
COPY GMForce.AI.Harness.Codex/ GMForce.AI.Harness.Codex/
COPY GMForce.AI.Harness.GitHub/ GMForce.AI.Harness.GitHub/
COPY GMForce.AI.Harness.Api/ GMForce.AI.Harness.Api/
RUN dotnet publish GMForce.AI.Harness.Api --no-restore --configuration Release --output /app
COPY --from=page /source/dist /app/wwwroot

# The agent builds and tests other repositories here, so this is an SDK image and not a runtime image.
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK} AS final
# The deployment finds old versions by this label.
LABEL org.opencontainers.image.title=harness
ARG CLAUDE_VERSION=2.1.352
ARG CODEX_VERSION=0.167.0
ARG EXTRA_DOTNET_CHANNELS="10.0"

RUN apt-get update \
    && apt-get install --yes --no-install-recommends ca-certificates curl git jq tini unzip \
    && rm -rf /var/lib/apt/lists/* \
    && useradd --create-home --uid 1700 --shell /bin/bash harness \
    && useradd --create-home --uid 1701 --shell /bin/bash agent \
    && useradd --create-home --uid 1702 --shell /bin/bash reader \
    && chmod 700 /home/harness /home/agent /home/reader

COPY --from=page /usr/local/bin/node /usr/local/bin/node
COPY --from=page /usr/local/lib/node_modules /usr/local/lib/node_modules
RUN ln -s ../lib/node_modules/npm/bin/npm-cli.js /usr/local/bin/npm \
    && ln -s ../lib/node_modules/npm/bin/npx-cli.js /usr/local/bin/npx \
    && curl --fail --silent --show-error --location https://dot.net/v1/dotnet-install.sh --output /tmp/dotnet-install.sh \
    && for channel in ${EXTRA_DOTNET_CHANNELS}; do \
           bash /tmp/dotnet-install.sh --channel "$channel" --runtime aspnetcore --install-dir /usr/share/dotnet || exit 1; \
       done \
    && rm /tmp/dotnet-install.sh

# Installed for everybody, because the agent must not be able to replace the program that receives the token.
RUN curl --fail --silent --show-error --location https://claude.ai/install.sh --output /tmp/install.sh \
    && HOME=/tmp/claude bash /tmp/install.sh "${CLAUDE_VERSION}" \
    && install --mode 755 "$(readlink --canonicalize /tmp/claude/.local/bin/claude)" /usr/local/bin/claude \
    && rm -rf /tmp/claude /tmp/install.sh \
    && npm install --global --no-audit --no-fund --cache /tmp/npm "@openai/codex@${CODEX_VERSION}" \
    && rm -rf /tmp/npm

COPY --chmod=755 Deployment/Scripts/start-harness.sh /usr/local/bin/start-harness
COPY --chmod=755 Deployment/Scripts/run-as.sh /usr/local/bin/run-as
COPY --chmod=755 Deployment/Scripts/stop-run.sh /usr/local/bin/stop-run
COPY --from=service /app /app

# New volumes take their owners and permissions from these folders. Git reads a repository of somebody else, as the reader has to, only when
# told that it is safe.
RUN install --directory --owner=harness --group=harness --mode=700 /data/harness \
    && install --directory --owner=harness --group=harness --mode=755 /data/mirror \
    && install --directory --owner=agent --group=agent --mode=755 /data/agent \
    && install --directory --owner=agent --group=agent --mode=700 /home/agent/.claude /home/agent/.codex \
    && install --directory --owner=reader --group=reader --mode=700 /home/reader/.codex \
    && git config --file /home/reader/.gitconfig safe.directory '*' \
    && chmod 644 /home/reader/.gitconfig \
    && git config --system --add safe.directory /data/mirror/mirror.git

ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1 \
    LANG=C.UTF-8 \
    POWERSHELL_TELEMETRY_OPTOUT=1

WORKDIR /app
EXPOSE 8080
VOLUME [ "/data/harness", "/data/mirror", "/data/agent", "/home/agent/.claude", "/home/agent/.codex", "/home/reader/.codex" ]
HEALTHCHECK --interval=30s --timeout=5s --start-period=60s \
    CMD curl --fail --silent --output /dev/null http://localhost:8080/healthz || exit 1
ENTRYPOINT [ "tini", "--", "start-harness" ]
