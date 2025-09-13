## Funcionalidade 30%

Avalie se o projeto atende a todos os requisitos funcionais definidos.
* Será revisado na avalição final.


## Qualidade do Código 20%

Considere clareza, organização e uso de padrões de codificação.
* Pontos positivos:
  - Uso de boas práticas de codificação.
  - Código bem estruturado e modularizado.
  - O progresso é promissor, bom desenvolvimento até o momento.

### Alunos
- Nas entidades, não é necessário ter construtor sem parametros para suporte ao Entity Framework, ele funciona bem com construtores parametrizados.
- Renomar métodos `EhValido()` para `EstaValido()`, para ficar mais natural em português.
- Em `Aluno`, sobre o método `void Matricular(Matricula)` me faz ler "Aluno matricular matricula", o que soa estranho e não faz sentido. Considere trocar esse comportamento para `Matricula Matricular(Curso)`, assim reflete melhor a regra de negócio/caso de uso.
- `AulaConcluida` não é uma entidade, é apenas `Aula` no estado de concluída. Essa implementação deve ser revista.
- `AlunoService` é um serviço de domínio e também um handler. Recomendo separar essas responsabilidades.
- Na `API`, em `AlunosController`, o métodos `MeuPerfil()` deveria ter sua próprio controller para gestão de perfil, como `PerfilController`. Perfil é diferente de Aluno.
- Na `API`, em `MatriculasController`:
  - o método `AlunoObterCertificado()` possui regras de negócio, que deveriam estar na camada de aplicação ou domínio. Ex: gerar certifica se todas as aulas foram concluídas não deve estár na controller.
  - Vejo requests sem permissão retornando `BadRequest`, o correto é `Forbid()` ou `Unauthorized()`.
  - Em `AdministradorMatricularAluno()`, quando não há um cursos, o retorno bem com uma messagem, mas quando não encontra uma matrícula, não há mensagems. Recomendo padronizar as respostas.
  - A rota de `AlunoSeMatricular()` não está de acordo com um serviço RESTful. Deveria ser `POST /api/matriculas` para criar uma nova matrícula.
- Se `Matricula` é uma entidade, deve ter seu próprio repositório, `IMatriculaRepository`.
- Não é claro a diferença de `Events` para `IntegrationMessages`. Ambos parecem ser mensagens para comunicação entre contextos, mas a nomenclatura pode confundir. Considere unificar ou renomear para algo mais claro.

### Geral
- As controllers das API estão com muitas regras, considere rever e mover para camada de aplicação.
- Rever as rotas para criar serviços RESTful as APIs.
- Rever os tipos de retorno, BadRequest, NotFound, Forbbiden, Unauthorized, etc.
- Evite pastas com nome `Interfaces`. Exemplo: 
```bash 
# Ao invés de 
Domain/
  Interfaces/
    IAlunoRepository.cs
    IAlunoService.cs
    IMatriculaRepository.cs
    IMatriculaService.cs

# Prefira
Domain/
    Repositories/    
        IAlunoRepository.cs
        IMatriculaRepository.cs
    Services/
        IAlunoService.cs
        IMatriculaService.cs
````
## Eficiência e Desempenho 20%

Avalie o desempenho e a eficiência das soluções implementadas.
* Será revisado na avalição final.


## Inovação e Diferenciais 10%

Considere a criatividade e inovação na solução proposta.
* Será revisado na avalição final.


## Documentação e Organização 10%

Verifique a qualidade e completude da documentação, incluindo README.md.
* Pontos positivos:
  - Boa organização de arquivos e pastas.
  - Contextos bem definidos.

* Comentários e recomendações:
  - Todos os projetos estão sob `./src/backend`. Recomendo seguir a estrutura `Solução/Contexto/Projeto`:
```bash
./devXpert.Academy.MS.sln # arquivo de solução na raiz do repositório
./src # pasta raiz do código fonte
  /Core # ou Shared, ou Common, o que preferir
    /Core.ApiModel.csproj
    /Core.Data.csproj
    /Core.Domain.csproj
  /Alunos # nome do contexto
    /Alunos.Api.csproj
    /Alunos.Application.csproj
    /Alunos.Data.csproj
    /Alunos.Domain.csproj
  /Interface # ou UI, ou Client, o que preferir
    /Interface.Bff.csproj
    /Interface.SPA.csproj # caso Blazor, isso é apenas um exemplo
  /Testes # todos os testes unitários e de integração
    /Core.Tests.csproj # testes do Core
    /Alunos.Tests.csproj # testes do contexto Alunos
    /Conteudo.Tests.csproj # testes do contexto Conteudo
    /Interface.Tests.csproj # testes da Interface
```
  - Antes de submeterem para avaliação final, atualizem o README.md e repitam o processo de execução do projeto, para garantir que todas as instruções estão corretas e atualizadas.

## Resolução de Feedbacks 10%

Avalie a resolução dos problemas apontados na primeira avaliação de frontend
* Será revisado na avalição final.

