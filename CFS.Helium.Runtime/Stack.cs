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

        public int Push(int value)
        {
            _inner.Push(value);
            return value;
        }

        public int Pop()
        {
            if (_inner.TryPop(out int value))
            {
                return value;
            }
            else
            {
                return int.MinValue;
            }
        }

        public IEnumerable<int> Iterate()
        {
            return _inner.ToArray();
        }
    }

    private static readonly Dictionary<int, Instance> _instances;

    static Stack()
    {
        _instances = new();
    }

    public static int Create(int _ignore)
    {
        int instanceId = _instances.Count;
        _instances.Add(instanceId, new());
        return instanceId;
    }

    public static int Delete(int instanceId)
    {
        if (!_instances.Remove(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Count;
        }
    }

    public static int Count(int instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Count;
        }
    }

    public static int Push(int instanceId, int value)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Push(value);
        }
    }

    public static int Pop(int instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Pop();
        }
    }

    public static IEnumerable<int> Iterate(int instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Iterate();
        }
    }
}