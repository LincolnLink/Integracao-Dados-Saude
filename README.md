# Integracao-Dados-Saude
Sistema web para integração padronizada de dados de saúde utilizando HL7 FHIR, com controle de acesso e auditoria.


# instalados

Swashbuckle.AspNetCore.SwaggerUI


# processo de Migration

No Visual Studio 2026:
1. Abra Ferramentas → Gerenciador de Pacotes NuGet → Console do Gerenciador de Pacotes.
2. No campo Projeto padrão, selecione IntegracaoDadosSaude.Infrastructure.
3. Execute:

Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.13 -ProjectName IntegracaoDadosSaude.Infrastructure

4. Depois: 

Add-Migration InitialCreate -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api -Context AppDbContext

5. se der erro abra o powershell na pasta do projeto e executa:

dotnet tool install --global dotnet-ef --version 10.0.13

6. Depois: 

dotnet ef migrations add InitialCreate --project IntegracaoDadosSaude.Infrastructure --startup-project IntegracaoDadosSaude.Api --context AppDbContext --verbose

7. Para criar as tabelase banco :

dotnet ef database update --project IntegracaoDadosSaude.Infrastructure --startup-project IntegracaoDadosSaude.Api --context AppDbContext

8. instalando pacote necessario para segurança do github

dotnet add IntegracaoDadosSaude.Infrastructure package System.Security.Cryptography.Pkcs --version 9.0.21

9. executar depois que cria algo novo(rotina)

deleta imagem, container e volume(caso atualize o banco)

esse comando cria o container, imagem etc

docker compose up -d --build

cria banco 

dotnet ef database update --project IntegracaoDadosSaude.Infrastructure --startup-project IntegracaoDadosSaude.Api

10. Isntalando logger

dotnet add IntegracaoDadosSaude.Application package Microsoft.Extensions.Logging.Abstractions --version 10.0.13


11. 

recriando tabela

- A. Verificar qual banco será apagado
Drop-Database -Context AppDbContext -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api -WhatIf


Confira se o destino é realmente IntegracaoDadosSaudeDb. Se tiver dados importantes, faça backup antes de continuar.


- B. Apagar o banco antigo
Drop-Database -Context AppDbContext -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api


Confirme a exclusão quando solicitado.

- C. Remover a migration antiga
Remove-Migration -Context AppDbContext -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api


Isso deverá remover InitialCreate e o snapshot antigo.

- D. Gerar uma migration nova
Add-Migration InitialFHIRR4 -Context AppDbContext -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api


Aqui faremos uma pausa para conferir a migration gerada, verificando tabelas, relacionamentos e possíveis erros do modelo EF Core.

- E. Criar o banco novo
Depois que a migration estiver correta:
Update-Database -Context AppDbContext -Project IntegracaoDadosSaude.Infrastructure -StartupProject IntegracaoDadosSaude.Api


Esse comando recria o banco e suas tabelas com a modelagem atual.

12. Comando que deixa a importação mais rapida.

dotnet run -- --aquecer

para usar no projeto de importação.



