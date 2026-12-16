using Sudzekai.LinCtrl.Abi.Marshalling.Objects;
using System.Collections.Immutable;
using System.Runtime.InteropServices;
using static Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion.DeallocatorsDictionary;
using DotNetMarshal = System.Runtime.InteropServices.Marshal;

namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion
{
    internal static partial class ConversionChainsDictionary
    {
        #region StringArray

        private static readonly ConversionChain<string[], StringArrayView> StringArray
            = new(StringArrayViewToArray, StringArrayToView);

        private static unsafe string[] StringArrayViewToArray(
            StringArrayView source)
        {
            if (source.Count == 0)
                return [];

            var result = new string[source.Count];

            for (int i = 0; i < source.Count; i++)
                result[i] = StringViewToString(source.Array[i]);

            return result;
        }

        private static StringArrayView StringArrayToView(string[] source)
        {
            ArgumentNullException.ThrowIfNull(source);

            return SpanToView(source);
        }

        #endregion

        #region List

        private static readonly ConversionChain<List<string>, StringArrayView> StringList
            = new(StringArrayViewToList, ListToView);

        private static unsafe List<string> StringArrayViewToList(
            StringArrayView source)
        {
            var result = new List<string>(source.Count);

            for (int i = 0; i < source.Count; i++)
                result.Add(StringViewToString(source.Array[i]));

            return result;
        }

        private static StringArrayView ListToView(List<string> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            return SpanToView(CollectionsMarshal.AsSpan(source));
        }

        #endregion

        #region IList

        private static readonly ConversionChain<IList<string>, StringArrayView> StringIList
            = new(StringArrayViewToIList, IListToView);

        private static IList<string> StringArrayViewToIList(
            StringArrayView source)
            => StringArrayViewToList(source);

        private static StringArrayView IListToView(IList<string> source)
            => EnumerableToView(source);

        #endregion

        #region IReadOnlyList

        private static readonly ConversionChain<IReadOnlyList<string>, StringArrayView> StringReadOnlyList
            = new(StringArrayViewToReadOnlyList, ReadOnlyListToView);

        private static IReadOnlyList<string> StringArrayViewToReadOnlyList(
            StringArrayView source)
            => StringArrayViewToArray(source);

        private static StringArrayView ReadOnlyListToView(
            IReadOnlyList<string> source)
            => EnumerableToView(source);

        #endregion

        #region ICollection

        private static readonly ConversionChain<ICollection<string>, StringArrayView> StringCollection
            = new(StringArrayViewToCollection, CollectionToView);

        private static ICollection<string> StringArrayViewToCollection(
            StringArrayView source)
            => StringArrayViewToList(source);

        private static StringArrayView CollectionToView(
            ICollection<string> source)
            => EnumerableToView(source);

        #endregion

        #region IReadOnlyCollection

        private static readonly ConversionChain<IReadOnlyCollection<string>, StringArrayView> StringReadOnlyCollection
            = new(StringArrayViewToReadOnlyCollection, ReadOnlyCollectionToView);

        private static IReadOnlyCollection<string> StringArrayViewToReadOnlyCollection(
            StringArrayView source)
            => StringArrayViewToArray(source);

        private static StringArrayView ReadOnlyCollectionToView(
            IReadOnlyCollection<string> source)
            => EnumerableToView(source);

        #endregion

        #region IEnumerable

        private static readonly ConversionChain<IEnumerable<string>, StringArrayView> StringEnumerable
            = new(StringArrayViewToEnumerable, EnumerableToView);

        private static IEnumerable<string> StringArrayViewToEnumerable(
            StringArrayView source)
            => StringArrayViewToArray(source);

        private static unsafe StringArrayView EnumerableToView(
            IEnumerable<string> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            if (source is string[] array)
                return StringArrayToView(array);

            if (source is List<string> list)
                return ListToView(list);

            if (source.TryGetNonEnumeratedCount(out int count))
                return CountedEnumerableToView(source, count);

            if (source is IReadOnlyCollection<string> collection)
                return CountedEnumerableToView(source, collection.Count);

            List<StringView> views = [];
            nint address = 0;

            try
            {
                foreach (var str in source)
                {
                    views.EnsureCapacity(checked(views.Count + 1));
                    views.Add(StringToView(str));
                }

                if (views.Count == 0)
                    return default;

                var span = CollectionsMarshal.AsSpan(views);

                int size = checked(sizeof(StringView) * span.Length);

                address = DotNetMarshal.AllocCoTaskMem(size);

                span.CopyTo(new Span<StringView>(
                    (void*)address,
                    span.Length));

                return new StringArrayView(
                    (StringView*)address,
                    span.Length);
            }
            catch
            {
                foreach (var view in views)
                    FreeStringView(view);

                DotNetMarshal.FreeCoTaskMem(address);

                throw;
            }
        }

        #endregion

        #region HashSet

        private static readonly ConversionChain<HashSet<string>, StringArrayView> StringHashSet
            = new(StringArrayViewToHashSet, HashSetToView);

        private static unsafe HashSet<string> StringArrayViewToHashSet(
            StringArrayView source)
        {
            var result = new HashSet<string>(source.Count);

            for (int i = 0; i < source.Count; i++)
                result.Add(StringViewToString(source.Array[i]));

            return result;
        }

        private static StringArrayView HashSetToView(HashSet<string> source)
            => EnumerableToView(source);

        #endregion

        #region ISet

        private static readonly ConversionChain<ISet<string>, StringArrayView> StringSet
            = new(StringArrayViewToSet, SetToView);

        private static ISet<string> StringArrayViewToSet(
            StringArrayView source)
            => StringArrayViewToHashSet(source);

        private static StringArrayView SetToView(ISet<string> source)
            => EnumerableToView(source);

        #endregion

        #region IReadOnlySet

        private static readonly ConversionChain<IReadOnlySet<string>, StringArrayView> StringReadOnlySet
            = new(StringArrayViewToReadOnlySet, ReadOnlySetToView);

        private static IReadOnlySet<string> StringArrayViewToReadOnlySet(
            StringArrayView source)
            => StringArrayViewToHashSet(source);

        private static StringArrayView ReadOnlySetToView(
            IReadOnlySet<string> source)
            => EnumerableToView(source);

        #endregion

        #region Queue

        private static readonly ConversionChain<Queue<string>, StringArrayView> StringQueue
            = new(StringArrayViewToQueue, QueueToView);

        private static unsafe Queue<string> StringArrayViewToQueue(
            StringArrayView source)
        {
            var result = new Queue<string>(source.Count);

            for (int i = 0; i < source.Count; i++)
                result.Enqueue(StringViewToString(source.Array[i]));

            return result;
        }

        private static StringArrayView QueueToView(Queue<string> source)
            => EnumerableToView(source);

        #endregion

        #region Stack

        private static readonly ConversionChain<Stack<string>, StringArrayView> StringStack
            = new(StringArrayViewToStack, StackToView);

        private static unsafe Stack<string> StringArrayViewToStack(
            StringArrayView source)
        {
            var result = new Stack<string>(source.Count);

            for (int i = source.Count - 1; i >= 0; i--)
                result.Push(StringViewToString(source.Array[i]));

            return result;
        }

        private static StringArrayView StackToView(Stack<string> source)
            => EnumerableToView(source);

        #endregion

        #region LinkedList

        private static readonly ConversionChain<LinkedList<string>, StringArrayView> StringLinkedList
            = new(StringArrayViewToLinkedList, LinkedListToView);

        private static unsafe LinkedList<string> StringArrayViewToLinkedList(
            StringArrayView source)
        {
            var result = new LinkedList<string>();

            for (int i = 0; i < source.Count; i++)
                result.AddLast(StringViewToString(source.Array[i]));

            return result;
        }

        private static StringArrayView LinkedListToView(
            LinkedList<string> source)
            => EnumerableToView(source);

        #endregion

        #region Memory

        private static readonly ConversionChain<Memory<string>, StringArrayView> StringMemory
            = new(StringArrayViewToMemory, MemoryToView);

        private static Memory<string> StringArrayViewToMemory(
            StringArrayView source)
            => StringArrayViewToArray(source).AsMemory();

        private static StringArrayView MemoryToView(Memory<string> source)
            => SpanToView(source.Span);

        #endregion

        #region ReadOnlyMemory

        private static readonly ConversionChain<ReadOnlyMemory<string>, StringArrayView> StringReadOnlyMemory
            = new(StringArrayViewToReadOnlyMemory, ReadOnlyMemoryToView);

        private static ReadOnlyMemory<string> StringArrayViewToReadOnlyMemory(
            StringArrayView source)
            => StringArrayViewToArray(source);

        private static StringArrayView ReadOnlyMemoryToView(
            ReadOnlyMemory<string> source)
            => SpanToView(source.Span);

        #endregion

        #region ArraySegment

        private static readonly ConversionChain<ArraySegment<string>, StringArrayView> StringArraySegment
            = new(StringArrayViewToArraySegment, ArraySegmentToView);

        private static ArraySegment<string> StringArrayViewToArraySegment(
            StringArrayView source)
            => new(StringArrayViewToArray(source));

        private static StringArrayView ArraySegmentToView(
            ArraySegment<string> source)
            => SpanToView(source.AsSpan());

        #endregion

        #region ImmutableArray

        private static readonly ConversionChain<ImmutableArray<string>, StringArrayView> StringImmutableArray
            = new(StringArrayViewToImmutableArray, ImmutableArrayToView);

        private static ImmutableArray<string> StringArrayViewToImmutableArray(
            StringArrayView source)
            => ImmutableCollectionsMarshal.AsImmutableArray(
                StringArrayViewToArray(source));

        private static StringArrayView ImmutableArrayToView(
            ImmutableArray<string> source)
            => SpanToView(source.AsSpan());

        #endregion

        #region ImmutableList

        private static readonly ConversionChain<ImmutableList<string>, StringArrayView> StringImmutableList
            = new(StringArrayViewToImmutableList, ImmutableListToView);

        private static ImmutableList<string> StringArrayViewToImmutableList(
            StringArrayView source)
            => StringArrayViewToArray(source).ToImmutableList();

        private static StringArrayView ImmutableListToView(
            ImmutableList<string> source)
            => EnumerableToView(source);

        #endregion

        #region Shared methods

        private static unsafe StringArrayView SpanToView(
            ReadOnlySpan<string> source)
        {
            if (source.IsEmpty)
                return default;

            int size = checked(sizeof(StringView) * source.Length);

            var array = (StringView*)DotNetMarshal.AllocCoTaskMem(size);

            int initialized = 0;

            try
            {
                for (; initialized < source.Length; initialized++)
                    array[initialized] = StringToView(source[initialized]);

                return new StringArrayView(array, source.Length);
            }
            catch
            {
                for (int i = 0; i < initialized; i++)
                    FreeStringView(array[i]);

                DotNetMarshal.FreeCoTaskMem((nint)array);

                throw;
            }
        }

        private static unsafe StringArrayView CountedEnumerableToView(
            IEnumerable<string> source,
            int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);

            int size = checked(sizeof(StringView) * count);

            var array = count == 0
                ? null
                : (StringView*)DotNetMarshal.AllocCoTaskMem(size);

            int initialized = 0;

            try
            {
                foreach (var str in source)
                {
                    if (initialized >= count)
                        throw new InvalidOperationException(
                            "Collection count has changed");

                    array[initialized] = StringToView(str);
                    initialized++;
                }

                if (initialized != count)
                    throw new InvalidOperationException(
                        "Collection count has changed");

                return new StringArrayView(array, initialized);
            }
            catch
            {
                for (int i = 0; i < initialized; i++)
                    FreeStringView(array[i]);

                DotNetMarshal.FreeCoTaskMem((nint)array);

                throw;
            }
        }

        #endregion
    }
}