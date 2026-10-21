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


