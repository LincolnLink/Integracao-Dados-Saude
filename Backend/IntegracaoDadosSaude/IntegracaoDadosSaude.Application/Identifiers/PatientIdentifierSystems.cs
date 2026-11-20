using IntegracaoDadosSaude.Application.Enums;

namespace IntegracaoDadosSaude.Application.Identifiers
{
    public static class PatientIdentifierSystems
    {
        public const string Synthea = "https://github.com/synthetichealth/synthea";

        public const string Cpf = "http://rnds.saude.gov.br/fhir/r4/NamingSystem/cpf";

        public static string GetSystem(PatientIdentifierType type, Guid? organizationId = null)
        {
            return type switch
            {
                PatientIdentifierType.Synthea => Synthea,

                PatientIdentifierType.Cpf => Cpf,

                PatientIdentifierType.Prontuario
                    when organizationId.HasValue =>
                    $"urn:tcc:organization:{organizationId.Value:D}:medical-record",

                _ => throw new ArgumentException("Tipo de identificador inválido ou organização não informada.")
            };
        }
    }
}
