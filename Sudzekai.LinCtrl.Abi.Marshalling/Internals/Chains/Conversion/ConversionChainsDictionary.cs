namespace Sudzekai.LinCtrl.Abi.Marshalling.Internals.Chains.Conversion
{
    internal static partial class ConversionChainsDictionary
    {
        public static void RegisterAll()
        {
            Converter.AddConversionChain(String);
            Converter.AddConversionChain(StringArray);
            Converter.AddConversionChain(StringList);
            Converter.AddConversionChain(StringIList);
            Converter.AddConversionChain(StringReadOnlyList);
            Converter.AddConversionChain(StringCollection);
            Converter.AddConversionChain(StringReadOnlyCollection);
            Converter.AddConversionChain(StringEnumerable);
            Converter.AddConversionChain(StringHashSet);
            Converter.AddConversionChain(StringSet);
            Converter.AddConversionChain(StringReadOnlySet);
            Converter.AddConversionChain(StringQueue);
            Converter.AddConversionChain(StringStack);
            Converter.AddConversionChain(StringLinkedList);
            Converter.AddConversionChain(StringMemory);
            Converter.AddConversionChain(StringReadOnlyMemory);
            Converter.AddConversionChain(StringArraySegment);
            Converter.AddConversionChain(StringImmutableArray);
            Converter.AddConversionChain(StringImmutableList);
        }
    }
}