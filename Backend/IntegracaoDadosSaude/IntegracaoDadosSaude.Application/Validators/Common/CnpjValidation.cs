namespace IntegracaoDadosSaude.Application.Validators.Common
{
    public static class CnpjValidation
    {
        public static bool IsValid(string? cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj) || cnpj.Length != 14)
                return false;

            if (cnpj.Any(c => c < '0' || c > '9'))
                return false;

            // Rejeita sequências com todos os números iguais.
            if (cnpj.All(c => c == cnpj[0]))
                return false;

            int[] weights1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] weights2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int CalculateDigit(int[] weights)
            {
                int sum = 0;

                for (int i = 0; i < weights.Length; i++)
                {
                    sum += (cnpj[i] - '0') * weights[i];
                }

                int remainder = sum % 11;

                return remainder < 2 ? 0 : 11 - remainder;
            }

            int firstDigit = CalculateDigit(weights1);
            int secondDigit = CalculateDigit(weights2);

            return firstDigit == cnpj[12] - '0'
                && secondDigit == cnpj[13] - '0';
        }
    }
}
