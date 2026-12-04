using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

[assembly: AssemblyTitle("Save Decoder Studio")]
[assembly: AssemblyProduct("Save Decoder Studio")]
[assembly: AssemblyVersion("2.1.0.0")]
[assembly: AssemblyFileVersion("2.1.0.0")]

namespace SaveDecoderPortable
{
    public class GamePreset
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ShortTag { get; set; }
        public string Algo { get; set; }
        public string WinPath { get; set; }
        public string DefaultKey { get; set; }
        public string OutName { get; set; }
        public bool HasKey { get; set; }
        public string SamplePlain { get; set; }
        public string CompatFile { get; set; }
        public Dictionary<string, string> CompatEdit { get; set; }
    }

    public static class I18n
    {
        public static readonly string[] LangCodes = new[] { "es", "en", "pt", "zh", "fr" };
        public static readonly string[] LangNames = new[] { "Español (LatAm/ES)", "English", "Português", "中文 (Chinese)", "Français" };

        private static readonly Dictionary<string, Dictionary<string, string>> Strings = new Dictionary<string, Dictionary<string, string>>
        {
            {"es", new Dictionary<string, string> {
                {"subtitle", "Editor de partidas guardadas con respaldo automatico (.bak)"},
                {"badge", "v2.1 Portable · 11 Modos"},
                {"selectGame", "1. Selecciona el juego o formato:"},
                {"winPath", "Ruta en Windows:"},
                {"openDir", "Abrir"},
                {"formatKey", "Clave del formato:"},
                {"gzipEs3", "Comprimir con GZip al re-encriptar (ES3)"},
                {"btnOpen", "Abrir archivo de guardado..."},
                {"btnSample", "Probar ejemplo"},
                {"btnFormat", "Formatear JSON"},
                {"btnSave", "Re-encriptar y guardar (.bak seguro)"},
                {"safety", "Seguridad: al sobrescribir un save existente se crea automaticamente una copia .bak en la misma carpeta."},
                {"tabEditor", "2. Editor desencriptado"},
                {"tabCompat", "3. Juegos verificados (11 modos)"},
                {"ready", "Listo. Arrastra un archivo aqui o pulsa Abrir."},
                {"btnCopy", "Copiar"},
                {"btnMinify", "Minificar"},
                {"colGame", "Juego / Motor"},
                {"colFile", "Archivo"},
                {"colAlgo", "Algoritmo"},
                {"colEdit", "Datos editables"},
                {"dirMissing", "La carpeta del juego no existe en este equipo."},
                {"sampleOk", "Ejemplo encriptado y desencriptado"},
                {"decodedOk", "Desencriptado"},
                {"savedOk", "Guardado con respaldo .bak"},
                {"copiedOk", "Contenido copiado al portapapeles."},
                {"dlgOpen", "Seleccionar archivo de guardado"},
                {"errPrefix", "Error: "}
            }},
            {"en", new Dictionary<string, string> {
                {"subtitle", "Local save-file editor with automatic (.bak) backup"},
                {"badge", "v2.1 Portable · 11 Modes"},
                {"selectGame", "1. Select game or format:"},
                {"winPath", "Windows path:"},
                {"openDir", "Open"},
                {"formatKey", "Format key:"},
                {"gzipEs3", "Compress with GZip on re-encrypt (ES3)"},
                {"btnOpen", "Open save file..."},
                {"btnSample", "Run sample"},
                {"btnFormat", "Format JSON"},
                {"btnSave", "Re-encrypt & save (safe .bak)"},
                {"safety", "Safety: overwriting an existing save automatically creates a .bak backup in the same folder."},
                {"tabEditor", "2. Decoded editor"},
                {"tabCompat", "3. Verified games (11 modes)"},
                {"ready", "Ready. Drag a save file here or click Open."},
                {"btnCopy", "Copy"},
                {"btnMinify", "Minify"},
                {"colGame", "Game / Engine"},
                {"colFile", "File"},
                {"colAlgo", "Algorithm"},
                {"colEdit", "Editable data"},
                {"dirMissing", "Game folder does not exist on this PC."},
                {"sampleOk", "Sample encrypted & decoded"},
                {"decodedOk", "Decoded"},
                {"savedOk", "Saved with .bak backup"},
                {"copiedOk", "Copied to clipboard."},
                {"dlgOpen", "Select save file"},
                {"errPrefix", "Error: "}
            }},
            {"pt", new Dictionary<string, string> {
                {"subtitle", "Editor local de saves com backup automatico (.bak)"},
                {"badge", "v2.1 Portatil · 11 Modos"},
                {"selectGame", "1. Selecione o jogo ou formato:"},
                {"winPath", "Caminho no Windows:"},
                {"openDir", "Abrir"},
                {"formatKey", "Chave do formato:"},
                {"gzipEs3", "Comprimir com GZip ao re-criptografar (ES3)"},
                {"btnOpen", "Abrir arquivo de save..."},
                {"btnSample", "Testar exemplo"},
                {"btnFormat", "Formatar JSON"},
                {"btnSave", "Re-criptografar e salvar (.bak)"},
                {"safety", "Seguranca: ao sobrescrever um save existente, um backup .bak e criado automaticamente na mesma pasta."},
                {"tabEditor", "2. Editor descriptografado"},
                {"tabCompat", "3. Jogos verificados (11 modos)"},
                {"ready", "Pronto. Arraste um arquivo aqui ou clique em Abrir."},
                {"btnCopy", "Copiar"},
                {"btnMinify", "Minificar"},
                {"colGame", "Jogo / Motor"},
                {"colFile", "Arquivo"},
                {"colAlgo", "Algoritmo"},
                {"colEdit", "Dados editaveis"},
                {"dirMissing", "A pasta do jogo nao existe neste computador."},
                {"sampleOk", "Exemplo criptografado e descriptografado"},
                {"decodedOk", "Descriptografado"},
                {"savedOk", "Salvo com backup .bak"},
                {"copiedOk", "Copiado para a area de transferencia."},
                {"dlgOpen", "Selecionar arquivo de save"},
                {"errPrefix", "Erro: "}
            }},
            {"zh", new Dictionary<string, string> {
                {"subtitle", "本地游戏存档编辑器，覆写前自动创建 .bak 备份"},
                {"badge", "v2.1 便携版 · 11 种模式"},
                {"selectGame", "1. 选择游戏或存档格式:"},
                {"winPath", "Windows 存档路径:"},
                {"openDir", "打开"},
                {"formatKey", "格式密钥:"},
                {"gzipEs3", "重新加密时使用 GZip 压缩 (ES3)"},
                {"btnOpen", "打开存档文件..."},
                {"btnSample", "测试示例"},
                {"btnFormat", "格式化 JSON"},
                {"btnSave", "重新加密并保存 (.bak 备份)"},
                {"safety", "安全提示: 覆盖现有存档时，会自动在同一文件夹中创建 .bak 备份。"},
                {"tabEditor", "2. 解密编辑器"},
                {"tabCompat", "3. 已验证游戏 (11 种模式)"},
                {"ready", "就绪。将存档文件拖放到此处或点击打开。"},
                {"btnCopy", "复制"},
                {"btnMinify", "压缩"},
                {"colGame", "游戏 / 引擎"},
                {"colFile", "文件"},
                {"colAlgo", "算法"},
                {"colEdit", "可编辑数据"},
                {"dirMissing", "此电脑上未找到该游戏存档目录。"},
                {"sampleOk", "示例加密并解密成功"},
                {"decodedOk", "已解密"},
                {"savedOk", "已保存并生成 .bak 备份"},
                {"copiedOk", "已复制到剪贴板。"},
                {"dlgOpen", "选择游戏存档文件"},
                {"errPrefix", "错误: "}
            }},
            {"fr", new Dictionary<string, string> {
                {"subtitle", "Editeur local de sauvegardes avec copie .bak automatique"},
                {"badge", "v2.1 Portable · 11 Modes"},
                {"selectGame", "1. Selectionnez le jeu ou format :"},
                {"winPath", "Chemin Windows :"},
                {"openDir", "Ouvrir"},
                {"formatKey", "Cle du format :"},
                {"gzipEs3", "Compresser avec GZip au rechiffrement (ES3)"},
                {"btnOpen", "Ouvrir un fichier de sauvegarde..."},
                {"btnSample", "Tester exemple"},
                {"btnFormat", "Formater JSON"},
                {"btnSave", "Rechiffrer et enregistrer (.bak)"},
                {"safety", "Securite : ecraser une sauvegarde cree automatiquement une copie .bak dans le meme dossier."},
                {"tabEditor", "2. Editeur dechiffre"},
                {"tabCompat", "3. Jeux verifies (11 modes)"},
                {"ready", "Pret. Glissez un fichier ici ou cliquez sur Ouvrir."},
                {"btnCopy", "Copier"},
                {"btnMinify", "Minifier"},
                {"colGame", "Jeu / Moteur"},
                {"colFile", "Fichier"},
                {"colAlgo", "Algorithme"},
                {"colEdit", "Donnees modifiables"},
                {"dirMissing", "Le dossier du jeu est introuvable sur ce PC."},
                {"sampleOk", "Exemple chiffre et dechiffre"},
                {"decodedOk", "Dechiffre"},
                {"savedOk", "Enregistre avec sauvegarde .bak"},
                {"copiedOk", "Copie dans le presse-papiers."},
                {"dlgOpen", "Selectionner une sauvegarde"},
                {"errPrefix", "Erreur : "}
            }}
        };

        public static string T(string lang, string key)
        {
            Dictionary<string, string> dict;
            if (!Strings.TryGetValue(lang, out dict)) dict = Strings["en"];
            string val;
            return dict.TryGetValue(key, out val) ? val : key;
        }

        public static string DetectSystemLang()
        {
            try
            {
                string iso = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
                for (int i = 0; i < LangCodes.Length; i++) if (LangCodes[i] == iso) return iso;
            }
            catch { }
            return "en";
        }
    }

    public static class Lz4Block
    {
        public const int MaxDecompressedBytes = 128 * 1024 * 1024;

        public static byte[] Decode(byte[] src, int srcOffset, int srcLen, int expectedOutLen)
        {
            if (expectedOutLen < 0 || expectedOutLen > MaxDecompressedBytes) throw new InvalidDataException("Invalid LZ4 output size.");
            if (expectedOutLen == 0) return new byte[0];
            byte[] dst = new byte[expectedOutLen];
            int sp = srcOffset;
            int sEnd = srcOffset + srcLen;
            int dp = 0;

            while (sp < sEnd)
            {
                int token = src[sp++];
                int litLen = (token >> 4) & 0x0F;
                if (litLen == 15)
                {
                    int add;
                    do
                    {
                        if (sp >= sEnd) throw new InvalidDataException("LZ4 literal length overflow.");
                        add = src[sp++];
                        if (litLen > MaxDecompressedBytes - add) throw new InvalidDataException("LZ4 literal size limit exceeded.");
                        litLen += add;
                    } while (add == 255);
                }
                if (litLen > sEnd - sp || litLen > expectedOutLen - dp)
                {
                    throw new InvalidDataException("LZ4 literal bounds exceeded.");
                }
                Buffer.BlockCopy(src, sp, dst, dp, litLen);
                sp += litLen;
                dp += litLen;

                if (sp >= sEnd) break;

                if (sEnd - sp < 2) throw new InvalidDataException("LZ4 match offset truncated.");
                int offset = src[sp] | (src[sp + 1] << 8);
                sp += 2;
                if (offset <= 0 || offset > dp) throw new InvalidDataException("LZ4 invalid match offset.");

                int matchLen = (token & 0x0F) + 4;
                if ((token & 0x0F) == 15)
                {
                    int add;
                    do
                    {
                        if (sp >= sEnd) throw new InvalidDataException("LZ4 match length overflow.");
                        add = src[sp++];
                        if (matchLen > MaxDecompressedBytes - add) throw new InvalidDataException("LZ4 match size limit exceeded.");
                        matchLen += add;
                    } while (add == 255);
                }
                if (matchLen > expectedOutLen - dp)
                {
                    throw new InvalidDataException("LZ4 match output overflow.");
                }
                int mp = dp - offset;
                for (int i = 0; i < matchLen; i++)
                {
                    dst[dp++] = dst[mp++];
                }
            }
            if (dp != expectedOutLen)
            {
                throw new InvalidDataException("LZ4 decoded size mismatch.");
            }
            return dst;
        }

        public static byte[] Encode(byte[] src, int srcOffset, int srcLen)
        {
            if (srcLen == 0) return new byte[0];
            int sEnd = srcOffset + srcLen;
            int[] hashTable = new int[1 << 14];
            for (int i = 0; i < hashTable.Length; i++) hashTable[i] = -1;

            using (var ms = new MemoryStream())
            {
                int anchor = srcOffset;
                int sp = srcOffset;
                int matchLimit = sEnd - 5;
                int safeMatchEnd = sEnd - 5;

                while (sp < matchLimit)
                {
                    uint v = (uint)(src[sp] | (src[sp + 1] << 8) | (src[sp + 2] << 16) | (src[sp + 3] << 24));
                    int h = (int)(((v * 2654435761u) >> 18) & 0x3FFF);
                    int refPos = hashTable[h];
                    hashTable[h] = sp;

                    int dist = sp - refPos;
                    if (refPos >= srcOffset && dist > 0 && dist <= 65535 &&
                        src[refPos] == src[sp] && src[refPos + 1] == src[sp + 1] &&
                        src[refPos + 2] == src[sp + 2] && src[refPos + 3] == src[sp + 3])
                    {
                        int litLen = sp - anchor;
                        int mLen = 4;
                        while (sp + mLen < safeMatchEnd && src[refPos + mLen] == src[sp + mLen]) mLen++;

                        int tokenLit = litLen >= 15 ? 15 : litLen;
                        int tokenMatch = (mLen - 4) >= 15 ? 15 : (mLen - 4);
                        ms.WriteByte((byte)((tokenLit << 4) | tokenMatch));

                        if (litLen >= 15)
                        {
                            int rem = litLen - 15;
                            while (rem >= 255) { ms.WriteByte(255); rem -= 255; }
                            ms.WriteByte((byte)rem);
                        }
                        if (litLen > 0) ms.Write(src, anchor, litLen);

                        ms.WriteByte((byte)(dist & 0xFF));
                        ms.WriteByte((byte)((dist >> 8) & 0xFF));

                        if ((mLen - 4) >= 15)
                        {
                            int rem = (mLen - 4) - 15;
                            while (rem >= 255) { ms.WriteByte(255); rem -= 255; }
                            ms.WriteByte((byte)rem);
                        }

                        sp += mLen;
                        anchor = sp;
                    }
                    else
                    {
                        sp++;
                    }
                }

                int lastLit = sEnd - anchor;
                int lastToken = (lastLit >= 15 ? 15 : lastLit) << 4;
                ms.WriteByte((byte)lastToken);
                if (lastLit >= 15)
                {
                    int rem = lastLit - 15;
                    while (rem >= 255) { ms.WriteByte(255); rem -= 255; }
                    ms.WriteByte((byte)rem);
                }
                if (lastLit > 0) ms.Write(src, anchor, lastLit);

                return ms.ToArray();
            }
        }
    }

    public static class LzStringCodec
    {
        private const string KeyStrBase64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";

        public static string CompressToBase64(string input)
        {
            if (input == null) return "";
            string res = Compress(input, 6, a => KeyStrBase64[a]);
            switch (res.Length % 4)
            {
                default:
                case 0: return res;
                case 1: return res + "===";
                case 2: return res + "==";
                case 3: return res + "=";
            }
        }

        public static string DecompressFromBase64(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            string clean = input.Replace("\r", "").Replace("\n", "").Replace(" ", "").Trim();
            var map = new Dictionary<char, int>();
            for (int i = 0; i < KeyStrBase64.Length; i++) map[KeyStrBase64[i]] = i;
            return Decompress(clean.Length, 32, idx => map.ContainsKey(clean[idx]) ? map[clean[idx]] : 0);
        }

        private static string Compress(string uncompressed, int bitsPerChar, Func<int, char> getCharFromInt)
        {
            var dict = new Dictionary<string, int>();
            var dictToCreate = new HashSet<string>();
            string c = "", wc = "", w = "";
            int enlargeIn = 2, dictSize = 3, numBits = 2;
            var data = new StringBuilder();
            int dataVal = 0, dataPos = 0;

            Action<int> writeBit = bit => {
                dataVal = (dataVal << 1) | bit;
                if (dataPos == bitsPerChar - 1) { dataPos = 0; data.Append(getCharFromInt(dataVal)); dataVal = 0; }
                else dataPos++;
            };

            Action<int, int> writeBits = (val, count) => {
                for (int i = 0; i < count; i++) { writeBit(val & 1); val >>= 1; }
            };

            for (int ii = 0; ii < uncompressed.Length; ii++)
            {
                c = uncompressed[ii].ToString();
                if (!dict.ContainsKey(c)) { dict[c] = dictSize++; dictToCreate.Add(c); }
                wc = w + c;
                if (dict.ContainsKey(wc))
                {
                    w = wc;
                }
                else
                {
                    if (dictToCreate.Contains(w))
                    {
                        if (w[0] < 256)
                        {
                            for (int i = 0; i < numBits; i++) writeBit(0);
                            writeBits(w[0], 8);
                        }
                        else
                        {
                            writeBit(1);
                            for (int i = 1; i < numBits; i++) writeBit(0);
                            writeBits(w[0], 16);
                        }
                        if (--enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
                        dictToCreate.Remove(w);
                    }
                    else
                    {
                        writeBits(dict[w], numBits);
                    }
                    if (--enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
                    dict[wc] = dictSize++;
                    w = c;
                }
            }

            if (w != "")
            {
                if (dictToCreate.Contains(w))
                {
                    if (w[0] < 256)
                    {
                        for (int i = 0; i < numBits; i++) writeBit(0);
                        writeBits(w[0], 8);
                    }
                    else
                    {
                        writeBit(1);
                        for (int i = 1; i < numBits; i++) writeBit(0);
                        writeBits(w[0], 16);
                    }
                    if (--enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
                    dictToCreate.Remove(w);
                }
                else
                {
                    writeBits(dict[w], numBits);
                }
                if (--enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
            }

            writeBits(2, numBits);
            while (true)
            {
                dataVal <<= 1;
                if (dataPos == bitsPerChar - 1) { data.Append(getCharFromInt(dataVal)); break; }
                dataPos++;
            }
            return data.ToString();
        }

        private static string Decompress(int length, int resetValue, Func<int, int> getNextValue)
        {
            if (length == 0) return "";
            var dict = new List<string> { "0", "1", "2" };
            int enlargeIn = 4, dictSize = 4, numBits = 3;
            string entry = "", c = "";
            var result = new StringBuilder();
            int dataVal = getNextValue(0), dataPos = resetValue, dataIndex = 1;

            Func<int, int> readBits = count => {
                int bits = 0, maxpower = 1 << count, power = 1;
                while (power != maxpower)
                {
                    int resb = dataVal & dataPos;
                    dataPos >>= 1;
                    if (dataPos == 0) { dataPos = resetValue; dataVal = dataIndex < length ? getNextValue(dataIndex++) : 0; }
                    bits |= (resb > 0 ? 1 : 0) * power;
                    power <<= 1;
                }
                return bits;
            };

            int next = readBits(2);
            if (next == 0) c = ((char)readBits(8)).ToString();
            else if (next == 1) c = ((char)readBits(16)).ToString();
            else if (next == 2) return "";

            dict.Add(c);
            string w = c;
            result.Append(c);

            while (true)
            {
                if (dataIndex > length) return "";
                int cc = readBits(numBits);
                if (cc == 0) { dict.Add(((char)readBits(8)).ToString()); cc = dictSize++; enlargeIn--; }
                else if (cc == 1) { dict.Add(((char)readBits(16)).ToString()); cc = dictSize++; enlargeIn--; }
                else if (cc == 2) return result.ToString();

                if (enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
                if (cc < dict.Count && dict[cc] != null) entry = dict[cc];
                else if (cc == dictSize) entry = w + w[0];
                else return "";

                result.Append(entry);
                dict.Add(w + entry[0]);
                dictSize++;
                enlargeIn--;
                w = entry;
                if (enlargeIn == 0) { enlargeIn = 1 << numBits; numBits++; }
            }
        }
    }

    public static class SaveCrypto
    {
        private static readonly byte[] UnityHeader = new byte[] {
            0x00,0x01,0x00,0x00,0x00,0xFF,0xFF,0xFF,0xFF,0x01,0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x06,0x01,0x00,0x00,0x00
        };

        public static byte[] XorBytes(byte[] data, string key)
        {
            byte[] k = Encoding.UTF8.GetBytes(string.IsNullOrEmpty(key) ? "key" : key);
            byte[] res = new byte[data.Length];
            for (int i = 0; i < data.Length; i++) res[i] = (byte)(data[i] ^ k[i % k.Length]);
            return res;
        }

        private static byte[] CopyWithLimit(Stream src, int maxBytes)
        {
            using (var outMs = new MemoryStream())
            {
                byte[] buf = new byte[81920];
                int total = 0;
                int read;
                while ((read = src.Read(buf, 0, buf.Length)) > 0)
                {
                    total += read;
                    if (total > maxBytes) throw new InvalidDataException("Decompressed stream exceeds 128 MB limit.");
                    outMs.Write(buf, 0, read);
                }
                return outMs.ToArray();
            }
        }

        public static byte[] DecompressGzip(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var gz = new GZipStream(ms, CompressionMode.Decompress))
            {
                return CopyWithLimit(gz, Lz4Block.MaxDecompressedBytes);
            }
        }

        public static byte[] CompressGzip(byte[] data)
        {
            using (var ms = new MemoryStream())
            {
                using (var gz = new GZipStream(ms, CompressionMode.Compress)) gz.Write(data, 0, data.Length);
                return ms.ToArray();
            }
        }

        public static byte[] DecompressDeflate(byte[] data)
        {
            using (var ms = new MemoryStream(data))
            using (var df = new DeflateStream(ms, CompressionMode.Decompress))
            {
                return CopyWithLimit(df, Lz4Block.MaxDecompressedBytes);
            }
        }

        public static byte[] CompressDeflate(byte[] data)
        {
            using (var ms = new MemoryStream())
            {
                using (var df = new DeflateStream(ms, CompressionMode.Compress)) df.Write(data, 0, data.Length);
                return ms.ToArray();
            }
        }

        private static uint Adler32(byte[] data)
        {
            uint a = 1, b = 0;
            for (int i = 0; i < data.Length; i++)
            {
                a = (a + data[i]) % 65521;
                b = (b + a) % 65521;
            }
            return (b << 16) | a;
        }

        public static byte[] DecompressZlib(byte[] data)
        {
            if (data.Length < 6) throw new InvalidDataException("Zlib stream too short.");
            int cmf = data[0];
            int flg = data[1];
            if ((cmf & 0x0F) != 8 || ((cmf * 256 + flg) % 31) != 0) throw new InvalidDataException("Invalid Zlib header.");
            int offset = ((flg & 0x20) != 0) ? 6 : 2;
            if (data.Length < offset + 4) throw new InvalidDataException("Zlib stream truncated.");
            byte[] raw;
            using (var ms = new MemoryStream(data, offset, data.Length - offset - 4))
            using (var df = new DeflateStream(ms, CompressionMode.Decompress))
            {
                raw = CopyWithLimit(df, Lz4Block.MaxDecompressedBytes);
            }
            int cPos = data.Length - 4;
            uint expected = ((uint)data[cPos] << 24) | ((uint)data[cPos + 1] << 16) | ((uint)data[cPos + 2] << 8) | data[cPos + 3];
            if (Adler32(raw) != expected) throw new InvalidDataException("Zlib Adler-32 checksum mismatch.");
            return raw;
        }

        public static byte[] CompressZlib(byte[] data)
        {
            byte[] def = CompressDeflate(data);
            uint adler = Adler32(data);
            using (var ms = new MemoryStream())
            {
                ms.WriteByte(0x78);
                ms.WriteByte(0x9C);
                ms.Write(def, 0, def.Length);
                ms.WriteByte((byte)((adler >> 24) & 0xFF));
                ms.WriteByte((byte)((adler >> 16) & 0xFF));
                ms.WriteByte((byte)((adler >> 8) & 0xFF));
                ms.WriteByte((byte)(adler & 0xFF));
                return ms.ToArray();
            }
        }

        public static string DecodeNmsHg(byte[] data)
        {
            if (data.Length < 16) throw new InvalidDataException("Invalid .hg file length.");
            using (var outMs = new MemoryStream())
            {
                int pos = 0;
                while (pos + 16 <= data.Length)
                {
                    uint magic = BitConverter.ToUInt32(data, pos);
                    if (magic != 0xFEEDA1E5u) throw new InvalidDataException("Invalid 0xFEEDA1E5 block magic.");
                    uint compSizeU = BitConverter.ToUInt32(data, pos + 4);
                    ulong decompSizeU = BitConverter.ToUInt64(data, pos + 8);
                    if (compSizeU > int.MaxValue || decompSizeU > (ulong)Lz4Block.MaxDecompressedBytes) throw new InvalidDataException("LZ4 block size overflow.");
                    int compSize = (int)compSizeU;
                    int decompSize = (int)decompSizeU;
                    pos += 16;
                    if (compSize > data.Length - pos) throw new InvalidDataException("Truncated LZ4 block.");
                    byte[] dec = Lz4Block.Decode(data, pos, compSize, decompSize);
                    if (outMs.Length + dec.Length > Lz4Block.MaxDecompressedBytes) throw new InvalidDataException("Total .hg output exceeds 128 MB limit.");
                    outMs.Write(dec, 0, dec.Length);
                    pos += compSize;
                }
                if (pos != data.Length) throw new InvalidDataException("Trailing bytes after .hg blocks.");
                byte[] all = outMs.ToArray();
                int end = all.Length;
                while (end > 0 && all[end - 1] == 0) end--;
                return Encoding.UTF8.GetString(all, 0, end);
            }
        }

        public static byte[] EncodeNmsHg(string json)
        {
            byte[] raw = Encoding.UTF8.GetBytes(json ?? "");
            const int chunkMax = 0x80000;
            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                int offset = 0;
                if (raw.Length == 0)
                {
                    bw.Write(0xFEEDA1E5u);
                    bw.Write((uint)0);
                    bw.Write((ulong)0);
                    return ms.ToArray();
                }
                while (offset < raw.Length)
                {
                    int len = Math.Min(chunkMax, raw.Length - offset);
                    byte[] comp = Lz4Block.Encode(raw, offset, len);
                    bw.Write(0xFEEDA1E5u);
                    bw.Write((uint)comp.Length);
                    bw.Write((ulong)len);
                    bw.Write(comp, 0, comp.Length);
                    offset += len;
                }
                return ms.ToArray();
            }
        }

        public static string DecodePalworldPlz(byte[] data)
        {
            if (data.Length < 12 || data[8] != 0x50 || data[9] != 0x6C || data[10] != 0x5A)
            {
                throw new InvalidDataException("Not a valid Palworld PlZ container.");
            }
            byte compType = data[11];
            byte[] payload = new byte[data.Length - 12];
            Buffer.BlockCopy(data, 12, payload, 0, payload.Length);
            byte[] gvas;
            if (compType == 0x31) gvas = DecompressZlib(payload);
            else if (compType == 0x32) gvas = DecompressZlib(DecompressZlib(payload));
            else if (compType == 0x30) gvas = payload;
            else throw new InvalidDataException("Unsupported PlZ compression type: 0x" + compType.ToString("X2"));

            if (gvas.Length < 4 || gvas[0] != 0x47 || gvas[1] != 0x56 || gvas[2] != 0x41 || gvas[3] != 0x53)
            {
                throw new InvalidDataException("Decompressed PlZ payload is not GVAS.");
            }

            var strings = new List<string>();
            var cur = new StringBuilder();
            for (int i = 0; i < gvas.Length && strings.Count < 30; i++)
            {
                byte b = gvas[i];
                if (b >= 32 && b <= 126) cur.Append((char)b);
                else
                {
                    if (cur.Length >= 5)
                    {
                        string s = cur.ToString().Replace("\\", "\\\\").Replace("\"", "\\\"");
                        if (!strings.Contains(s)) strings.Add(s);
                    }
                    cur.Clear();
                }
            }
            var sb = new StringBuilder();
            sb.Append("{\"format\":\"Palworld_PlZ_GVAS\",\"compressionType\":\"0x");
            sb.Append(compType.ToString("X2"));
            sb.Append("\",\"gvasBytes\":");
            sb.Append(gvas.Length);
            sb.Append(",\"previewStrings\":[");
            for (int i = 0; i < strings.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append("\"").Append(strings[i]).Append("\"");
            }
            sb.Append("],\"gvasBase64\":\"");
            sb.Append(Convert.ToBase64String(gvas));
            sb.Append("\"}");
            return sb.ToString();
        }

        private static string ExtractJsonStringField(string json, string field)
        {
            string key = "\"" + field + "\"";
            int idx = json.LastIndexOf(key, StringComparison.Ordinal);
            if (idx < 0) return null;
            int colon = json.IndexOf(':', idx + key.Length);
            if (colon < 0) return null;
            int q1 = json.IndexOf('"', colon + 1);
            if (q1 < 0) return null;
            int q2 = json.IndexOf('"', q1 + 1);
            if (q2 < 0) return null;
            return json.Substring(q1 + 1, q2 - q1 - 1);
        }

        public static byte[] EncodePalworldPlz(string json)
        {
            string b64Raw = ExtractJsonStringField(json ?? "", "gvasBase64");
            if (string.IsNullOrEmpty(b64Raw)) throw new InvalidDataException("Missing gvasBase64 field.");
            string b64 = b64Raw.Replace("\r", "").Replace("\n", "").Replace(" ", "").Trim();
            string typeStr = ExtractJsonStringField(json, "compressionType") ?? "0x31";
            byte compType = typeStr == "0x32" ? (byte)0x32 : (typeStr == "0x30" ? (byte)0x30 : (byte)0x31);
            byte[] gvas = Convert.FromBase64String(b64);

            byte[] outPayload;
            int recordedCompLen;
            if (compType == 0x32)
            {
                byte[] z1 = CompressZlib(gvas);
                recordedCompLen = z1.Length;
                outPayload = CompressZlib(z1);
            }
            else if (compType == 0x31)
            {
                outPayload = CompressZlib(gvas);
                recordedCompLen = outPayload.Length;
            }
            else
            {
                outPayload = gvas;
                recordedCompLen = gvas.Length;
            }

            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                bw.Write(gvas.Length);
                bw.Write(recordedCompLen);
                bw.Write((byte)0x50);
                bw.Write((byte)0x6C);
                bw.Write((byte)0x5A);
                bw.Write(compType);
                bw.Write(outPayload, 0, outPayload.Length);
                return ms.ToArray();
            }
        }

        public static string DecodeEs3(byte[] data, string password)
        {
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("ES3 key cannot be empty.");
            if (data.Length < 32) throw new InvalidDataException("ES3 file too short.");
            byte[] iv = new byte[16];
            Array.Copy(data, 0, iv, 0, 16);
            byte[] cipher = new byte[data.Length - 16];
            Array.Copy(data, 16, cipher, 0, cipher.Length);

            using (var kdf = new Rfc2898DeriveBytes(password, iv, 100))
            using (var aes = new AesManaged())
            {
                aes.KeySize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = kdf.GetBytes(16);
                aes.IV = iv;
                using (var dec = aes.CreateDecryptor())
                {
                    byte[] plain = dec.TransformFinalBlock(cipher, 0, cipher.Length);
                    if (plain.Length >= 2 && plain[0] == 0x1F && plain[1] == 0x8B) plain = DecompressGzip(plain);
                    return Encoding.UTF8.GetString(plain);
                }
            }
        }

        public static byte[] EncodeEs3(string text, string password, bool useGzip)
        {
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("ES3 key cannot be empty.");
            byte[] payload = Encoding.UTF8.GetBytes(text ?? "");
            if (useGzip) payload = CompressGzip(payload);

            byte[] iv = new byte[16];
            using (var rng = new RNGCryptoServiceProvider()) rng.GetBytes(iv);

            using (var kdf = new Rfc2898DeriveBytes(password, iv, 100))
            using (var aes = new AesManaged())
            {
                aes.KeySize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = kdf.GetBytes(16);
                aes.IV = iv;
                using (var enc = aes.CreateEncryptor())
                {
                    byte[] cipher = enc.TransformFinalBlock(payload, 0, payload.Length);
                    byte[] result = new byte[16 + cipher.Length];
                    Array.Copy(iv, 0, result, 0, 16);
                    Array.Copy(cipher, 0, result, 16, cipher.Length);
                    return result;
                }
            }
        }

        public static string DecodeHollow(byte[] data, string keyStr)
        {
            if (data.Length < UnityHeader.Length + 3) throw new InvalidDataException("Invalid Hollow Knight file.");
            for (int i = 0; i < UnityHeader.Length; i++)
            {
                if (data[i] != UnityHeader[i]) throw new InvalidDataException("Missing Unity BinaryFormatter header.");
            }
            byte[] keyBytes = Encoding.UTF8.GetBytes(keyStr ?? "");
            if (keyBytes.Length != 32) throw new ArgumentException("AES-256 key must be 32 bytes.");

            int pos = UnityHeader.Length;
            int len = 0, shift = 0;
            while (pos < data.Length && shift < 35)
            {
                byte b = data[pos++];
                len |= (b & 0x7F) << shift;
                if ((b & 0x80) == 0) break;
                shift += 7;
            }
            if (len <= 0 || pos + len > data.Length) throw new InvalidDataException("Invalid Hollow Knight payload length.");
            string b64 = Encoding.UTF8.GetString(data, pos, len);
            byte[] cipher = Convert.FromBase64String(b64);
            using (var aes = new AesManaged())
            {
                aes.KeySize = 256;
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = keyBytes;
                using (var dec = aes.CreateDecryptor())
                {
                    return Encoding.UTF8.GetString(dec.TransformFinalBlock(cipher, 0, cipher.Length));
                }
            }
        }

        public static byte[] EncodeHollow(string text, string keyStr)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(keyStr ?? "");
            if (keyBytes.Length != 32) throw new ArgumentException("AES-256 key must be 32 bytes.");
            byte[] cipher;
            using (var aes = new AesManaged())
            {
                aes.KeySize = 256;
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = keyBytes;
                using (var enc = aes.CreateEncryptor())
                {
                    byte[] plain = Encoding.UTF8.GetBytes(text ?? "");
                    cipher = enc.TransformFinalBlock(plain, 0, plain.Length);
                }
            }
            byte[] b64Bytes = Encoding.UTF8.GetBytes(Convert.ToBase64String(cipher));
            var lenBytes = new List<byte>();
            int v = b64Bytes.Length;
            while (v >= 0x80) { lenBytes.Add((byte)((v & 0x7F) | 0x80)); v >>= 7; }
            lenBytes.Add((byte)v);

            using (var ms = new MemoryStream())
            {
                ms.Write(UnityHeader, 0, UnityHeader.Length);
                ms.Write(lenBytes.ToArray(), 0, lenBytes.Count);
                ms.Write(b64Bytes, 0, b64Bytes.Length);
                ms.WriteByte(0x0B);
                return ms.ToArray();
            }
        }

        public static string PrettyPrintJson(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            var sb = new StringBuilder();
            int indent = 0;
            bool inStr = false;
            bool esc = false;
            for (int i = 0; i < raw.Length; i++)
            {
                char ch = raw[i];
                if (esc) { sb.Append(ch); esc = false; continue; }
                if (ch == '\\' && inStr) { sb.Append(ch); esc = true; continue; }
                if (ch == '"') { sb.Append(ch); inStr = !inStr; continue; }
                if (inStr) { sb.Append(ch); continue; }
                if (char.IsWhiteSpace(ch)) continue;
                if (ch == '{' || ch == '[')
                {
                    sb.Append(ch);
                    sb.AppendLine();
                    indent++;
                    sb.Append(new string(' ', indent * 2));
                }
                else if (ch == '}' || ch == ']')
                {
                    sb.AppendLine();
                    indent = Math.Max(0, indent - 1);
                    sb.Append(new string(' ', indent * 2));
                    sb.Append(ch);
                }
                else if (ch == ',')
                {
                    sb.Append(ch);
                    sb.AppendLine();
                    sb.Append(new string(' ', indent * 2));
                }
                else if (ch == ':')
                {
                    sb.Append(": ");
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        public static string MinifyJson(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            var sb = new StringBuilder();
            bool inStr = false;
            bool esc = false;
            for (int i = 0; i < raw.Length; i++)
            {
                char ch = raw[i];
                if (esc) { sb.Append(ch); esc = false; continue; }
                if (ch == '\\' && inStr) { sb.Append(ch); esc = true; continue; }
                if (ch == '"') { sb.Append(ch); inStr = !inStr; continue; }
                if (inStr) { sb.Append(ch); continue; }
                if (!char.IsWhiteSpace(ch)) sb.Append(ch);
            }
            return sb.ToString();
        }
    }

    public class RoundedButton : Button
    {
        public int Radius { get; set; }
        public Color BorderColor { get; set; }
        private bool hovered;

        public RoundedButton()
        {
            Radius = 7;
            BorderColor = Color.FromArgb(210, 203, 192);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            MouseEnter += (s, e) => { hovered = true; Invalidate(); };
            MouseLeave += (s, e) => { hovered = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : BackColor);

            Color fill = BackColor;
            if (hovered)
            {
                int dr = fill.R > 200 ? -12 : 14;
                int dg = fill.G > 200 ? -12 : 14;
                int db = fill.B > 200 ? -12 : 14;
                fill = Color.FromArgb(
                    Math.Max(0, Math.Min(255, fill.R + dr)),
                    Math.Max(0, Math.Min(255, fill.G + dg)),
                    Math.Max(0, Math.Min(255, fill.B + db)));
            }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = CreateRoundedPath(rect, Radius))
            using (var br = new SolidBrush(fill))
            using (var pen = new Pen(BorderColor, 1f))
            {
                g.FillPath(br, path);
                if (BackColor.R > 200) g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(g, Text, Font, rect, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        public static GraphicsPath CreateRoundedPath(Rectangle r, int rad)
        {
            int d = rad * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class RoundedPanel : Panel
    {
        public int Radius { get; set; }
        public Color BorderColor { get; set; }
        public Color CardColor { get; set; }

        public RoundedPanel()
        {
            Radius = 10;
            BorderColor = Color.FromArgb(223, 217, 206);
            CardColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.FromArgb(241, 238, 233));
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundedButton.CreateRoundedPath(rect, Radius))
            using (var br = new SolidBrush(CardColor))
            using (var pen = new Pen(BorderColor, 1f))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }
        }
    }

    public class MainForm : Form
    {
        private readonly List<GamePreset> presets;
        private readonly Dictionary<string, Image> gameLogos = new Dictionary<string, Image>();
        private readonly Font fontItemTitle = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        private readonly Font fontItemSub = new Font("Segoe UI", 8f);
        private string lang;

        private ComboBox langCombo;
        private Label lblBadge;
        private Label lblSub;
        private Label lblGame;
        private Label lblPath;
        private Label lblKey;
        private RoundedButton btnOpenDir;
        private CheckBox gzipCheck;
        private RoundedButton btnOpen;
        private RoundedButton btnSample;
        private RoundedButton btnFormat;
        private RoundedButton btnSave;
        private Label safetyLbl;
        private TabPage tabEditor;
        private TabPage tabCompat;
        private RoundedButton btnCopy;
        private RoundedButton btnMinify;

        private ListBox gameList;
        private PictureBox selectedLogoBox;
        private Label selectedTitleLabel;
        private Label algoLabel;
        private TextBox keyBox;
        private TextBox pathBox;
        private Label statusLabel;
        private Label bytesLabel;
        private TextBox editorBox;
        private ListView compatList;
        private TabControl tabs;

        public MainForm()
        {
            lang = I18n.DetectSystemLang();

            presets = new List<GamePreset>
            {
                new GamePreset {
                    Id = "phasmophobia", Name = "Phasmophobia", ShortTag = "ES3 · AES-128-CBC",
                    Algo = "Unity Easy Save 3 (AES-128-CBC + PBKDF2)",
                    WinPath = @"%USERPROFILE%\AppData\LocalLow\Kinetic Games\Phasmophobia\SaveFile.txt",
                    DefaultKey = Encoding.ASCII.GetString(new byte[] { 116,51,54,103,114,101,102,57,117,56,52,121,55,102,52,51,103 }),
                    OutName = "SaveFile.txt", HasKey = true,
                    SamplePlain = "{\"PlayersMoney\":{\"__type\":\"int\",\"value\":14500},\"NewLevel\":{\"__type\":\"int\",\"value\":38},\"Prestige\":{\"__type\":\"int\",\"value\":2}}",
                    CompatFile = "SaveFile.txt",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Dinero, nivel, prestigio, inventario"},
                        {"en", "Money, level, prestige, inventory"},
                        {"pt", "Dinheiro, nivel, prestigio, inventario"},
                        {"zh", "金钱、等级、声望、物品栏"},
                        {"fr", "Argent, niveau, prestige, inventaire"}
                    }
                },
                new GamePreset {
                    Id = "repo", Name = "R.E.P.O.", ShortTag = "ES3 · AES-128-CBC",
                    Algo = "Unity Easy Save 3 (AES-128-CBC + PBKDF2)",
                    WinPath = @"%USERPROFILE%\AppData\LocalLow\semiwork\Repo\saves\",
                    DefaultKey = Encoding.ASCII.GetString(new byte[] { 87,104,121,32,119,111,117,108,100,32,121,111,117,32,119,97,110,116,32,116,111,32,99,104,101,97,116,63,46,46,46,32,58,111,32,73,116,39,115,32,110,111,32,102,117,110,46,32,58,39,41,32,58,68 }),
                    OutName = "REPO_SAVE_0.es3", HasKey = true,
                    SamplePlain = "{\"dictionaryOfDictionaries\":{\"value\":{\"runStats\":{\"currency\":4800,\"level\":6,\"lives\":3}}}}",
                    CompatFile = "REPO_SAVE_*.es3",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Dinero, nivel, mejoras de equipo"},
                        {"en", "Currency, level, team upgrades"},
                        {"pt", "Dinheiro, nivel, melhorias da equipe"},
                        {"zh", "货币、关卡、团队升级"},
                        {"fr", "Monnaie, niveau, ameliorations"}
                    }
                },
                new GamePreset {
                    Id = "lethal", Name = "Lethal Company", ShortTag = "ES3 · AES-128-CBC",
                    Algo = "Unity Easy Save 3 (AES-128-CBC + PBKDF2)",
                    WinPath = @"%USERPROFILE%\AppData\LocalLow\ZeekerssRBLX\Lethal Company\LCSaveFile1",
                    DefaultKey = Encoding.ASCII.GetString(new byte[] { 108,99,115,108,105,109,101,49,52,97,53 }),
                    OutName = "LCSaveFile1", HasKey = true,
                    SamplePlain = "{\"GroupCredits\":{\"__type\":\"int\",\"value\":1200},\"ProfitQuota\":{\"__type\":\"int\",\"value\":520},\"CurrentPlanetID\":{\"__type\":\"int\",\"value\":3}}",
                    CompatFile = "LCSaveFile1..3",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Creditos, cuota, planeta, mejoras de nave"},
                        {"en", "Group credits, quota, moon, ship upgrades"},
                        {"pt", "Creditos, cota, lua, melhorias da nave"},
                        {"zh", "团队信用点、配额、星球、飞船升级"},
                        {"fr", "Credits, quota, lune, ameliorations"}
                    }
                },
                new GamePreset {
                    Id = "nms", Name = "No Man's Sky", ShortTag = "0xFEEDA1E5 · LZ4 Blocks",
                    Algo = "LZ4 Block Stream (0xFEEDA1E5 -> JSON)",
                    WinPath = @"%APPDATA%\HelloGames\NMS\",
                    DefaultKey = "", OutName = "save.hg", HasKey = false,
                    SamplePlain = "{\"Version\":4706,\"PlayerStateData\":{\"Units\":850000,\"Nanites\":14200,\"Health\":9}}",
                    CompatFile = "save*.hg / accountdata.hg",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Unidades, nanites, naves, inventario JSON"},
                        {"en", "Units, nanites, ships, JSON inventory"},
                        {"pt", "Unidades, nanites, naves, inventario JSON"},
                        {"zh", "星币、纳米星团、飞船与 JSON 背包"},
                        {"fr", "Unites, nanites, vaisseaux, inventaire JSON"}
                    }
                },
                new GamePreset {
                    Id = "palworld", Name = "Palworld", ShortTag = "PlZ Zlib x1/x2 · GVAS",
                    Algo = "PlZ Container (Zlib 0x31/0x32 -> GVAS)",
                    WinPath = @"%LOCALAPPDATA%\Pal\Saved\SaveGames\",
                    DefaultKey = "", OutName = "Level.sav", HasKey = false,
                    SamplePlain = "{\"format\":\"Palworld_PlZ_GVAS\",\"compressionType\":\"0x32\",\"gvasBase64\":\"R1ZBUwAAAA==\"}",
                    CompatFile = "Level.sav / Players/*.sav",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Desempaquetado/reempaquetado GVAS lossless"},
                        {"en", "Lossless GVAS PlZ unpack & repack"},
                        {"pt", "Descompactacao/recompactacao GVAS lossless"},
                        {"zh", "无损解包与重新打包 GVAS (PlZ)"},
                        {"fr", "Deballage et remballage GVAS sans perte"}
                    }
                },
                new GamePreset {
                    Id = "hollow", Name = "Hollow Knight", ShortTag = "AES-256-ECB · Unity",
                    Algo = "Unity BinaryFormatter + Base64 + AES-256-ECB",
                    WinPath = @"%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\user1.dat",
                    DefaultKey = Encoding.ASCII.GetString(new byte[] { 85,75,117,53,50,101,80,85,66,119,101,116,90,57,119,78,88,56,56,111,53,52,100,110,102,75,82,117,48,84,49,108 }),
                    OutName = "user1.dat", HasKey = true,
                    SamplePlain = "{\"playerData\":{\"geo\":4250,\"health\":7,\"maxHealth\":7,\"hasDash\":true}}",
                    CompatFile = "user1.dat..user4.dat",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Geo, vida, alma, habilidades y amuletos"},
                        {"en", "Geo, health masks, soul, abilities, charms"},
                        {"pt", "Geo, mascaras de vida, alma, amuletos"},
                        {"zh", "吉欧、生命面具、灵魂、能力与护符"},
                        {"fr", "Geo, masques de vie, ame, charmes"}
                    }
                },
                new GamePreset {
                    Id = "sts", Name = "Slay the Spire", ShortTag = "Base64 + XOR",
                    Algo = "Base64 + Repeating XOR -> JSON",
                    WinPath = @"C:\Program Files (x86)\Steam\steamapps\common\SlayTheSpire\saves\",
                    DefaultKey = "key", OutName = "IRONCLAD.autosave", HasKey = true,
                    SamplePlain = "{\"name\":\"Ironclad\",\"gold\":312,\"current_health\":68,\"max_health\":80,\"floor_num\":24}",
                    CompatFile = "*.autosave / *.save",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Oro, vida, piso, mazo, reliquias"},
                        {"en", "Gold, HP, floor, deck, relics"},
                        {"pt", "Ouro, vida, andar, baralho, reliquias"},
                        {"zh", "金币、生命值、楼层、卡组、遗物"},
                        {"fr", "Or, PV, etage, deck, reliques"}
                    }
                },
                new GamePreset {
                    Id = "balatro", Name = "Balatro", ShortTag = "Raw Deflate -> Lua",
                    Algo = "Raw Deflate (RFC 1951) -> Lua table",
                    WinPath = @"%APPDATA%\Balatro\1\save.jkr",
                    DefaultKey = "", OutName = "save.jkr", HasKey = false,
                    SamplePlain = "return {[\"GAME\"]={[\"dollars\"]=140,[\"round\"]=8,[\"ante\"]=3}}",
                    CompatFile = "save.jkr / profile.jkr",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Dinero, ronda, ante, comodines, mazos"},
                        {"en", "Dollars, round, ante, jokers, decks"},
                        {"pt", "Dinheiro, rodada, ante, coringas, baralhos"},
                        {"zh", "资金、回合、底注、小丑牌、牌组"},
                        {"fr", "Dollars, manche, mise, jokers, jeux"}
                    }
                },
                new GamePreset {
                    Id = "rpgmaker", Name = "RPG Maker MV / MZ", ShortTag = "LZ-String Base64",
                    Algo = "LZ-String Base64 -> JSON",
                    WinPath = @"<GameFolder>\www\save\file1.rpgsave",
                    DefaultKey = "", OutName = "file1.rpgsave", HasKey = false,
                    SamplePlain = "{\"system\":{\"versionId\":120},\"party\":{\"_gold\":9850,\"_items\":{\"1\":5}}}",
                    CompatFile = "*.rpgsave / *.rmmzsave",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Oro, nivel, objetos (OMORI, Fear & Hunger, LISA)"},
                        {"en", "Gold, level, items (OMORI, Fear & Hunger, LISA)"},
                        {"pt", "Ouro, nivel, itens (OMORI, Fear & Hunger, LISA)"},
                        {"zh", "金币、等级、道具 (OMORI 等 RPG Maker 游戏)"},
                        {"fr", "Or, niveau, objets (OMORI, Fear & Hunger)"}
                    }
                },
                new GamePreset {
                    Id = "base64", Name = "Generic Base64", ShortTag = "Base64 UTF-8",
                    Algo = "Base64 UTF-8",
                    WinPath = "*.txt / *.sav", DefaultKey = "", OutName = "decoded.txt", HasKey = false,
                    SamplePlain = "{\"slot\":1,\"coins\":500}",
                    CompatFile = "*.txt / *.sav",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Saves indie en texto Base64"},
                        {"en", "Indie Base64 text saves"},
                        {"pt", "Saves indie em texto Base64"},
                        {"zh", "独立游戏 Base64 文本存档"},
                        {"fr", "Sauvegardes indie en Base64"}
                    }
                },
                new GamePreset {
                    Id = "gzip", Name = "Generic GZip", ShortTag = "GZip Stream",
                    Algo = "GZip Stream",
                    WinPath = "*.gz / *.sav", DefaultKey = "", OutName = "decoded.gz", HasKey = false,
                    SamplePlain = "{\"backup\":\"gzip\",\"level\":10}",
                    CompatFile = "*.gz / *.sav",
                    CompatEdit = new Dictionary<string, string> {
                        {"es", "Cualquier save comprimido con GZip"},
                        {"en", "Any GZip-compressed save"},
                        {"pt", "Qualquer save comprimido com GZip"},
                        {"zh", "任何 GZip 压缩的游戏存档"},
                        {"fr", "Toute sauvegarde compressee GZip"}
                    }
                }
            };

            LoadEmbeddedLogos();

            Text = "Save Decoder Studio — Portable Edition";
            Size = new Size(1180, 780);
            MinimumSize = new Size(980, 700);
            BackColor = Color.FromArgb(241, 238, 233);
            ForeColor = Color.FromArgb(27, 26, 23);
            Font = new Font("Segoe UI", 9.5f);
            AllowDrop = true;
            try
            {
                using (var icoStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico"))
                {
                    if (icoStream != null) Icon = new Icon(icoStream);
                    else Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
            }
            catch { }

            BuildUi();
            ApplyLanguage();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                fontItemTitle.Dispose();
                fontItemSub.Dispose();
                foreach (var img in gameLogos.Values) img.Dispose();
            }
            base.Dispose(disposing);
        }

        private void LoadEmbeddedLogos()
        {
            var asm = Assembly.GetExecutingAssembly();
            foreach (var p in presets)
            {
                try
                {
                    using (var s = asm.GetManifestResourceStream("icon_" + p.Id + ".png"))
                    {
                        if (s != null) gameLogos[p.Id] = Image.FromStream(s);
                    }
                }
                catch { }
            }
        }

        private void BuildUi()
        {
            Color paper = Color.FromArgb(241, 238, 233);
            Color ink = Color.FromArgb(27, 26, 23);
            Color soft = Color.FromArgb(92, 87, 80);
            Color accent = Color.FromArgb(14, 90, 107);
            Color borderCol = Color.FromArgb(215, 209, 199);

            var header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.White };
            header.Paint += (s, e) => {
                using (var pen = new Pen(borderCol, 1)) e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };
            PictureBox logoBox = null;
            try
            {
                using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("logo-header.png"))
                {
                    if (s != null) logoBox = new PictureBox { Image = Image.FromStream(s), SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(20, 14), Size = new Size(44, 44) };
                }
            }
            catch { }
            int titleX = logoBox != null ? 76 : 20;
            var lblTitle = new Label { Text = "Save Decoder Studio", Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), Location = new Point(titleX, 12), AutoSize = true, ForeColor = ink };
            lblBadge = new Label {
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                Location = new Point(titleX + 216, 17),
                AutoSize = true,
                BackColor = Color.FromArgb(230, 241, 243),
                ForeColor = accent,
                Padding = new Padding(6, 2, 6, 2)
            };
            lblSub = new Label { Font = new Font("Segoe UI", 9f), Location = new Point(titleX + 2, 41), AutoSize = true, ForeColor = soft };

            langCombo = new ComboBox {
                Width = 156,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(header.Width - 178, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            for (int i = 0; i < I18n.LangNames.Length; i++) langCombo.Items.Add(I18n.LangNames[i]);
            int initIdx = Array.IndexOf(I18n.LangCodes, lang);
            langCombo.SelectedIndex = initIdx >= 0 ? initIdx : 1;
            langCombo.SelectedIndexChanged += (s, e) => {
                if (langCombo.SelectedIndex >= 0 && langCombo.SelectedIndex < I18n.LangCodes.Length)
                {
                    lang = I18n.LangCodes[langCombo.SelectedIndex];
                    ApplyLanguage();
                }
            };

            if (logoBox != null) header.Controls.Add(logoBox);
            header.Controls.AddRange(new Control[] { lblTitle, lblBadge, lblSub, langCombo });

            var leftWrap = new Panel { Dock = DockStyle.Left, Width = 396, BackColor = paper, Padding = new Padding(14, 14, 8, 14) };
            var leftCard = new RoundedPanel { Dock = DockStyle.Fill, CardColor = Color.White, BorderColor = borderCol, Radius = 10 };
            leftWrap.Controls.Add(leftCard);

            int y = 14;
            lblGame = new Label { Location = new Point(16, y), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = ink };
            y += 24;

            gameList = new ListBox
            {
                Location = new Point(16, y),
                Width = 342,
                Height = 196,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 46,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                IntegralHeight = false
            };
            foreach (var p in presets) gameList.Items.Add(p);
            gameList.SelectedIndex = 0;
            gameList.DrawItem += DrawGameListItem;
            gameList.SelectedIndexChanged += (s, e) => SyncPreset();
            y += 204;

            var selBanner = new RoundedPanel { Location = new Point(16, y), Width = 342, Height = 48, CardColor = Color.FromArgb(247, 245, 241), BorderColor = borderCol, Radius = 8 };
            selectedLogoBox = new PictureBox { Location = new Point(10, 9), Size = new Size(76, 30), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
            selectedTitleLabel = new Label { Location = new Point(96, 6), Width = 236, Height = 18, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = ink, BackColor = Color.Transparent };
            algoLabel = new Label { Location = new Point(96, 25), Width = 236, Height = 18, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = accent, BackColor = Color.Transparent };
            selBanner.Controls.AddRange(new Control[] { selectedLogoBox, selectedTitleLabel, algoLabel });
            y += 56;

            lblPath = new Label { Location = new Point(16, y), AutoSize = true, ForeColor = soft, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            y += 18;
            pathBox = new TextBox { Location = new Point(16, y), Width = 264, ReadOnly = true, BackColor = paper, BorderStyle = BorderStyle.FixedSingle };
            btnOpenDir = new RoundedButton { Location = new Point(286, y - 2), Width = 72, Height = 26, BackColor = paper, ForeColor = ink, BorderColor = borderCol, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnOpenDir.Click += (s, e) => OpenGameFolder();
            y += 30;

            lblKey = new Label { Location = new Point(16, y), AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = soft };
            y += 18;
            keyBox = new TextBox { Location = new Point(16, y), Width = 342, BorderStyle = BorderStyle.FixedSingle };
            y += 28;
            gzipCheck = new CheckBox { Location = new Point(16, y), AutoSize = true };
            y += 30;

            btnOpen = new RoundedButton { Location = new Point(16, y), Width = 342, Height = 36, BackColor = accent, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnOpen.Click += (s, e) => OpenSaveFile();
            y += 42;

            btnSample = new RoundedButton { Location = new Point(16, y), Width = 166, Height = 32, BackColor = paper, ForeColor = ink, BorderColor = borderCol, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnSample.Click += (s, e) => RunSample();

            btnFormat = new RoundedButton { Location = new Point(192, y), Width = 166, Height = 32, BackColor = paper, ForeColor = ink, BorderColor = borderCol, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnFormat.Click += (s, e) => {
                string t = editorBox.Text.TrimStart();
                if (!string.IsNullOrEmpty(t) && (t[0] == '{' || t[0] == '[')) editorBox.Text = SaveCrypto.PrettyPrintJson(editorBox.Text);
            };
            y += 40;

            btnSave = new RoundedButton { Location = new Point(16, y), Width = 342, Height = 36, BackColor = Color.FromArgb(30, 107, 60), ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnSave.Click += (s, e) => SaveEncodedFile();
            y += 44;

            safetyLbl = new Label {
                Location = new Point(16, y), Width = 342, Height = 64, Font = new Font("Segoe UI", 8.5f), BackColor = Color.FromArgb(253, 243, 223), ForeColor = Color.FromArgb(140, 90, 0), Padding = new Padding(10, 8, 10, 8)
            };

            leftCard.Controls.AddRange(new Control[] {
                lblGame, gameList, selBanner, lblPath, pathBox, btnOpenDir, lblKey, keyBox, gzipCheck,
                btnOpen, btnSample, btnFormat, btnSave, safetyLbl
            });

            var rightWrap = new Panel { Dock = DockStyle.Fill, BackColor = paper, Padding = new Padding(6, 14, 14, 14) };
            tabs = new TabControl { Dock = DockStyle.Fill };
            tabEditor = new TabPage { BackColor = paper, Padding = new Padding(6) };
            tabCompat = new TabPage { BackColor = paper, Padding = new Padding(6) };

            var statusBar = new RoundedPanel { Dock = DockStyle.Top, Height = 40, CardColor = Color.White, BorderColor = borderCol, Radius = 8 };
            statusLabel = new Label { Location = new Point(12, 11), AutoSize = true, ForeColor = soft, Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.Transparent };
            bytesLabel = new Label { Text = "0 B", Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(statusBar.Width - 235, 11), AutoSize = true, ForeColor = soft, Font = new Font("Segoe UI", 9f, FontStyle.Bold), BackColor = Color.Transparent };
            btnCopy = new RoundedButton { Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(statusBar.Width - 166, 6), Width = 74, Height = 27, BackColor = paper, ForeColor = ink, BorderColor = borderCol, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnCopy.Click += (s, e) => {
                if (!string.IsNullOrEmpty(editorBox.Text))
                {
                    Clipboard.SetText(editorBox.Text);
                    statusLabel.Text = I18n.T(lang, "copiedOk");
                    statusLabel.ForeColor = Color.FromArgb(30, 107, 60);
                }
            };
            btnMinify = new RoundedButton { Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(statusBar.Width - 84, 6), Width = 74, Height = 27, BackColor = paper, ForeColor = ink, BorderColor = borderCol, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };
            btnMinify.Click += (s, e) => {
                string t = editorBox.Text.TrimStart();
                if (!string.IsNullOrEmpty(t) && (t[0] == '{' || t[0] == '[')) editorBox.Text = SaveCrypto.MinifyJson(editorBox.Text);
            };
            statusBar.Controls.AddRange(new Control[] { statusLabel, bytesLabel, btnCopy, btnMinify });

            var editorSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = paper };

            var editorCard = new RoundedPanel { Dock = DockStyle.Fill, CardColor = ink, BorderColor = borderCol, Radius = 8, Padding = new Padding(6) };
            editorBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                MaxLength = 0,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                BackColor = ink,
                ForeColor = paper,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 10.5f)
            };
            editorBox.TextChanged += (s, e) => { bytesLabel.Text = Encoding.UTF8.GetByteCount(editorBox.Text) + " B"; };
            editorCard.Controls.Add(editorBox);

            tabEditor.Controls.Add(editorCard);
            tabEditor.Controls.Add(editorSpacer);
            tabEditor.Controls.Add(statusBar);

            compatList = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, BackColor = Color.White };
            compatList.Columns.Add("", 180);
            compatList.Columns.Add("", 155);
            compatList.Columns.Add("", 230);
            compatList.Columns.Add("", 290);
            tabCompat.Controls.Add(compatList);

            tabs.TabPages.Add(tabEditor);
            tabs.TabPages.Add(tabCompat);
            rightWrap.Controls.Add(tabs);

            Controls.Add(rightWrap);
            Controls.Add(leftWrap);
            Controls.Add(header);

            DragEnter += (s, e) => { if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy; };
            DragDrop += (s, e) => {
                var files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0) LoadSavePath(files[0]);
            };

            SyncPreset();
        }

        private void ApplyLanguage()
        {
            lblBadge.Text = I18n.T(lang, "badge");
            lblSub.Text = I18n.T(lang, "subtitle");
            lblGame.Text = I18n.T(lang, "selectGame");
            lblPath.Text = I18n.T(lang, "winPath");
            btnOpenDir.Text = I18n.T(lang, "openDir");
            lblKey.Text = I18n.T(lang, "formatKey");
            gzipCheck.Text = I18n.T(lang, "gzipEs3");
            btnOpen.Text = I18n.T(lang, "btnOpen");
            btnSample.Text = I18n.T(lang, "btnSample");
            btnFormat.Text = I18n.T(lang, "btnFormat");
            btnSave.Text = I18n.T(lang, "btnSave");
            safetyLbl.Text = I18n.T(lang, "safety");
            tabEditor.Text = I18n.T(lang, "tabEditor");
            tabCompat.Text = I18n.T(lang, "tabCompat");
            btnCopy.Text = I18n.T(lang, "btnCopy");
            btnMinify.Text = I18n.T(lang, "btnMinify");
            if (string.IsNullOrEmpty(editorBox.Text))
            {
                statusLabel.Text = I18n.T(lang, "ready");
                statusLabel.ForeColor = Color.FromArgb(92, 87, 80);
            }
            compatList.Columns[0].Text = I18n.T(lang, "colGame");
            compatList.Columns[1].Text = I18n.T(lang, "colFile");
            compatList.Columns[2].Text = I18n.T(lang, "colAlgo");
            compatList.Columns[3].Text = I18n.T(lang, "colEdit");
            PopulateCompat();
        }

        private void DrawGameListItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= presets.Count) return;
            var p = presets[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg = selected ? Color.FromArgb(230, 241, 243) : Color.White;
            using (var br = new SolidBrush(bg)) g.FillRectangle(br, e.Bounds);

            if (selected)
            {
                using (var bar = new SolidBrush(Color.FromArgb(14, 90, 107)))
                    g.FillRectangle(bar, e.Bounds.Left, e.Bounds.Top + 4, 4, e.Bounds.Height - 8);
            }

            var logoRect = new Rectangle(e.Bounds.Left + 10, e.Bounds.Top + 8, 76, 30);
            Image img;
            if (gameLogos.TryGetValue(p.Id, out img)) g.DrawImage(img, logoRect);

            var nameRect = new Rectangle(e.Bounds.Left + 96, e.Bounds.Top + 6, e.Bounds.Width - 104, 18);
            var tagRect = new Rectangle(e.Bounds.Left + 96, e.Bounds.Top + 24, e.Bounds.Width - 104, 16);
            TextRenderer.DrawText(g, p.Name, fontItemTitle, nameRect, Color.FromArgb(27, 26, 23), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, p.ShortTag, fontItemSub, tagRect, selected ? Color.FromArgb(14, 90, 107) : Color.FromArgb(92, 87, 80), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            using (var sep = new Pen(Color.FromArgb(238, 234, 226), 1))
                g.DrawLine(sep, e.Bounds.Left + 10, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
        }

        private void PopulateCompat()
        {
            compatList.Items.Clear();
            foreach (var p in presets)
            {
                var item = new ListViewItem(p.Name);
                item.SubItems.Add(p.CompatFile);
                item.SubItems.Add(p.Algo);
                string desc;
                if (!p.CompatEdit.TryGetValue(lang, out desc)) desc = p.CompatEdit["en"];
                item.SubItems.Add(desc);
                compatList.Items.Add(item);
            }
        }

        private GamePreset CurrentPreset()
        {
            int idx = gameList.SelectedIndex;
            return idx >= 0 && idx < presets.Count ? presets[idx] : presets[0];
        }

        private void SyncPreset()
        {
            var p = CurrentPreset();
            selectedTitleLabel.Text = p.Name;
            algoLabel.Text = p.ShortTag;
            Image img;
            selectedLogoBox.Image = gameLogos.TryGetValue(p.Id, out img) ? img : null;
            pathBox.Text = p.WinPath;
            keyBox.Text = p.DefaultKey;
            keyBox.Enabled = p.HasKey;
            gzipCheck.Visible = (p.Id == "phasmophobia" || p.Id == "lethal" || p.Id == "repo");
        }

        private void OpenGameFolder()
        {
            string raw = Environment.ExpandEnvironmentVariables(CurrentPreset().WinPath);
            string dir = Directory.Exists(raw) ? raw : Path.GetDirectoryName(raw);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                var psi = new System.Diagnostics.ProcessStartInfo("explorer.exe", "\"" + dir + "\"") { UseShellExecute = true };
                System.Diagnostics.Process.Start(psi);
            }
            else
            {
                statusLabel.Text = I18n.T(lang, "dirMissing");
                statusLabel.ForeColor = Color.FromArgb(140, 90, 0);
            }
        }

        private byte[] EncodeByPreset(GamePreset p, string txt)
        {
            if (p.Id == "phasmophobia" || p.Id == "lethal" || p.Id == "repo") return SaveCrypto.EncodeEs3(txt, keyBox.Text, gzipCheck.Checked);
            if (p.Id == "nms") return SaveCrypto.EncodeNmsHg(txt);
            if (p.Id == "palworld") return SaveCrypto.EncodePalworldPlz(txt);
            if (p.Id == "rpgmaker") return Encoding.UTF8.GetBytes(LzStringCodec.CompressToBase64(txt));
            if (p.Id == "hollow") return SaveCrypto.EncodeHollow(txt, keyBox.Text);
            if (p.Id == "sts") return Encoding.UTF8.GetBytes(Convert.ToBase64String(SaveCrypto.XorBytes(Encoding.UTF8.GetBytes(txt), keyBox.Text)));
            if (p.Id == "balatro") return SaveCrypto.CompressDeflate(Encoding.UTF8.GetBytes(txt));
            if (p.Id == "base64") return Encoding.UTF8.GetBytes(Convert.ToBase64String(Encoding.UTF8.GetBytes(txt)));
            return SaveCrypto.CompressGzip(Encoding.UTF8.GetBytes(txt));
        }

        private string DecodeByPreset(GamePreset p, byte[] raw)
        {
            if (p.Id == "phasmophobia" || p.Id == "lethal" || p.Id == "repo") return SaveCrypto.DecodeEs3(raw, keyBox.Text);
            if (p.Id == "nms") return SaveCrypto.DecodeNmsHg(raw);
            if (p.Id == "palworld") return SaveCrypto.DecodePalworldPlz(raw);
            if (p.Id == "rpgmaker") return LzStringCodec.DecompressFromBase64(Encoding.UTF8.GetString(raw));
            if (p.Id == "hollow") return SaveCrypto.DecodeHollow(raw, keyBox.Text);
            if (p.Id == "sts") return Encoding.UTF8.GetString(SaveCrypto.XorBytes(Convert.FromBase64String(Encoding.UTF8.GetString(raw).Trim()), keyBox.Text));
            if (p.Id == "balatro") return Encoding.UTF8.GetString(SaveCrypto.DecompressDeflate(raw));
            if (p.Id == "base64") return Encoding.UTF8.GetString(Convert.FromBase64String(Encoding.UTF8.GetString(raw).Trim()));
            return Encoding.UTF8.GetString(SaveCrypto.DecompressGzip(raw));
        }

        private void RunSample()
        {
            try
            {
                var p = CurrentPreset();
                byte[] encrypted = EncodeByPreset(p, p.SamplePlain);
                string decoded = DecodeByPreset(p, encrypted);
                editorBox.Text = p.Id == "balatro" ? decoded : SaveCrypto.PrettyPrintJson(decoded);
                statusLabel.Text = I18n.T(lang, "sampleOk") + " (" + encrypted.Length + " B)";
                statusLabel.ForeColor = Color.FromArgb(30, 107, 60);
                tabs.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                statusLabel.Text = I18n.T(lang, "errPrefix") + ex.Message;
                statusLabel.ForeColor = Color.FromArgb(179, 38, 30);
            }
        }

        private void OpenSaveFile()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = I18n.T(lang, "dlgOpen");
                string dir = Path.GetDirectoryName(Environment.ExpandEnvironmentVariables(CurrentPreset().WinPath));
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) dlg.InitialDirectory = dir;
                if (dlg.ShowDialog() == DialogResult.OK) LoadSavePath(dlg.FileName);
            }
        }

        private void LoadSavePath(string path)
        {
            try
            {
                var fi = new FileInfo(path);
                if (fi.Length > Lz4Block.MaxDecompressedBytes) throw new InvalidDataException("File exceeds 128 MB limit.");
                byte[] raw = File.ReadAllBytes(path);
                var p = CurrentPreset();
                string decoded = DecodeByPreset(p, raw);
                string trimmed = decoded.TrimStart();
                editorBox.Text = (p.Id != "balatro" && trimmed.Length > 0 && (trimmed[0] == '{' || trimmed[0] == '['))
                    ? SaveCrypto.PrettyPrintJson(decoded)
                    : decoded;
                statusLabel.Text = I18n.T(lang, "decodedOk") + ": " + Path.GetFileName(path) + " (" + raw.Length + " B)";
                statusLabel.ForeColor = Color.FromArgb(30, 107, 60);
                tabs.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                statusLabel.Text = I18n.T(lang, "errPrefix") + ex.Message;
                statusLabel.ForeColor = Color.FromArgb(179, 38, 30);
            }
        }

        private void SaveEncodedFile()
        {
            if (string.IsNullOrEmpty(editorBox.Text)) return;
            var p = CurrentPreset();
            using (var dlg = new SaveFileDialog())
            {
                dlg.FileName = p.OutName;
                if (dlg.ShowDialog() != DialogResult.OK) return;
                string tmpPath = dlg.FileName + ".tmp";
                try
                {
                    byte[] outBytes = EncodeByPreset(p, editorBox.Text);
                    File.WriteAllBytes(tmpPath, outBytes);
                    if (File.Exists(dlg.FileName))
                    {
                        string bakPath = dlg.FileName + ".bak";
                        if (!File.Exists(bakPath)) File.Copy(dlg.FileName, bakPath);
                        File.Delete(dlg.FileName);
                    }
                    File.Move(tmpPath, dlg.FileName);
                    statusLabel.Text = I18n.T(lang, "savedOk") + ": " + Path.GetFileName(dlg.FileName);
                    statusLabel.ForeColor = Color.FromArgb(30, 107, 60);
                }
                catch (Exception ex)
                {
                    if (File.Exists(tmpPath)) { try { File.Delete(tmpPath); } catch { } }
                    statusLabel.Text = I18n.T(lang, "errPrefix") + ex.Message;
                    statusLabel.ForeColor = Color.FromArgb(179, 38, 30);
                }
            }
        }
    }

    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--self-test")
            {
                string sample = "{\"money\":999,\"level\":10,\"repeat\":\"aaaaaaaaaaaaaaaaaaaa\"}";
                string es3Key = Encoding.ASCII.GetString(new byte[] { 116,51,54,103,114,101,102,57,117,56,52,121,55,102,52,51,103 });
                byte[] es3 = SaveCrypto.EncodeEs3(sample, es3Key, true);
                if (SaveCrypto.DecodeEs3(es3, es3Key) != sample) return 1;

                string repoKey = Encoding.ASCII.GetString(new byte[] { 87,104,121,32,119,111,117,108,100,32,121,111,117,32,119,97,110,116,32,116,111,32,99,104,101,97,116,63,46,46,46,32,58,111,32,73,116,39,115,32,110,111,32,102,117,110,46,32,58,39,41,32,58,68 });
                byte[] repoEs3 = SaveCrypto.EncodeEs3(sample, repoKey, false);
                if (SaveCrypto.DecodeEs3(repoEs3, repoKey) != sample) return 2;

                string hkKey = Encoding.ASCII.GetString(new byte[] { 85,75,117,53,50,101,80,85,66,119,101,116,90,57,119,78,88,56,56,111,53,52,100,110,102,75,82,117,48,84,49,108 });
                byte[] hk = SaveCrypto.EncodeHollow(sample, hkKey);
                if (SaveCrypto.DecodeHollow(hk, hkKey) != sample) return 3;

                byte[] def = SaveCrypto.CompressDeflate(Encoding.UTF8.GetBytes(sample));
                if (Encoding.UTF8.GetString(SaveCrypto.DecompressDeflate(def)) != sample) return 4;

                string lz = LzStringCodec.CompressToBase64(sample);
                if (LzStringCodec.DecompressFromBase64(lz) != sample) return 5;

                byte[] xorEnc = SaveCrypto.XorBytes(Encoding.UTF8.GetBytes(sample), "key");
                if (Encoding.UTF8.GetString(SaveCrypto.XorBytes(xorEnc, "key")) != sample) return 6;

                var bigSb = new StringBuilder();
                for (int i = 0; i < 4000; i++) bigSb.Append("{\"item\":123,\"name\":\"NMS_TEST_" + (i % 17) + "\"},");
                string bigJson = "[" + bigSb.ToString().TrimEnd(',') + "]";
                byte[] nmsHg = SaveCrypto.EncodeNmsHg(bigJson);
                if (SaveCrypto.DecodeNmsHg(nmsHg) != bigJson) return 7;

                string palJson = SaveCrypto.PrettyPrintJson("{\"format\":\"Palworld_PlZ_GVAS\",\"compressionType\":\"0x32\",\"gvasBase64\":\"R1ZBUwAAAA==\"}");
                byte[] palBin = SaveCrypto.EncodePalworldPlz(palJson);
                string palBack = SaveCrypto.DecodePalworldPlz(palBin);
                if (!palBack.Contains("\"gvasBase64\":\"R1ZBUwAAAA==\"")) return 8;

                byte[] gz = SaveCrypto.CompressGzip(Encoding.UTF8.GetBytes(sample));
                if (Encoding.UTF8.GetString(SaveCrypto.DecompressGzip(gz)) != sample) return 9;

                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sample));
                if (Encoding.UTF8.GetString(Convert.FromBase64String(b64)) != sample) return 10;

                if (SaveCrypto.MinifyJson(SaveCrypto.PrettyPrintJson(sample)) != sample) return 11;

                foreach (var lc in I18n.LangCodes)
                {
                    if (I18n.T(lc, "btnOpen") == "btnOpen") return 12;
                }

                byte[] zOk = SaveCrypto.CompressZlib(Encoding.UTF8.GetBytes(sample));
                zOk[zOk.Length - 1] ^= 0xFF;
                bool zCaught = false;
                try { SaveCrypto.DecompressZlib(zOk); } catch (InvalidDataException) { zCaught = true; }
                if (!zCaught) return 13;

                bool lzBombCaught = false;
                try { Lz4Block.Decode(new byte[] { 0x10, 0x41 }, 0, 2, Lz4Block.MaxDecompressedBytes + 1); } catch (InvalidDataException) { lzBombCaught = true; }
                if (!lzBombCaught) return 14;

                Console.WriteLine("PORTABLE_SELFTEST_ALL_11_MODES_AND_SECURITY_OK");
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }
    }
}
