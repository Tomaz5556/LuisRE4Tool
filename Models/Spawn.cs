namespace Luisre4.Models
{
    public class Spawn
    {
        public string Name { get; set; } = string.Empty;
        public int ProcessId { get; set; }
        public IntPtr Handle { get; set; } = IntPtr.Zero;
        public bool IsRunning { get; set; }
    }
}
