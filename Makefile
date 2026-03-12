SOLUTION = Poc.sln
API_PROJECT = src/Poc.Api/Poc.Api.csproj

.PHONY: restore build run watch clean test format

restore:
	dotnet restore $(SOLUTION)

build:
	dotnet build $(SOLUTION)

run:
	dotnet run --project $(API_PROJECT)

watch:
	dotnet watch --project $(API_PROJECT) run

clean:
	dotnet clean $(SOLUTION)
	find src -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +

test:
	dotnet test $(SOLUTION)

format:
	dotnet format $(SOLUTION)
