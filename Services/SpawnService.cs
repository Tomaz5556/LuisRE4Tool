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
        public const long EslNumber = 0x03404B79;
        public const long CapNumber = 0x03404B63;
        public const long Swapper = 0x006F404C;
        public const long IgnoreAttack1 = 0x0045DFC5;
        public const long IgnoreAttack2 = 0x005ACF52;
        public const long IgnoreAttack3 = 0x006EA7B3;
        public const long IgnoreAttack4 = 0x00775BA2;
        public const long IgnoreDoor = 0x0609ABFE;
        public const long StageNumber = 0x03404B5C;
        public const long RemoveEnemiesr1001 = 0x0073E9EF;
        public const long RemoveEnemiesr1002 = 0x0073E9F8;
        public const long RemoveEnemiesr106 = 0x0074A300;

        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static byte ReadEslNumber(IntPtr hProc)
        {
            return MemoryService.ReadByte(hProc, EslNumber);
        }

        public static byte ReadCapNumber(IntPtr hProc)
        {
            return MemoryService.ReadByte(hProc, CapNumber);
        }

        public static ushort ReadStageNumber(IntPtr hProc)
        {
            return MemoryService.ReadUInt16(hProc, StageNumber);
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

        public static List<SpawnAddress>? SelectList(byte eslNumber)
        {
            string? fileName = eslNumber switch
            {
                0x00 => "emleon00.json",
                0x01 => "emleon01.json",
                0x02 => "emleon02.json",
                0x03 => "emleon03.json",
                0x04 => "emleon04.json",
                0x05 => "emleon05.json",
                0x06 => "emleon06.json",
                0x07 => "emleon07.json",
                0x0A => "omake00.json",
                0x0B => "omake01.json",
                0x0C => "omake02.json",
                0x0D => "omake03.json",
                0x0E => "omake04.json",
                0x0F => "omake05.json",
                0x10 => "omake06.json",
                0x11 => "omake07.json",
                _    => null
            };
            if (fileName == null)
            {
                return null;
            }
            return LoadJsonList(fileName);
        }
        // Pular a injeção do r113 se o capitulo não for o 2-2 para evitar que a Ashley apareça antes
        public static List<SpawnAddress> FilterByCapNumber(List<SpawnAddress> lista, byte capNumber)
        {
            List<SpawnAddress> listaFiltrada = [];
            foreach (var addr in lista)
            {
                if (addr.Label == "r113" && capNumber >= 0x00 && capNumber <= 0x03)
                {
                    continue;
                }
                listaFiltrada.Add(addr);
            }
            return listaFiltrada;
        }
        // Trocar o Luis pela Ashley no r30c (5-1) e r333
        public static byte[] GetSwapperValues(byte capNumber, ushort stageNumber)
        {
            if (capNumber == 0x0E || stageNumber == 0x0333)
            {
                return [0x74, 0x19];
            }
            return [0xEB, 0x0E];
        }
        // Luis com vida infinita e Ashley ignora todos os ataques
        public static byte[] GetIgnoreAttack1Values()
        {
            return [0xEB, 0x33];
        }
        public static byte[] GetIgnoreAttack2Values()
        {
            return [0x83, 0xAE, 0x5E, 0x5F, 0x00];
        }
        public static byte[] GetIgnoreAttack3Values()
        {
            return [0xEB, 0x7E];
        }
        public static byte[] GetIgnoreAttack4Values()
        {
            return [0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90, 0x90];
        }
        // Permite avançar de fase sem Ashley por perto
        public static byte[] GetIgnoreDoorValues()
        {
            return [0xE9, 0xBE, 0x00, 0x00, 0x00, 0x90];
        }
        // Corrigir crash do Luis no r100
        public static byte[] GetRemoveEnemiesr1001Values()
        {
            return [0x90, 0x90, 0x90, 0x90, 0x90];
        }
        public static byte[] GetRemoveEnemiesr1002Values()
        {
            return [0x90, 0x90, 0x90, 0x90, 0x90];
        }
        // Eliminar o gatilho para inserir o Luis no r106
        public static byte[] GetRemoveEnemiesr106Values()
        {
            return [0x90, 0x90, 0x90, 0x90, 0x90];
        }

        // Valores originais do jogo para restaurar ao cancelar
        public static byte[] GetSwapperOriginalValues()
        {
            return [0x74, 0x19];
        }
        public static byte[] GetIgnoreAttack1OriginalValues()
        {
            return [0xE8, 0x5D];
        }
        public static byte[] GetIgnoreAttack2OriginalValues()
        {
            return [0x66, 0x29, 0xBE, 0x8E, 0x5F];
        }
        public static byte[] GetIgnoreAttack3OriginalValues()
        {
            return [0x0F, 0x87];
        }
        public static byte[] GetIgnoreAttack4OriginalValues()
        {
            return [0x66, 0xC7, 0x82, 0x8E, 0x5F, 0x00, 0x00, 0xFF, 0xFF];
        }
        public static byte[] GetIgnoreDoorOriginalValues()
        {
            return [0x0F, 0x85, 0xBD, 0x00, 0x00, 0x00];
        }
        public static byte[] GetRemoveEnemiesr1001OriginalValues()
        {
            return [0xE8, 0xD9, 0x99, 0xCC, 0xFF];
        }
        public static byte[] GetRemoveEnemiesr1002OriginalValues()
        {
            return [0xE8, 0xD0, 0x99, 0xCC, 0xFF];
        }
        public static byte[] GetRemoveEnemiesr106OriginalValues()
        {
            return [0xE8, 0xC8, 0xE0, 0xCB, 0xFF];
        }

        public static void RestoreOriginalValues(IntPtr hProc)
        {
            byte[] swapperOriginal = GetSwapperOriginalValues();
            MemoryService.Write(hProc, new IntPtr(Swapper), swapperOriginal, swapperOriginal.Length, out _);
            byte[] ignoreAttack1Original = GetIgnoreAttack1OriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreAttack1), ignoreAttack1Original, ignoreAttack1Original.Length, out _);
            byte[] ignoreAttack2Original = GetIgnoreAttack2OriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreAttack2), ignoreAttack2Original, ignoreAttack2Original.Length, out _);
            byte[] ignoreAttack3Original = GetIgnoreAttack3OriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreAttack3), ignoreAttack3Original, ignoreAttack3Original.Length, out _);
            byte[] ignoreAttack4Original = GetIgnoreAttack4OriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreAttack4), ignoreAttack4Original, ignoreAttack4Original.Length, out _);
            byte[] ignoreDoorOriginal = GetIgnoreDoorOriginalValues();
            MemoryService.Write(hProc, new IntPtr(IgnoreDoor), ignoreDoorOriginal, ignoreDoorOriginal.Length, out _);
            byte[] removeEnemiesr1001Original = GetRemoveEnemiesr1001OriginalValues();
            MemoryService.Write(hProc, new IntPtr(RemoveEnemiesr1001), removeEnemiesr1001Original, removeEnemiesr1001Original.Length, out _);
            byte[] removeEnemiesr1002Original = GetRemoveEnemiesr1002OriginalValues();
            MemoryService.Write(hProc, new IntPtr(RemoveEnemiesr1002), removeEnemiesr1002Original, removeEnemiesr1002Original.Length, out _);
            byte[] removeEnemiesr106Original = GetRemoveEnemiesr106OriginalValues();
            MemoryService.Write(hProc, new IntPtr(RemoveEnemiesr106), removeEnemiesr106Original, removeEnemiesr106Original.Length, out _);
        }

        private sealed class JsonAddress
        {
            public string? Label { get; set; }
            public string? Address { get; set; }
            public string? Values { get; set; }
        }
    }
}
