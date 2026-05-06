using System.Text;

public class TextRepository : ITextRepository
{
    public string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        StringBuilder result = new StringBuilder();

        int i = 0;

        // Percorre o texto caractere por caractere
        while (i < input.Length)
        {
            char current = input[i];
            // Se encontrar ? ou !
            if (current == '?' || current == '!')
            {
                bool hasQuestion = false;
                bool hasExclamation = false;
                // Agrupa sequência de ? e !
                while (i < input.Length && (input[i] == '?' || input[i] == '!'))
                {
                    if (input[i] == '?') hasQuestion = true;
                    if (input[i] == '!') hasExclamation = true;
                    i++;
                }
                // Regra de normalização
                if (hasQuestion && hasExclamation)
                    result.Append("?!"); // mistura
                else if (hasQuestion)
                    result.Append("?");  // só interrogação
                else
                    result.Append("!");  // só exclamação
            }
            else
            {
                // Mantém caracteres normais
                result.Append(current);
                i++;
            }
        }
        return result.ToString();
    }
}