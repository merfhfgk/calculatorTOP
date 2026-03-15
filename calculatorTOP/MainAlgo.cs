namespace calculatorTOP;

public class MainAlgo
{
    public double Evaluate(string[] resultTokens, int count)
    {
        NewStack stack = new NewStack();
        for (int i = 0; i < count; i++)
        {
            string t = resultTokens[i];
            if (char.IsDigit(t[0]))
            {
                stack.Push(t);
            }
            else if (t == "+" || t == "-" || t == "/" || t == "^" || t == "*")
            {
                double b = double.Parse(stack.Pop());
                double a = double.Parse(stack.Pop());
                double result = 0;

                if (t == "+")
                {
                    result = a + b;
                }
                else if (t == "-")
                {
                    result = a - b;
                }
                else if (t == "*")
                {
                    result = a * b;
                }
                else if (t == "/")
                {
                    result = a / b;
                }
                else if (t == "^")
                {
                    result = Math.Pow(a, b);
                }
                
                stack.Push(result.ToString());
            }
        }

        string finalAnswer = stack.Pop();
        return double.Parse(finalAnswer);
    }
}