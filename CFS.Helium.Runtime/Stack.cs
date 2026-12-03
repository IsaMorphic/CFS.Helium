namespace CFS.Helium.Runtime;

public static class Stack
{
    private class Instance
    {
        private readonly Stack<int> _inner;

        public Instance()
        {
            _inner = new();
        }

        public int Count => _inner.Count;

        public void Push(int value)
        {
            _inner.Push(value);
        }

        public int Pop()
        {
            if(_inner.TryPop(out int value))
            {
                return value;
            }
            else
            {
                return int.MinValue;
            }
        }
    }

    private static readonly List<Instance> _instances;

    static Stack()
    {
        _instances = new();
    }

    public static int Create(int _ignore)
    {
        Instance instance = new();
        _instances.Add(instance);
        return _instances.Count - 1;
    }

    public static int Count(int instanceId)
    {
        if (instanceId < 0 || instanceId >= _instances.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }

        return _instances[instanceId].Count;
    }

    public static int Push(int instanceId, int value)
    {
        if (instanceId < 0 || instanceId >= _instances.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }

        _instances[instanceId].Push(value);
        return instanceId; // Return the instance ID for chaining purposes
    }

    public static int Pop(int instanceId)
    {
        if (instanceId < 0 || instanceId >= _instances.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }

        return _instances[instanceId].Pop();
    }
}