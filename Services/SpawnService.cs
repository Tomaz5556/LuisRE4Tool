#nullable enable
using System.Reflection;
using System.Text.Json;

namespace Luisre4.Services
{
    public class SpawnAddress
    {
        public string Label { get; set; } = string.Empty;
        public long Address { get; set; }
        public byte[] Values { get; set; } = [];
    }

    public class SpawnService
    {
        public const long EslNumberAddress = 0x03404B79;
        public const long ModoOpcaoAddress = 0x03404B68;
        public const long CapNumberAddress = 0x03404B63;
        public const long SwapperAddress = 0x006F404C;
        public const long IgnoreDoorAddress = 0x0609ABFE;
        public const long StageNumberAddress = 0x03404B5C;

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

        public static byte ReadCapNumber(IntPtr hProc)
        {
            return MemoryService.ReadByte(hProc, CapNumberAddress);
        }

        public static ushort ReadStageNumber(IntPtr hProc)
        {
            return MemoryService.ReadUInt16(hProc, StageNumberAddress);
        }

        private static List<SpawnAddress> LoadJsonList(string fileName)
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
            List<SpawnAddress> list = [];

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

                    list.Add(new SpawnAddress
                    {
                        Label = item.Label ?? string.Empty,
                        Address = addr,
                        Values = values
                    });
                }
            }
            return list;
        }

        public static List<SpawnAddress>? SelectList(byte eslNumber, byte modoOpcao)
        {
            if (modoOpcao == 0x03) // modoopcao = 03 (Modo História: Normal ou Separate Ways)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                if (new byte[] { 0x0D, 0x0E, 0x0F, 0x10, 0x11 }.Contains(eslNumber))
                {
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
            if (modoOpcao == 0x02) // modoopcao = 02 (Modo História: Fácil)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                return null;
            }
            if (modoOpcao == 0x0A) // modoopcao = 0A (Modo História: Profissional)
            {
                if (new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 }.Contains(eslNumber))
                {
                    string fileName = $"emleon{eslNumber:X2}.json";
                    return LoadJsonList(fileName);
                }
                return null;
            }
            if (modoOpcao == 0x04) // modoopcao = 04 (Assigment Ada ou Mercenários: Ilha e Waterworld)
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
            if (modoOpcao == 0x05) // modoopcao = 05 (Mercenários: Vila e Castelo)
            {
                if (eslNumber == 0x0B)
                {
                    return LoadJsonList("omake01.json");
                }
                return null;
            }
            return null;
        }

        public static List<SpawnAddress> FilterByCapNumber(List<SpawnAddress> lista, byte capNumber)
        {
            List<SpawnAddress> listaFiltrada = [];
            foreach (var addr in lista)
            {
                // Pular a injeção do r113 se o capitulo não for o 2-2 para evitar que a Ashley apareça antes
                if (addr.Label == "r113" && capNumber >= 0x00 && capNumber <= 0x03)
                {
                    continue;
                }
                listaFiltrada.Add(addr);
            }
            return listaFiltrada;
        }
        
        public static byte[] GetSwapperValues(byte capNumber, ushort stageNumber)
        {
            // Trocar o Luis pela Ashley no r30c (5-1) e r333
            if (capNumber == 0x0E || stageNumber == 0x0333)
            {
                return [0x74, 0x19];
            }
            return [0xEB, 0x0E];
        }
        
        // Permite avançar de fase sem Ashley por perto
        public static byte[] GetIgnoreDoorValues()
        {
            return [0xE9, 0xBE, 0x00, 0x00, 0x00, 0x90];
        }

        // Valores originais do jogo para restaurar ao cancelar
        public static byte[] GetSwapperOriginalValues()
        {
            return [0x74, 0x19];
        }
        public static byte[] GetIgnoreDoorOriginalValues()
        {
            return [0x0F, 0x85, 0xBD, 0x00, 0x00, 0x00];
        }

        public static void RestoreOriginalValues(IntPtr hProc)
        {
            byte[] swapperOriginal = GetSwapperOriginalValues();
            MemoryService.Write(hProc, new IntPtr(SwapperAddress), swapperOriginal, swapperOriginal.Length, out _);

            byte[] ignoreDoorOriginal = GetIgnoreDoorOriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreDoorAddress), ignoreDoorOriginal, ignoreDoorOriginal.Length, out _);
        }

        private sealed class JsonAddress
        {
            public string? Label { get; set; }
            public string? Address { get; set; }
            public string? Values { get; set; }
        }
    }
}
