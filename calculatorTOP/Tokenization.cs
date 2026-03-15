namespace calculatorTOP;

public class Tokenization
{
    public string[] tokens = new string[100];
    public int count = 0;
    
    public void Tokenize(string input)
    {
        string numberCollection = "";
        for (int i = 0; i < input.Length; i++)
        {
            var s = input[i];
            if (char.IsDigit(s))
            {
                numberCollection += s;
            }
            else if (s == ' ')
            {
                continue;
            }
            else
            {
                if (numberCollection != "")
                {
                    tokens[count] = numberCollection;
                    count++;
                    numberCollection = "";
                }

                if (s == '+' || s == '-' || s == '*' || s == '/' || s == '(' || s == ')' || s == '^')
                {
                    tokens[count] = s.ToString();
                    count++;
                }
            }
        }
        
        if (numberCollection != "")
        {
            tokens[count] = numberCollection;
            count++;
        }
    }
}