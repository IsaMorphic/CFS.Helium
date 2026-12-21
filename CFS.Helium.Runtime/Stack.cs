using System.Numerics;

namespace CFS.Helium.Runtime
{
    public static class Stack
    {
        private class Instance
        {
            private readonly List<BigInteger?> _inner;

            public Instance()
            {
                _inner = new();
            }

            public BigInteger? Count => _inner.Count;

            public BigInteger? Push(BigInteger? value)
            {
                _inner.Add(value);
                return value;
            }

            public BigInteger? Pop()
            {
                if (_inner.Count > 0)
                {
                    BigInteger? value = _inner[0];
                    _inner.RemoveAt(0);
                    return value;
                }
                else
                {
                    return null;
                }
            }

            public BigInteger? Peek()
            {
                if (_inner.Count > 0)
                {
                    return _inner[0];
                }
                else
                {
                    return null;
                }
            }

            public BigInteger? Get(BigInteger? index)
            {
                return _inner[(int?)index ?? -1];
            }

            public BigInteger? Set(BigInteger? index, BigInteger? value)
            {
                _inner[(int?)index ?? -1] = value;
                return value;
            }

            public BigInteger? Insert(BigInteger? index, BigInteger? value)
            {
                _inner.Insert((int?)index ?? -1, value);
                return value;
            }

            public BigInteger? Remove(BigInteger? index)
            {
                BigInteger? value = _inner[(int?)index ?? -1];
                _inner.RemoveAt((int?)index ?? -1);
                return value;
            }

            public BigInteger? Clear()
            {
                BigInteger? count = _inner.Count;
                _inner.Clear();
                return count;
            }

            public IEnumerable<BigInteger?> Iterate()
            {
                return _inner.ToArray();
            }
        }

        private static readonly Dictionary<int, Instance> _instances;

        static Stack()
        {
            _instances = new();
        }

        public static BigInteger? Create(BigInteger? _ignore)
        {
            Instance instance = new();
            _instances.Add(instance.GetHashCode(), instance);
            return instance.GetHashCode();
        }

        public static BigInteger? Delete(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.Remove((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Count;
            }
        }

        public static BigInteger? Count(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Count;
            }
        }

        public static BigInteger? Push(BigInteger? instanceId, BigInteger? value)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Push(value);
            }
        }

        public static BigInteger? Pop(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Pop();
            }
        }

        public static BigInteger? Peek(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Peek();
            }
        }

        public static BigInteger? Get(BigInteger? instanceId, BigInteger? index)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Get(index);
            }
        }

        public static BigInteger? Set(BigInteger? instanceId, BigInteger? index, BigInteger? value)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Set(index, value);
            }
        }

        public static BigInteger? Insert(BigInteger? instanceId, BigInteger? index, BigInteger? value)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Insert(index, value);
            }
        }

        public static BigInteger? Remove(BigInteger? instanceId, BigInteger? index)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Remove(index);
            }
        }

        public static BigInteger? Clear(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
            {
                throw new ArgumentOutOfRangeException(nameof(instanceId), "Invalid instance ID.");
            }
            else
            {
                return instance.Clear();
            }
        }

        public static IEnumerable<BigInteger?> Iterate(BigInteger? instanceId)
        {
            if (instanceId is null || !_instances.TryGetValue((int)instanceId.Value, out Instance? instance))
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