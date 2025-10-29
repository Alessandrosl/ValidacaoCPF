using System;
using System.Linq;

public class ValidadorCPF
{
    public static bool ValidarCPF(string cpf)
    {
        // Remove pontos e traço
        cpf = new string(cpf.Where(char.IsDigit).ToArray());

        // Verifica se tem 11 dígitos
        if (cpf.Length != 11)
            return false;

        // Verifica se todos os dígitos são iguais (caso comum de CPF inválido)
        if (cpf.Distinct().Count() == 1)
            return false;

        // Calcula o primeiro dígito verificador
        int soma1 = 0;
        for (int i = 0; i < 9; i++)
        {
            soma1 += (cpf[i] - '0') * (10 - i);
        }

        int resto1 = soma1 % 11;
        int digito1 = resto1 < 2 ? 0 : 11 - resto1;

        if (digito1 != (cpf[9] - '0'))
            return false;

        // Calcula o segundo dígito verificador
        int soma2 = 0;
        for (int i = 0; i < 10; i++)
        {
            soma2 += (cpf[i] - '0') * (11 - i);
        }

        int resto2 = soma2 % 11;
        int digito2 = resto2 < 2 ? 0 : 11 - resto2;

        if (digito2 != (cpf[10] - '0'))
            return false;

        return true;
    }

    // Exemplo de uso
    public static void Main()
    {
        string cpf = "58263101204";
        bool valido = ValidarCPF(cpf);
        Console.WriteLine($"CPF {cpf} é válido? {valido}");
    }
}
