using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Luisre4.Services
{
    public static class MemoryService
    {
        public const uint ProcessAllAccess = 0x0010 | 0x0020 | 0x0008 | 0x0400;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        public static IntPtr Open(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId) =>
            OpenProcess(dwDesiredAccess, bInheritHandle, dwProcessId);

        public static bool Read(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesRead) =>
            ReadProcessMemory(hProcess, lpBaseAddress, lpBuffer, nSize, out lpNumberOfBytesRead);

        public static bool Write(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesWritten) =>
            WriteProcessMemory(hProcess, lpBaseAddress, lpBuffer, nSize, out lpNumberOfBytesWritten);

        public static bool Close(IntPtr hObject) => CloseHandle(hObject);

        public static byte ReadByte(IntPtr hProc, long address)
        {
            byte[] buf = new byte[1];
            Read(hProc, new IntPtr(address), buf, 1, out _);
            return buf[0];
        }

        public static ushort ReadUInt16(IntPtr hProc, long address)
        {
            byte[] buf = new byte[2];
            Read(hProc, new IntPtr(address), buf, 2, out _);
            return BitConverter.ToUInt16(buf, 0);
        }

        public static bool TryGetGameProcessId(string processName, out int pid)
        {
            pid = 0;
            if (string.IsNullOrWhiteSpace(processName))
            {
                return false;
            }

            Process[] processes = Process.GetProcessesByName(processName);
            if (processes.Length == 0)
            {
                return false;
            }
            pid = processes[0].Id;
            return true;
        }
    }
}
