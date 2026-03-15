namespace calculatorTOP;

class Program 
{
    static void Main(string[] args)
    {
        string expression = "2 ^ ( 3 + 1 ) * 2";
        
        Tokenization tokenizer = new Tokenization();
        tokenizer.Tokenize(expression);

        ShuntingYardAlgo yard = new ShuntingYardAlgo();

        string[] result = yard.ConvertToResult(tokenizer.tokens, tokenizer.count);

        int resultCount = 0;
        for (int i = 0; i < result.Length; i++)
        {
            if (result[i] != null)
            {
                resultCount++;
            }
            else
            {
                break;
            }
        }

        MainAlgo calc = new MainAlgo();
        
        // Console.Write("Постфікс: ");
        // for (int i = 0; i < resultCount; i++) 
        // {
        //     Console.Write(result[i] + " ");
        // }
        // Console.WriteLine();
        //
        double finalResult = calc.Evaluate(result, resultCount);
        
        Console.WriteLine($"Result: {finalResult}");
    }
}