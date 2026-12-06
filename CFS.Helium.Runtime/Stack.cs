namespace CFS.Helium.Runtime;

public static class Stack
{
    private class Instance
    {
        private readonly List<int> _inner;

        public Instance()
        {
            _inner = new();
        }

        public int Count => _inner.Count;

        public int Push(int value)
        {
            _inner.Add(value);
            return value;
        }

        public int Pop()
        {
            if (_inner.Count > 0)
            {
                int value = _inner[0];
                _inner.RemoveAt(0);
                return value;
            }
            else
            {
                return int.MinValue;
            }
        }

        public int Peek()
        {
            if (_inner.Count > 0)
            {
                return _inner[0];
            }
            else
            {
                return int.MinValue;
            }
        }

        public int Get(int index)
        {
            return _inner[index];
        }

        public int Set(int index, int value)
        {
            _inner[index] = value;
            return value;
        }

        public int Insert(int index, int value)
        {
            _inner.Insert(index, value);
            return value;
        }

        public int Remove(int index)
        {
            int value = _inner[index];
            _inner.RemoveAt(index);
            return value;
        }

        public int Clear()
        {
            int count = _inner.Count;
            _inner.Clear();
            return count;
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

    public static int Peek(int instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Peek();
        }
    }

    public static int Get(int instanceId, int index)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Get(index);
        }
    }

    public static int Set(int instanceId, int index, int value)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Set(index, value);
        }
    }

    public static int Insert(int instanceId, int index, int value)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Insert(index, value);
        }
    }

    public static int Remove(int instanceId, int index)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Remove(index);
        }
    }

    public static int Clear(int instanceId)
    {
        if (!_instances.TryGetValue(instanceId, out Instance? instance))
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
        }
        else
        {
            return instance.Clear();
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