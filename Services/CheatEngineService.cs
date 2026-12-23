#nullable enable
using System.Reflection;
using System.Text.Json;

namespace Luisre4.Services
{
    public class CheatAddress
    {
        public string Label { get; set; } = string.Empty;
        public long Address { get; set; }
        public byte[] Values { get; set; } = [];
    }

    public class CheatEngineService
    {
        // Endereços do identificador esl.CT (ficam no código)
        public const long EslNumberAddress = 0x03404B79;
        public const long ModoOpcaoAddress = 0x03404B68;

        // Endereços de controle (placeholders - endereços reais carregados dos JSONs)
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static byte ReadEslNumber(IntPtr hProc)
        {
            return MemoryService.ReadByte(hProc, EslNumberAddress);
        }

        public static byte ReadModoOpcao(IntPtr hProc)
        {
            return MemoryService.ReadByte(hProc, ModoOpcaoAddress);
        }

        private static List<CheatAddress> LoadJsonList(string fileName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            string resourceName = $"Luisre4.Data.{fileName}";
            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                return [];
            }
            using StreamReader reader = new(stream);
            string json = reader.ReadToEnd();

            List<JsonAddress>? items = JsonSerializer.Deserialize<List<JsonAddress>>(json, SerializerOptions);
            List<CheatAddress> list = [];

            if (items != null)
            {
                foreach (JsonAddress item in items)
                {
                    long addr = 0;
                    if (item.Address != null && item.Address.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    {
                        addr = Convert.ToInt64(item.Address[2..], 16);
                    }

                    byte[] values = [];
                    if (!string.IsNullOrWhiteSpace(item.Values))
                    {
                        string[] parts = item.Values.Split([' '], StringSplitOptions.RemoveEmptyEntries);
                        values = new byte[parts.Length];
                        for (int i = 0; i < parts.Length; i++)
                        {
                            values[i] = Convert.ToByte(parts[i], 16);
                        }
                    }

                    list.Add(new CheatAddress
                    {
                        Label = item.Label ?? string.Empty,
                        Address = addr,
                        Values = values
                    });
                }
            }

            return list;
        }

        public static List<CheatAddress>? SelectList(byte eslNumber, byte modoOpcao)
        {
            // modoopcao = 03
            if (modoOpcao == 0x03)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                if (new byte[] { 0x0D, 0x0E, 0x0F, 0x10, 0x11 }.Contains(eslNumber))
                {
                    // omake03 até omake07
                    int index = eslNumber - 0x0D;
                    string[] omakeFiles = ["omake03.json", "omake04.json", "omake05.json", "omake06.json", "omake07.json"];
                    if (index >= 0 && index < omakeFiles.Length)
                    {
                        return LoadJsonList(omakeFiles[index]);
                    }
                    return null;
                }
                return null;
            }

            // modoopcao = 02 (eslnumber 00-07)
            if (modoOpcao == 0x02)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                return null;
            }

            // modoopcao = 0A (eslnumber 00-07)
            if (modoOpcao == 0x0A)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                return null;
            }

            // modoopcao = 04
            if (modoOpcao == 0x04)
            {
                if (eslNumber == 0x0A)
                {
                    return LoadJsonList("omake00.json");
                }
                if (eslNumber == 0x0C)
                {
                    return LoadJsonList("omake02.json");
                }
                return null;
            }

            // modoopcao = 05 (eslnumber 0B)
            if (modoOpcao == 0x05)
            {
                if (eslNumber == 0x0B)
                {
                    return LoadJsonList("omake01.json");
                }
                return null;
            }

            // outro caso: não faz nada
            return null;
        }

        private sealed class JsonAddress
        {
            public string? Label { get; set; }
            public string? Address { get; set; }
            public string? Values { get; set; }
        }
    }
}
