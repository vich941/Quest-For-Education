public static class ReturnToMapSignal
{
    public enum Mode { None, ShowMapDirect, PlayVideoThenMap }
    public static Mode mode = Mode.None;

    public static void Reset() => mode = Mode.None;
}
