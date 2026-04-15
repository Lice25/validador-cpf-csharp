using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Digite seu CPF: ");
        string cpf = Console.ReadLine();

        bool resultado = ValidarCPF(cpf);

        Console.WriteLine(resultado ? "CPF válido" : "CPF inválido");

        Console.ReadKey();
    }

    public static bool ValidarCPF(string cpf)
    {
        cpf = new string(cpf.Where(char.IsDigit).ToArray());

        if (cpf.Length != 11)
            return false;

        if (cpf.All(c => c == cpf[0]))
            return false;

        int soma = 0;

        for (int i = 0; i < 9; i++)
            soma += (cpf[i] - '0') * (10 - i);

        int resto = soma % 11;
        int digito1 = resto < 2 ? 0 : 11 - resto;

        if (digito1 != (cpf[9] - '0'))
            return false;

        soma = 0;

        for (int i = 0; i < 10; i++)
            soma += (cpf[i] - '0') * (11 - i);

        resto = soma % 11;
        int digito2 = resto < 2 ? 0 : 11 - resto;

        if (digito2 != (cpf[10] - '0'))
            return false;

        return true;
    }
}