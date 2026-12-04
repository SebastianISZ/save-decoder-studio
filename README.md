<p align="center">
  <img src="logo-header.png" width="88" height="88" alt="Save Decoder Studio">
</p>

<h1 align="center">Save Decoder Studio</h1>

<p align="center">
  <a href="https://github.com/SebastianISZ/save-decoder-studio/releases/latest"><img src="https://img.shields.io/badge/Download-Portable%20.exe%20(v2.1.0)-0E5A6B?style=flat-square" alt="Download Portable EXE"></a>
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11%20(.NET%204.x)-1B1A17?style=flat-square" alt="Windows .NET 4.x">
  <img src="https://img.shields.io/badge/Languages-EN%20%7C%20ES%20%7C%20PT%20%7C%20%E4%B8%AD%E6%96%87%20%7C%20FR-1E6B3C?style=flat-square" alt="5 Languages">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-5C5750?style=flat-square" alt="MIT License"></a>
</p>

<p align="center">
  <strong>Single-file Windows save-file decoder, inspector, and safe re-encryptor with automatic <code>.bak</code> backups and 5-language live UI.</strong><br>
  English · Español (LatAm / ES) · Português · 中文 · Français
</p>

---

## Download / Descarga / Download / 下载 / Téléchargement

- **Direct Portable Binary:** [`SaveDecoderStudio.exe` (GitHub Releases v2.1.0)](https://github.com/SebastianISZ/save-decoder-studio/releases/latest/download/SaveDecoderStudio.exe)
- Zero installation, zero external DLLs, zero telemetry, 100% local execution.

---

## Technical Codec Matrix (11 Verified Modes)

| Icon | Game / Mode | Save Files | Cryptographic / Compression Pipeline | Default Windows Save Path |
|---|---|---|---|---|
| <img src="assets/icons/phasmophobia.png" width="76" alt="Phasmophobia"> | **Phasmophobia** | `SaveFile.txt` | Unity Easy Save 3: 16-byte random IV + PBKDF2-HMAC-SHA1 (100 iterations) + `AES-128-CBC` (PKCS7) + optional GZip | `%USERPROFILE%\AppData\LocalLow\Kinetic Games\Phasmophobia\SaveFile.txt` |
| <img src="assets/icons/repo.png" width="76" alt="R.E.P.O."> | **R.E.P.O.** | `REPO_SAVE_*.es3` | Unity Easy Save 3: 16-byte random IV + PBKDF2-HMAC-SHA1 (100 iterations) + `AES-128-CBC` (PKCS7) + optional GZip | `%USERPROFILE%\AppData\LocalLow\semiwork\Repo\saves\` |
| <img src="assets/icons/lethal.png" width="76" alt="Lethal Company"> | **Lethal Company** | `LCSaveFile1..3` | Unity Easy Save 3: 16-byte random IV + PBKDF2-HMAC-SHA1 (100 iterations) + `AES-128-CBC` (PKCS7) + optional GZip | `%USERPROFILE%\AppData\LocalLow\ZeekerssRBLX\Lethal Company\LCSaveFile1` |
| <img src="assets/icons/nms.png" width="76" alt="No Man's Sky"> | **No Man's Sky** | `save*.hg`, `accountdata.hg` | Sequential 16-byte chunk headers (`0xFEEDA1E5`, `compSize`, `decompSize`) + pure-C# **LZ4 Block** (`0x80000` chunks) -> UTF-8 JSON | `%APPDATA%\HelloGames\NMS\` |
| <img src="assets/icons/palworld.png" width="76" alt="Palworld"> | **Palworld** | `Level.sav`, `Players/*.sav` | 12-byte `PlZ` container (`uncompLen`, `compLen`, `PlZ`, `0x31` single Zlib / `0x32` double Zlib + Adler-32) -> Unreal `GVAS` lossless envelope | `%LOCALAPPDATA%\Pal\Saved\SaveGames\` |
| <img src="assets/icons/hollow.png" width="76" alt="Hollow Knight"> | **Hollow Knight** | `user1.dat..user4.dat` | 22-byte Unity `BinaryFormatter` header + LEB128 length + Base64 + `AES-256-ECB` (PKCS7) -> UTF-8 JSON | `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\user1.dat` |
| <img src="assets/icons/sts.png" width="76" alt="Slay the Spire"> | **Slay the Spire** | `*.autosave`, `*.save` | Base64 + Repeating-Key XOR (`key`) -> UTF-8 JSON | `C:\Program Files (x86)\Steam\steamapps\common\SlayTheSpire\saves\` |
| <img src="assets/icons/balatro.png" width="76" alt="Balatro"> | **Balatro** | `save.jkr`, `profile.jkr` | Raw Deflate (`RFC 1951`) -> Lua serialized table (`return { ... }`) | `%APPDATA%\Balatro\1\save.jkr` |
| <img src="assets/icons/rpgmaker.png" width="76" alt="RPG Maker MV/MZ"> | **RPG Maker MV / MZ** | `*.rpgsave`, `*.rmmzsave` | LZ-String Base64 -> UTF-8 JSON (OMORI, Fear & Hunger, LISA) | `<GameFolder>\www\save\file1.rpgsave` |
| <img src="assets/icons/base64.png" width="76" alt="Generic Base64"> | **Generic Base64** | `*.txt`, `*.sav` | Standard Base64 UTF-8 encode/decode | Any Base64 text save |
| <img src="assets/icons/gzip.png" width="76" alt="Generic GZip"> | **Generic GZip** | `*.gz`, `*.sav` | GZip stream (`RFC 1952`, `0x1F 0x8B`) | Any GZip-compressed save |

---

## Security & Reliability Architecture

- **Decompression Bomb & OOM Protection:** All `GZip`, `Deflate`, `Zlib`, and `LZ4` decoders enforce a strict `128 MB` (`134,217,728` bytes) hard cap via `CopyWithLimit` and overflow-safe subtraction bounds checks (`litLen > sEnd - sp`).
- **Zlib Integrity Verification:** `DecompressZlib` validates `CMF/FLG` modulo-31 header bits, `FDICT` offset, and the trailing big-endian **Adler-32** checksum before accepting `Palworld PlZ` payloads.
- **Atomic Writes + `.bak` Preservation:** `SaveEncodedFile` writes to `<target>.tmp` first, preserves `<target>.bak` (the original untouched save) if not already present, and atomically replaces the target file.
- **Large-File Editor Support:** `editorBox.MaxLength = 0` removes the default WinForms `32 KB` edit/paste ceiling; JSON formatting/minifying is guarded against non-JSON payloads (such as *Balatro* Lua tables).

---

## Multilingual Usage Guides

### English
1. Download `SaveDecoderStudio.exe` from [Releases](https://github.com/SebastianISZ/save-decoder-studio/releases/latest) and run it (no install required).
2. Select your game in the left panel; click **Open** next to the Windows path to jump straight to its save folder.
3. Click **Open save file...** (or drag and drop the file onto the window).
4. Edit values directly in **2. Decoded editor** (e.g. `PlayersMoney`, `GroupCredits`, `currency`, `Units`, `geo`, `gold`, `dollars`). Note: *Palworld* `GVAS` is binary, so it exposes `previewStrings` and lossless `gvasBase64` for safe `PlZ` unpack/repack.
5. Click **Re-encrypt & save (safe .bak)** to write your updated save with an automatic `.bak` backup.

### Español (Latinoamérica / España)
1. Descarga `SaveDecoderStudio.exe` desde [Releases](https://github.com/SebastianISZ/save-decoder-studio/releases/latest) y ejecútalo directamente.
2. Elige el juego en la lista lateral (puedes pulsar **Abrir** junto a la ruta de Windows para ir directo a su carpeta).
3. Pulsa **Abrir archivo de guardado...** o arrastra tu partida a la ventana.
4. Edita tus valores en **2. Editor desencriptado** (dinero, créditos, nivel, geo, oro, etc.). En *Palworld*, al ser `GVAS` binario, el editor permite desempaquetar y reempaquetar `PlZ` sin pérdida.
5. Pulsa **Re-encriptar y guardar (.bak seguro)** para guardar con respaldo `.bak` automático y escritura atómica.

### Português
1. Baixe `SaveDecoderStudio.exe` em [Releases](https://github.com/SebastianISZ/save-decoder-studio/releases/latest) e execute sem instalação.
2. Selecione o jogo no painel esquerdo e use **Abrir** ao lado do caminho do Windows para abrir a pasta de saves.
3. Clique em **Abrir arquivo de save...** ou arraste o arquivo para a janela.
4. Edite os valores diretamente em **2. Editor descriptografado** e clique em **Re-criptografar e salvar (.bak)** para gravar com backup automático.

### 中文 (Chinese)
1. 从 [Releases](https://github.com/SebastianISZ/save-decoder-studio/releases/latest) 下载单文件便携版 `SaveDecoderStudio.exe`，无需安装即可运行。
2. 在左侧列表选择对应游戏（点击 Windows 路径旁的“打开”可直接定位存档目录）。
3. 点击“打开存档文件...”或直接将存档拖入窗口。
4. 在“2. 解密编辑器”中直接修改 JSON（或 *Balatro* 的 Lua 表）数值，点击“重新加密并保存 (.bak 备份)”即可自动创建 `.bak` 备份并安全写入。

### Français
1. Téléchargez `SaveDecoderStudio.exe` depuis [Releases](https://github.com/SebastianISZ/save-decoder-studio/releases/latest) et lancez-le directement.
2. Sélectionnez votre jeu dans la liste à gauche puis cliquez sur **Ouvrir un fichier de sauvegarde...** (ou glissez-déposez le fichier).
3. Modifiez les valeurs dans **2. Editeur dechiffre** et cliquez sur **Rechiffrer et enregistrer (.bak)** pour sauvegarder de manière atomique avec copie `.bak`.

---

## Build & Self-Test from Source

Requires Windows with .NET Framework 4.x (`csc.exe` built into Windows 10/11 — no Visual Studio or NuGet packages needed):

```powershell
.\build-portable.ps1
.\SaveDecoderStudio.exe --self-test
```

The `--self-test` flag runs 14 automated checks covering round-trip encode/decode across all 11 modes, 100 KB+ LZ4 block compression, Adler-32 corruption rejection, 128 MB anti-bomb bounds rejection, JSON formatting/minifying, and all 5 UI language dictionaries.

## License

MIT — See [LICENSE](LICENSE).
