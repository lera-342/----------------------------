public static class CartEvents
{
    public static event Action? CartChanged;

    public static void Raise() => CartChanged?.Invoke();
}