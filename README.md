# 🛒 Minha Lojinha API - Minicurso C# (Aula 2)

![.NET Core](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=Swagger&logoColor=black)

> Repositório oficial do minicurso "Introdução ao Backend Profissional". Na Aula 2, subimos o nível do nosso projeto, saindo de um código iniciante para uma **Arquitetura Voltada ao Mercado de Trabalho** com Separação de Responsabilidades.

---

## Sobre a Evolução do Projeto

Na [Aula 1](https://github.com/joseHenrique346/MinhaLojinhaAPI-Primeira-Aula), construímos nossa API colocando toda a lógica de acesso a dados diretamente dentro da `Controller`. Embora funcione, essa prática não escala no mercado de trabalho.

Nesta **Aula 2**, refatoramos a aplicação para introduzir a **Camada de Serviço (Service)** e o **Padrão Repositório (Repository)**. Agora, nossa API possui um fluxo lógico limpo:
1. **Controller:** Apenas recebe as requisições HTTP e devolve as respostas.
2. **Service:** Concentra todas as validações e Regras de Negócio (ex: "O nome não pode ser vazio").
3. **Repository:** O único responsável por se comunicar com o banco de dados SQLite usando o Entity Framework Core.

## Novidades e Refatorações (Aula 2)

- [x] Criação de **Interfaces** (`IProductService` e `IProductRepository`).
- [x] Implementação de **Injeção de Dependência (DI)** nativa do .NET no `Program.cs`.
- [x] Validação de regras de negócio com `try/catch` e retornos controlados (`400 Bad Request`).

---

## Estrutura de Pastas

Para entender a nova arquitetura, veja como o projeto foi organizado:
```text
MinhaLojinha/
├── Controllers/      # Recebe os pedidos da Web (Ex: ProductController.cs)
├── Interface/        # Contratos do sistema (Ex: IProductService.cs)
├── Models/           # Nossas tabelas/entidades (Ex: Product.cs)
├── Repository/       # Acesso direto ao banco de dados (Ex: ProductRepository.cs)
├── Services/         # O cérebro e regras de negócio (Ex: ProductService.cs)
└── Program.cs        # Configuração do motor e Injeção de Dependências
