// Which biome the run is in: 0 = kitchen, 1 = dining room
public static class Biome
{
    public static int Current { get; private set; }
    public static event System.Action<int> Changed;

    public static void Reset() => Current = 0;

    public static void Set(int b)
    {
        Current = b;
        Changed?.Invoke(b);
    }
}