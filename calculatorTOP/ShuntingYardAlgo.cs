using System.Reflection;

namespace calculatorTOP;

public class ShuntingYardAlgo
{
    private int GetPriority(string op)
    {
        if (op == "+" || op == "-")
        {
            return 1;
        }
        
        else if (op == "*" || op == "/")
        {
            return 2;
        }
        
        else if (op == "^")
        {
            return 3;
        }
        
        else
        {
            return 0;
        }
    }

    public string[] ConvertToResult(string[] tokens, int tCount)
    {
        string[] result = new string[100];
        int resultCount = 0;

        NewStack operatorStack = new NewStack();

        for (int i = 0; i < tCount; i++)
        {
            string t = tokens[i];
            if (char.IsDigit(t[0]))
            {
                result[resultCount] = t;
                resultCount++;
            }
            
            else if (t == "(")
            {
                operatorStack.Push(t);
            }
            else if (t == ")")
            {
                while (!operatorStack.IsEmpty() && operatorStack.Peek() != "(")
                {
                    result[resultCount] = operatorStack.Pop();
                    resultCount++;
                }

                if (!operatorStack.IsEmpty())
                {
                    operatorStack.Pop();
                }
            }

            else
            {
                while (!operatorStack.IsEmpty() && operatorStack.Peek() != "(" && GetPriority(operatorStack.Peek()) >= GetPriority(t))
                {
                    result[resultCount] = operatorStack.Pop();
                    resultCount++;
                }
                operatorStack.Push(t);
            }
        }
        while (!operatorStack.IsEmpty())
        {
            result[resultCount] = operatorStack.Pop();
            resultCount++;
        }

        return result;
    }
}