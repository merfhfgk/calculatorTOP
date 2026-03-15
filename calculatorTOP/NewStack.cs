namespace calculatorTOP;

public class NewStack
{
    private string[] _array = new string[100];
    private int _pointer = 0;

    public void Push(string value)
    {
        if (_pointer == _array.Length)
        {
            throw new Exception("Stack overflowed");
        }
        _array[_pointer] = value;
        _pointer++;
    }

    public string Pop()
    {
        if (_pointer == 0)
        {
            return null;
        }
        _pointer--;
        return _array[_pointer];
    }

    public string Peek()
    {
        return _array[_pointer - 1];
    }

    public bool IsEmpty()
    {
        return _pointer == 0;
    }
}