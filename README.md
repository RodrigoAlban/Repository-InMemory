# Repository Pattern - In-Memory Implementation

Este é um exemplo simples de implementação do padrão **Repository** em C# utilizando armazenamento em memória.

## Objetivo
Demonstrar o desacoplamento entre a aplicação e a camada de acesso a dados através de um contrato único (Interface).

## Estrutura
- **Transaction.cs**: Entidade de transação bancária.
- **IRepository.cs**: Interface genérica que define o contrato.
- **TransactionRepository.cs**: Implementação do repositório usando uma `List` em memória.
- **Program.cs**: Aplicação console para testar o fluxo.

## Como Executar
Certifique-se de ter o .NET SDK instalado e execute:

```bash
dotnet run
```
