namespace CFS.Helium.Runtime
{
    public static class Stack
    {
        private class Instance
        {
            private readonly List<long> _inner;

            public Instance()
            {
                _inner = new();
            }

            public long Count => _inner.Count;

            public long Push(long value)
            {
                _inner.Add(value);
                return value;
            }

            public long Pop()
            {
                if (_inner.Count > 0)
                {
                    long value = _inner[0];
                    _inner.RemoveAt(0);
                    return value;
                }
                else
                {
                    return long.MinValue;
                }
            }

            public long Peek()
            {
                if (_inner.Count > 0)
                {
                    return _inner[0];
                }
                else
                {
                    return long.MinValue;
                }
            }

            public long Get(long index)
            {
                return _inner[(int)index];
            }

            public long Set(long index, long value)
            {
                _inner[(int)index] = value;
                return value;
            }

            public long Insert(long index, long value)
            {
                _inner.Insert((int)index, value);
                return value;
            }

            public long Remove(long index)
            {
                long value = _inner[(int)index];
                _inner.RemoveAt((int)index);
                return value;
            }

            public long Clear()
            {
                long count = _inner.Count;
                _inner.Clear();
                return count;
            }

            public IEnumerable<long> Iterate()
            {
                return _inner.ToArray();
            }
        }

        private static readonly Dictionary<long, Instance> _instances;

        private static long _instanceCount;

        static Stack()
        {
            _instances = new();
        }

        public static long Create(long _ignore)
        {
            _instances.Add(_instanceCount, new());
            return _instanceCount++;
        }

        public static long Delete(long instanceId)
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

        public static long Count(long instanceId)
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

        public static long Push(long instanceId, long value)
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

        public static long Pop(long instanceId)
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

        public static long Peek(long instanceId)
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

        public static long Get(long instanceId, long index)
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

        public static long Set(long instanceId, long index, long value)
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

        public static long Insert(long instanceId, long index, long value)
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

        public static long Remove(long instanceId, long index)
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

        public static long Clear(long instanceId)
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

        public static IEnumerable<long> Iterate(long instanceId)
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
}