
namespace AdventOfCode
{
    public enum BinaryHeapType
    {
        MinHeap,
        MaxHeap
    }

    public class BinaryHeap<T>(int capacity, Func<T, T, bool> isGreater, BinaryHeapType type = BinaryHeapType.MinHeap)
    {
        readonly T[] Elements = new T[capacity];
        public int Length = 0;
        readonly Func<T, T, bool> IsGreater = isGreater;
        readonly BinaryHeapType Type = type;

        bool IsInOrder(T a, T b) =>
            Type == BinaryHeapType.MaxHeap ? IsGreater(a, b) : IsGreater(b, a);

        public void Add(T elem)
        {
            var index = Length;
            Elements[index] = elem;

            while (index > 0)
            {
                var nextIndex = index / 2;

                if (IsInOrder(Elements[nextIndex], Elements[index]))
                    break;

                (Elements[index], Elements[nextIndex]) = (Elements[nextIndex], Elements[index]);
                index = nextIndex;
            }

            Length++;
        }

        public T Pop()
        {
            var result = Elements[0];
            var index = 0;

            Length--;
            Elements[0] = Elements[Length];

            while (index * 2 + 1 < Length)
            {
                var nextIndex = index * 2 + 1;

                if (nextIndex + 1 < Length)
                    if (IsInOrder(Elements[nextIndex + 1], Elements[nextIndex]))
                        nextIndex++;

                if (IsInOrder(Elements[index], Elements[nextIndex]))
                    break;

                (Elements[index], Elements[nextIndex]) = (Elements[nextIndex], Elements[index]);
                index = nextIndex;
            }

            return result;
        }

        public T Top() => Elements.First();

        public bool Empty() => Length == 0;
    }
}
