.DEFAULT_GOAL := help
.PHONY: help email-build email-watch infra-up infra-down infra-logs infra-full build test run clean all start

EMAIL_TEMPLATES_DIR := src/Modules/Trips/Trips.Infrastructure/Email/Templates
API_PROJECT := src/EzTrip.Api/EzTrip.Api.csproj

## ============================================================================
##  EzTrip Backend - Makefile
## ============================================================================

## help: Lista todos os comandos disponiveis
help:
	@echo "============================================================================="
	@echo "  EzTrip Backend - Comandos Disponiveis"
	@echo "============================================================================="
	@echo ""
	@echo "  [Templates de Email]"
	@echo "    make email-build      Compila todos os templates MJML (auto-descoberta)"
	@echo "    make email-watch      Watch mode para desenvolvimento de templates"
	@echo ""
	@echo "  [Infraestrutura (Docker Compose)]"
	@echo "    make infra-up         Sobe servicos de dependencia (postgres, minio, valkey, mailpit, aspire)"
	@echo "    make infra-down       Para e remove todos os containers"
	@echo "    make infra-logs       Visualiza logs dos containers em tempo real"
	@echo "    make infra-full       Sobe TUDO (incluindo API) com rebuild"
	@echo ""
	@echo "  [.NET - Release Mode]"
	@echo "    make build            Compila a solucao em modo Release"
	@echo "    make test             Executa testes em modo Release (apos build)"
	@echo "    make run              Inicia a API em modo Release"
	@echo "    make clean            Limpa bin/obj de todos os projetos"
	@echo ""
	@echo "  [Combinados]"
	@echo "    make all              email-build -> build -> test"
	@echo "    make start            infra-up -> run"
	@echo "============================================================================="

## ----------------------------------------------------------------------------
##  Templates de Email
## ----------------------------------------------------------------------------

## email-build: Compila todos os templates MJML (auto-descoberta)
email-build:
	@echo "==> Instalando dependencias dos templates..."
	cd $(EMAIL_TEMPLATES_DIR) && npm install
	@echo ""
	@echo "==> Compilando templates MJML..."
	cd $(EMAIL_TEMPLATES_DIR) && npm run build

## email-watch: Watch mode para desenvolvimento de templates
email-watch:
	cd $(EMAIL_TEMPLATES_DIR) && npm run watch

## ----------------------------------------------------------------------------
##  Infraestrutura
## ----------------------------------------------------------------------------

## infra-up: Sobe servicos de dependencia
infra-up:
	@echo "==> Subindo servicos de infraestrutura..."
	docker-compose up -d postgres minio valkey mailpit aspire-dashboard
	@echo ""
	@echo "  Portas disponiveis:"
	@echo "    Postgres:        localhost:5432"
	@echo "    MinIO (S3):      localhost:9000 (API) / localhost:9001 (Console)"
	@echo "    Valkey (Redis):  localhost:6379"
	@echo "    Mailpit (SMTP):  localhost:1025 (SMTP) / localhost:8025 (Web UI)"
	@echo "    Aspire Dashboard: localhost:18888"
	@echo ""

## infra-down: Para e remove todos os containers
infra-down:
	@echo "==> Derrubando infraestrutura..."
	docker-compose down

## infra-logs: Visualiza logs dos containers em tempo real
infra-logs:
	docker-compose logs -f

## infra-full: Sobe TUDO (incluindo API) com rebuild
infra-full:
	@echo "==> Buildando e subindo stack completa..."
	docker-compose up -d --build

## ----------------------------------------------------------------------------
##  .NET - Release Mode
## ----------------------------------------------------------------------------

## build: Compila a solucao em modo Release
build:
	@echo "==> Compilando em modo Release..."
	dotnet build -c Release

## test: Executa testes em modo Release
test: build
	@echo "==> Executando testes em modo Release..."
	dotnet test -c Release --no-build

## run: Inicia a API em modo Release
run:
	@echo "==> Iniciando API em modo Release..."
	dotnet run -c Release --project $(API_PROJECT)

## clean: Limpa bin/obj de todos os projetos
clean:
	@echo "==> Limpando artefatos de build..."
	dotnet clean
	@echo "==> Removendo pastas bin/obj manualmente..."
	rm -rf src/**/bin src/**/obj tests/**/bin tests/**/obj 2>/dev/null || true

## ----------------------------------------------------------------------------
##  Comandos Combinados
## ----------------------------------------------------------------------------

## all: email-build -> build -> test
all: email-build test

## start: infra-up -> run
start: infra-up run
