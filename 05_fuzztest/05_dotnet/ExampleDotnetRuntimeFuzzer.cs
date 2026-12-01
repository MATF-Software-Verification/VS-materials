internal sealed class IPAddressFuzzer : IFuzzer
{
    public string[] TargetAssemblies => ["System.Net.Primitives"];
    public string[] TargetCoreLibPrefixes => [];

    public void FuzzTarget(ReadOnlySpan<byte> bytes)
    {
        using var chars = PooledBoundedMemory<char>.Rent(
            MemoryMarshal.Cast<byte, char>(bytes),
            PoisonPagePlacement.After);

        _ = IPAddress.TryParse(chars.Span, out _);
    }
}
