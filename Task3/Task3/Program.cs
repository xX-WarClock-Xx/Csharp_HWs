namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}


public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4) { }

    public MyList(int cap)
    {
        if (cap <= 0)
            throw new ArgumentOutOfRangeException(nameof(cap), "Вместимость должна быть больше нуля.");

        _capacity = cap;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < _size)
                throw new ArgumentOutOfRangeException(nameof(value), "Новая вместимость не может быть меньше текущего количества элементов.");

            if (value == _capacity)
                return;

            T[] newBuffer = new T[value];
            for (int i = 0; i < _size; i++)
            {
                newBuffer[i] = _buffer[i];
            }

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            Capacity = _capacity * 2;
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new IndexOutOfRangeException("Индекс находится вне границ списка.");

        for (int i = idx; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }

        _size--;
        _buffer[_size] = default!;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException("Индекс находится вне границ списка.");

            return _buffer[index];
        }
        set
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException("Индекс находится вне границ списка.");

            _buffer[index] = value;
        }
    }
}