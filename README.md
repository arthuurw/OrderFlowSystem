# OrderFlowSystem

Backend arquitetado com princípios de engenharia de software de nível enterprise.

## Arquitetura

O sistema segue uma abordagem híbrida baseada em:

- Clean Architecture
- CQRS
- Separation of Concerns
- Dependency Inversion

Camadas:

API → Application → Domain
Infrastructure → Application

---

## Tecnologias

- .NET
- ASP.NET Core
- Entity Framework Core
- PostgreSQL
- Docker

---

## Princípios aplicados

- Domain Isolation
- Explicit Dependencies
- Nullable Contracts
- Separation of Read vs Write Models
- HTTP Semantics

---

## Estado atual do projeto

✔ Criar pedido  
✔ Buscar pedido por ID  
✔ Persistência real  
✔ Migrations  
✔ Swagger documentado  
✔ Arquitetura desacoplada  

---

## Próximos passos

- Implementar Read Models projetados
- Separar DTO de leitura da entidade
- Introduzir camada de mapping
- Implementar queries otimizadas
- Adicionar logging estruturado
- Adicionar observabilidade

---

## Objetivo educacional

Este projeto está sendo desenvolvido com foco em:

> formação de um engenheiro backend nível senior/staff

Cada decisão arquitetural é pensada para simular cenários reais de sistemas corporativos.

---

## Convenções

Commands → mutação de estado  
Queries → leitura de estado  

Repositories → retornam entidades  
Endpoints → retornam DTOs  

---

## Status

Projeto em evolução contínua com versionamento por milestones arquiteturais.