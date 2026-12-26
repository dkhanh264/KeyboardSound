using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace KeyboardSound
{
    public enum SoundKind
    {
        KeyDown = 0,
        KeySpecial = 1,
        KeyBackspace = 2,
        KeySpace = 3,
        KeyHold = 4,
        KeyUp = 5,
        KeySpecialUp = 6,
        KeyBackspaceUp = 7,
        KeySpaceUp = 8,
        MouseLeft = 9,
        MouseRight = 10,
        MouseMiddle = 11,
        MouseLeftUp = 12,
        MouseRightUp = 13,
        MouseMiddleUp = 14
    }

    public enum SoundProfile
    {
        HayyothMastered = 0,
        Rainy75 = 1,
        LubedTactile = 2,
        DeepThocky = 3,
        HhkbTopre = 4,
        CherryMxBlue = 5,
        HolyPanda = 6,
        BlackInk = 7,
        MarblyPeFoam = 8,
        VintageTypewriter = 9,
        SilentBoba = 10,
        CustomWav = 11
    }

    public enum MouseProfile
    {
        Default = 0,
        GamingOmron = 1,
        SilentSoft = 2,
        CreamyThock = 3,
        HeavyRetro = 4,
        CrystalPop = 5,
        CustomWav = 6
    }

    public enum KeyHoldMode
    {
        Off = 0,
        BackspaceOnly = 1,
        All = 2
    }

    internal static class SoundFiles
    {
        public const int ProfileCount = 12;
        public const int MouseProfileCount = 7;
        public const int MaxVolumePercent = 200;

        public static readonly string[] FileNames = new string[]
        {
            "key_down.wav",
            "key_special.wav",
            "key_backspace.wav",
            "key_space.wav",
            "key_hold.wav",
            "key_up.wav",
            "key_special_up.wav",
            "key_backspace_up.wav",
            "key_space_up.wav",
            "mouse_left.wav",
            "mouse_right.wav",
            "mouse_middle.wav",
            "mouse_left_up.wav",
            "mouse_right_up.wav",
            "mouse_middle_up.wav"
        };

        private static readonly string[] ProfileSlugs = new string[]
        {
            "hayyoth",
            "rainy-75",
            "lubed-tactile",
            "thocky",
            "topre",
            "mx-blue",
            "holy-panda",
            "black-ink",
            "marbly",
            "typewriter",
            "silent-boba",
            "custom"
        };

        private static readonly string[] ProfileFolders = new string[]
        {
            "hayyoth",
            "rainy-75",
            "lubed-tactile",
            "thocky",
            "topre",
            "mx-blue",
            "holy-panda",
            "black-ink",
            "marbly",
            "typewriter",
            "silent-boba",
            null
        };

        private static readonly string[] ProfileDisplayNames = new string[]
        {
            "Hayyoth - Studio Mastered",
            "Rainy 75 - Creamy Thock",
            "Ikki68 Aurora - Lubed Tactile",
            "Deep Thocky Custom",
            "HHKB Topre - Silent Capacitive",
            "Cherry MX Blue - Clicky",
            "Holy Panda - Poppy Tactile",
            "Gateron Black Ink - Deep Linear",
            "PE Foam Marbly - Mahjong",
            "Vintage Typewriter - Mechanical",
            "Silent Boba U4 - Whisper",
            "Custom WAV (Thư mục sounds/)"
        };

        private static readonly string[] ProfileShortNames = new string[]
        {
            "Hayyoth Mastered",
            "Rainy 75",
            "Lubed Tactile",
            "Deep Thocky",
            "HHKB Topre",
            "Cherry MX Blue",
            "Holy Panda",
            "Gateron Black Ink",
            "PE Foam Marbly",
            "Vintage Typewriter",
            "Silent Boba U4",
            "Custom WAV"
        };

        private static readonly string[] MouseProfileSlugs = new string[]
        {
            "default",
            "gaming-omron",
            "silent-soft",
            "creamy-thock",
            "heavy-retro",
            "crystal-pop",
            "custom"
        };

        private static readonly string[] MouseProfileFolders = new string[]
        {
            "default",
            "gaming-omron",
            "silent-soft",
            "creamy-thock",
            "heavy-retro",
            "crystal-pop",
            null
        };

        private static readonly string[] MouseProfileDisplayNames = new string[]
        {
            "Standard Crisp (Mặc định)",
            "Gaming Omron - Snappy",
            "Silent Mute - Êm dịu",
            "Creamy Thock - Trầm ấm",
            "Heavy Retro - Đầm tay",
            "Crystal Pop - Trong sáng",
            "Custom Mouse WAV (Thư mục sounds/)"
        };

        private static readonly string[] MouseProfileShortNames = new string[]
        {
            "Standard Crisp",
            "Gaming Omron",
            "Silent Mute",
            "Creamy Thock",
            "Heavy Retro",
            "Crystal Pop",
            "Custom Mouse WAV"
        };

        public static string GetFileName(SoundKind kind)
        {
            return FileNames[(int)kind];
        }

        public static string GetProfileFolder(SoundProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < ProfileFolders.Length)
            {
                return ProfileFolders[idx];
            }
            return null;
        }

        public static string GetProfileSlug(SoundProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < ProfileSlugs.Length)
            {
                return ProfileSlugs[idx];
            }
            return ProfileSlugs[(int)SoundProfile.Rainy75];
        }

        public static string GetProfileDisplayName(SoundProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < ProfileDisplayNames.Length)
            {
                return ProfileDisplayNames[idx];
            }
            return ProfileDisplayNames[(int)SoundProfile.Rainy75];
        }

        public static string GetProfileShortName(SoundProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < ProfileShortNames.Length)
            {
                return ProfileShortNames[idx];
            }
            return ProfileShortNames[(int)SoundProfile.Rainy75];
        }

        public static string GetMouseProfileFolder(MouseProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < MouseProfileFolders.Length)
            {
                return MouseProfileFolders[idx];
            }
            return null;
        }

        public static string GetMouseProfileSlug(MouseProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < MouseProfileSlugs.Length)
            {
                return MouseProfileSlugs[idx];
            }
            return MouseProfileSlugs[(int)MouseProfile.Default];
        }

        public static string GetMouseProfileDisplayName(MouseProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < MouseProfileDisplayNames.Length)
            {
                return MouseProfileDisplayNames[idx];
            }
            return MouseProfileDisplayNames[(int)MouseProfile.Default];
        }

        public static string GetMouseProfileShortName(MouseProfile profile)
        {
            int idx = (int)profile;
            if (idx >= 0 && idx < MouseProfileShortNames.Length)
            {
                return MouseProfileShortNames[idx];
            }
            return MouseProfileShortNames[(int)MouseProfile.Default];
        }

        public static string GetKeyHoldSlug(KeyHoldMode mode)
        {
            switch (mode)
            {
                case KeyHoldMode.Off: return "off";
                case KeyHoldMode.BackspaceOnly: return "backspace";
                case KeyHoldMode.All: return "all";
                default: return "backspace";
            }
        }

        public static bool TryParseProfile(string input, out SoundProfile profile)
        {
            profile = SoundProfile.Rainy75;
            if (input == null) return false;
            string lower = input.Trim().ToLowerInvariant();
            if (lower == "0" || lower == "hayyoth" || lower == "hayyoth-mastered")
            {
                profile = SoundProfile.HayyothMastered;
                return true;
            }
            if (lower == "1" || lower == "rainy-75" || lower == "rainy75" || lower == "rainy")
            {
                profile = SoundProfile.Rainy75;
                return true;
            }
            if (lower == "2" || lower == "lubed-tactile" || lower == "lubed" || lower == "ikki68")
            {
                profile = SoundProfile.LubedTactile;
                return true;
            }
            if (lower == "3" || lower == "thocky" || lower == "deep-thocky")
            {
                profile = SoundProfile.DeepThocky;
                return true;
            }
            if (lower == "4" || lower == "topre" || lower == "hhkb" || lower == "hhkb-topre")
            {
                profile = SoundProfile.HhkbTopre;
                return true;
            }
            if (lower == "5" || lower == "mx-blue" || lower == "mxblue" || lower == "blue" || lower == "clicky")
            {
                profile = SoundProfile.CherryMxBlue;
                return true;
            }
            if (lower == "6" || lower == "holy-panda" || lower == "holypanda" || lower == "panda")
            {
                profile = SoundProfile.HolyPanda;
                return true;
            }
            if (lower == "7" || lower == "black-ink" || lower == "blackink" || lower == "ink")
            {
                profile = SoundProfile.BlackInk;
                return true;
            }
            if (lower == "8" || lower == "marbly" || lower == "mahjong" || lower == "pe-foam")
            {
                profile = SoundProfile.MarblyPeFoam;
                return true;
            }
            if (lower == "9" || lower == "typewriter" || lower == "vintage" || lower == "ibm")
            {
                profile = SoundProfile.VintageTypewriter;
                return true;
            }
            if (lower == "10" || lower == "silent-boba" || lower == "silentboba" || lower == "boba" || lower == "silent")
            {
                profile = SoundProfile.SilentBoba;
                return true;
            }
            if (lower == "11" || lower == "custom" || lower == "custom-wav")
            {
                profile = SoundProfile.CustomWav;
                return true;
            }
            return false;
        }

        public static bool TryParseMouseProfile(string input, out MouseProfile profile)
        {
            profile = MouseProfile.Default;
            if (input == null) return false;
            string lower = input.Trim().ToLowerInvariant();
            if (lower == "0" || lower == "default" || lower == "standard")
            {
                profile = MouseProfile.Default;
                return true;
            }
            if (lower == "1" || lower == "gaming-omron" || lower == "omron" || lower == "gaming")
            {
                profile = MouseProfile.GamingOmron;
                return true;
            }
            if (lower == "2" || lower == "silent-soft" || lower == "silent" || lower == "mute")
            {
                profile = MouseProfile.SilentSoft;
                return true;
            }
            if (lower == "3" || lower == "creamy-thock" || lower == "creamy" || lower == "thock")
            {
                profile = MouseProfile.CreamyThock;
                return true;
            }
            if (lower == "4" || lower == "heavy-retro" || lower == "heavy" || lower == "retro")
            {
                profile = MouseProfile.HeavyRetro;
                return true;
            }
            if (lower == "5" || lower == "crystal-pop" || lower == "crystal" || lower == "pop")
            {
                profile = MouseProfile.CrystalPop;
                return true;
            }
            if (lower == "6" || lower == "custom" || lower == "custom-wav")
            {
                profile = MouseProfile.CustomWav;
                return true;
            }
            return false;
        }

        public static bool TryParseKeyHoldConfig(string input, out KeyHoldMode mode)
        {
            mode = KeyHoldMode.BackspaceOnly;
            if (input == null) return false;
            string lower = input.Trim().ToLowerInvariant();
            if (lower == "0" || lower == "false" || lower == "off" || lower == "none")
            {
                mode = KeyHoldMode.Off;
                return true;
            }
            if (lower == "backspace" || lower == "bs" || lower == "backspace-only")
            {
                mode = KeyHoldMode.BackspaceOnly;
                return true;
            }
            if (lower == "1" || lower == "2" || lower == "all" || lower == "on" || lower == "true")
            {
                mode = KeyHoldMode.All;
                return true;
            }
            return false;
        }
    }

    internal static class SoundSynthesizer
    {
        public const int SampleRate = 48000;
        private const double TwoPi = Math.PI * 2.0;

        public static short[][] CreateFallbackSamples()
        {
            int count = SoundFiles.FileNames.Length;
            short[][] result = new short[count][];
            for (int i = 0; i < count; i++)
            {
                result[i] = SynthesizeThock((SoundKind)i);
            }
            return result;
        }

        public static void EnsureDefaultWavFiles(string soundsDir)
        {
            if (!Directory.Exists(soundsDir))
            {
                Directory.CreateDirectory(soundsDir);
            }

            int count = SoundFiles.FileNames.Length;
            for (int i = 0; i < count; i++)
            {
                SoundKind kind = (SoundKind)i;
                string path = Path.Combine(soundsDir, SoundFiles.GetFileName(kind));
                if (!File.Exists(path))
                {
                    short[] pcm = SynthesizeThock(kind);
                    WriteWavFile(path, pcm, SampleRate);
                }
            }
        }

        public static void WriteWavFile(string path, short[] samples, int sampleRate)
        {
            int dataBytes = samples.Length * 2;
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));

                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((ushort)1);
                bw.Write((ushort)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((ushort)2);
                bw.Write((ushort)16);

                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    bw.Write(samples[i]);
                }
            }
        }

        private static short[] SynthesizeThock(SoundKind kind)
        {
            switch (kind)
            {
                case SoundKind.KeyDown:
                    return RenderTone(38, 101, 215.0, 88.0, 85.0, 0.72, 1850.0, 310.0, 0.38, 0.24, 0.90);
                case SoundKind.KeySpecial:
                    return RenderTone(48, 102, 155.0, 64.0, 68.0, 0.80, 1350.0, 250.0, 0.34, 0.22, 0.92);
                case SoundKind.KeyBackspace:
                    return RenderTone(44, 111, 175.0, 74.0, 76.0, 0.78, 1500.0, 270.0, 0.35, 0.22, 0.90);
                case SoundKind.KeySpace:
                    return RenderTone(52, 108, 138.0, 58.0, 62.0, 0.82, 1200.0, 240.0, 0.32, 0.22, 0.92);
                case SoundKind.KeyHold:
                    return RenderTone(18, 103, 720.0, 380.0, 210.0, 0.36, 1500.0, 320.0, 0.20, 0.12, 0.45);
                case SoundKind.KeyUp:
                    return RenderTone(22, 104, 520.0, 290.0, 170.0, 0.34, 1250.0, 260.0, 0.22, 0.14, 0.28);
                case SoundKind.KeySpecialUp:
                    return RenderTone(24, 109, 440.0, 240.0, 155.0, 0.36, 1100.0, 240.0, 0.22, 0.14, 0.30);
                case SoundKind.KeyBackspaceUp:
                    return RenderTone(23, 112, 470.0, 260.0, 160.0, 0.35, 1180.0, 250.0, 0.22, 0.14, 0.29);
                case SoundKind.KeySpaceUp:
                    return RenderTone(28, 110, 390.0, 210.0, 145.0, 0.38, 980.0, 220.0, 0.22, 0.15, 0.30);
                case SoundKind.MouseLeft:
                    return RenderTone(20, 105, 1180.0, 520.0, 240.0, 0.52, 2850.0, 340.0, 0.45, 0.18, 0.85);
                case SoundKind.MouseRight:
                    return RenderTone(22, 106, 940.0, 420.0, 220.0, 0.52, 2250.0, 300.0, 0.42, 0.18, 0.85);
                case SoundKind.MouseMiddle:
                    return RenderTone(20, 107, 780.0, 350.0, 220.0, 0.48, 1800.0, 280.0, 0.35, 0.16, 0.80);
                case SoundKind.MouseLeftUp:
                    return RenderTone(18, 113, 860.0, 410.0, 250.0, 0.38, 2200.0, 330.0, 0.34, 0.14, 0.62);
                case SoundKind.MouseRightUp:
                    return RenderTone(19, 114, 720.0, 340.0, 235.0, 0.38, 1850.0, 310.0, 0.32, 0.14, 0.62);
                case SoundKind.MouseMiddleUp:
                default:
                    return RenderTone(19, 115, 620.0, 290.0, 230.0, 0.35, 1500.0, 290.0, 0.28, 0.12, 0.58);
            }
        }

        private static short[] RenderTone(
            int durationMs,
            int seed,
            double bodyStartHz,
            double bodyEndHz,
            double bodyDecay,
            double bodyGain,
            double clickHz,
            double clickDecay,
            double clickGain,
            double noiseGain,
            double masterGain)
        {
            int totalSamples = (SampleRate * durationMs) / 1000;
            short[] buffer = new short[totalSamples];
            Random rng = new Random(seed);

            double bodyPhase = 0.0;
            double clickPhase = 0.0;
            double lpNoise = 0.0;
            double attackSamples = SampleRate * 0.0004;
            double fadeOutStart = totalSamples * 0.82;

            for (int i = 0; i < totalSamples; i++)
            {
                double t = (double)i / SampleRate;
                double progress = (double)i / totalSamples;

                double bodyFreq = bodyEndHz + (bodyStartHz - bodyEndHz) * Math.Exp(-t * 140.0);
                bodyPhase += TwoPi * bodyFreq / SampleRate;
                double body = Math.Sin(bodyPhase) * Math.Exp(-t * bodyDecay) * bodyGain;

                clickPhase += TwoPi * clickHz / SampleRate;
                double click = (Math.Sin(clickPhase) + 0.4 * Math.Sin(clickPhase * 1.73)) * Math.Exp(-t * clickDecay) * clickGain;

                double white = rng.NextDouble() * 2.0 - 1.0;
                lpNoise = lpNoise + 0.38 * (white - lpNoise);
                double noise = lpNoise * Math.Exp(-t * (clickDecay * 0.85)) * noiseGain;

                double env = 1.0;
                if (i < attackSamples)
                {
                    env = i / attackSamples;
                }
                else if (i > fadeOutStart)
                {
                    env = Math.Max(0.0, (totalSamples - i) / (totalSamples - fadeOutStart));
                }

                double mixed = (body + click + noise) * env * masterGain;
                double softClipped = Math.Tanh(mixed * 1.35);
                int sampleVal = (int)(softClipped * 32000.0);
                if (sampleVal > short.MaxValue) sampleVal = short.MaxValue;
                if (sampleVal < short.MinValue) sampleVal = short.MinValue;
                buffer[i] = (short)sampleVal;
            }

            return buffer;
        }
    }

    internal static class WavLoader
    {
        public static short[] LoadWavAsMono48000(string filePath)
        {
            return LoadWavAsMono48000(filePath, true);
        }

        public static short[] LoadWavAsMono48000(string filePath, bool autoTrimLeadSilence)
        {
            byte[] raw = File.ReadAllBytes(filePath);
            if (raw.Length < 44)
            {
                throw new InvalidDataException("File WAV qua ngan: " + filePath);
            }

            if (Encoding.ASCII.GetString(raw, 0, 4) != "RIFF" ||
                Encoding.ASCII.GetString(raw, 8, 4) != "WAVE")
            {
                throw new InvalidDataException("Khong phai dinh dang RIFF/WAVE: " + filePath);
            }

            ushort audioFormat = 0;
            ushort channels = 0;
            int sampleRate = 0;
            ushort bitsPerSample = 0;
            int dataOffset = -1;
            int dataLength = 0;

            int pos = 12;
            while (pos + 8 <= raw.Length)
            {
                string chunkId = Encoding.ASCII.GetString(raw, pos, 4);
                int chunkSize = BitConverter.ToInt32(raw, pos + 4);
                int payloadPos = pos + 8;
                if (chunkSize < 0 || payloadPos + chunkSize > raw.Length)
                {
                    break;
                }

                if (chunkId == "fmt " && chunkSize >= 16)
                {
                    audioFormat = BitConverter.ToUInt16(raw, payloadPos);
                    channels = BitConverter.ToUInt16(raw, payloadPos + 2);
                    sampleRate = BitConverter.ToInt32(raw, payloadPos + 4);
                    bitsPerSample = BitConverter.ToUInt16(raw, payloadPos + 14);
                }
                else if (chunkId == "data")
                {
                    dataOffset = payloadPos;
                    dataLength = chunkSize;
                    break;
                }

                int step = chunkSize + (chunkSize & 1);
                pos = payloadPos + step;
            }

            if (dataOffset < 0 || channels == 0 || sampleRate <= 0)
            {
                throw new InvalidDataException("Thieu chunk fmt hoac data trong file WAV: " + filePath);
            }

            if (audioFormat != 1 && audioFormat != 3)
            {
                throw new NotSupportedException("Chi ho tro WAV PCM hoac IEEE Float: " + filePath);
            }

            int bytesPerSample = bitsPerSample / 8;
            int frameSize = bytesPerSample * channels;
            if (frameSize <= 0)
            {
                throw new InvalidDataException("Thong so bit/kenh khong hop le: " + filePath);
            }

            int frameCount = dataLength / frameSize;
            int maxInputFrames = sampleRate * 2;
            if (frameCount > maxInputFrames)
            {
                frameCount = maxInputFrames;
            }

            float[] mono = new float[frameCount];
            for (int f = 0; f < frameCount; f++)
            {
                int frameOffset = dataOffset + f * frameSize;
                float sum = 0.0f;
                for (int ch = 0; ch < channels; ch++)
                {
                    int sampleOffset = frameOffset + ch * bytesPerSample;
                    sum += ReadNormalizedSample(raw, sampleOffset, audioFormat, bitsPerSample);
                }
                mono[f] = sum / channels;
            }

            if (mono.Length == 0)
            {
                return new short[1];
            }

            if (sampleRate != SoundSynthesizer.SampleRate)
            {
                int targetLen = (int)((long)mono.Length * SoundSynthesizer.SampleRate / sampleRate);
                if (targetLen < 1) targetLen = 1;
                if (targetLen > SoundSynthesizer.SampleRate * 2) targetLen = SoundSynthesizer.SampleRate * 2;

                float[] resampled = new float[targetLen];
                double ratio = (double)(mono.Length - 1) / Math.Max(1, targetLen - 1);
                for (int i = 0; i < targetLen; i++)
                {
                    double srcIdx = i * ratio;
                    int idx0 = (int)srcIdx;
                    int idx1 = idx0 + 1;
                    if (idx1 >= mono.Length) idx1 = mono.Length - 1;
                    double frac = srcIdx - idx0;
                    resampled[i] = (float)(mono[idx0] * (1.0 - frac) + mono[idx1] * frac);
                }
                mono = resampled;
            }

            if (autoTrimLeadSilence)
            {
                mono = TrimLeadingSilenceAndFade(mono);
            }

            return FloatToShort(mono);
        }

        private static float[] TrimLeadingSilenceAndFade(float[] mono)
        {
            float peak = 0.0f;
            for (int i = 0; i < mono.Length; i++)
            {
                float a = Math.Abs(mono[i]);
                if (a > peak) peak = a;
            }
            if (peak <= 0.015f)
            {
                return mono;
            }

            float threshold = Math.Max(peak * 0.075f, 0.012f);
            int firstAttack = 0;
            for (int i = 0; i < mono.Length; i++)
            {
                if (Math.Abs(mono[i]) >= threshold)
                {
                    firstAttack = i;
                    break;
                }
            }

            // Only trim when leading silence exceeds 0.5 ms (24 samples at 48 kHz)
            if (firstAttack <= 24)
            {
                return mono;
            }

            int start = Math.Max(0, firstAttack - 12);
            int len = mono.Length - start;
            if (len < 32)
            {
                return mono;
            }

            float[] trimmed = new float[len];
            Array.Copy(mono, start, trimmed, 0, len);

            int fadeIn = Math.Min(12, len / 4);
            for (int i = 0; i < fadeIn; i++)
            {
                float w = (float)(0.5 * (1.0 - Math.Cos(Math.PI * i / fadeIn)));
                trimmed[i] *= w;
            }

            int fadeOut = Math.Min(96, len / 3);
            int fadeStart = len - fadeOut;
            for (int i = 0; i < fadeOut; i++)
            {
                float w = (float)(0.5 * (1.0 + Math.Cos(Math.PI * i / fadeOut)));
                trimmed[fadeStart + i] *= w;
            }

            return trimmed;
        }

        public static short[] PitchShiftHermite(short[] input, double pitchRatio)
        {
            if (input == null || input.Length < 4 || Math.Abs(pitchRatio - 1.0) < 0.0005)
            {
                return input;
            }

            int newLen = Math.Max(16, (int)(input.Length / pitchRatio));
            short[] output = new short[newLen];
            for (int i = 0; i < newLen; i++)
            {
                double pos = i * pitchRatio;
                int idx = (int)pos;
                double frac = pos - idx;
                double ym1 = idx - 1 >= 0 ? input[idx - 1] : 0.0;
                double y0 = idx < input.Length ? input[idx] : 0.0;
                double y1 = idx + 1 < input.Length ? input[idx + 1] : 0.0;
                double y2 = idx + 2 < input.Length ? input[idx + 2] : 0.0;

                double c0 = y0;
                double c1 = 0.5 * (y1 - ym1);
                double c2 = ym1 - 2.5 * y0 + 2.0 * y1 - 0.5 * y2;
                double c3 = 0.5 * (y2 - ym1) + 1.5 * (y0 - y1);
                int val = (int)Math.Round(((c3 * frac + c2) * frac + c1) * frac + c0);
                if (val > short.MaxValue) val = short.MaxValue;
                if (val < short.MinValue) val = short.MinValue;
                output[i] = (short)val;
            }
            return output;
        }

        private static float ReadNormalizedSample(byte[] raw, int offset, ushort audioFormat, ushort bitsPerSample)
        {
            if (audioFormat == 3 && bitsPerSample == 32)
            {
                float v = BitConverter.ToSingle(raw, offset);
                if (v > 1.0f) return 1.0f;
                if (v < -1.0f) return -1.0f;
                return v;
            }

            switch (bitsPerSample)
            {
                case 8:
                    return (raw[offset] - 128) / 128.0f;
                case 16:
                    return BitConverter.ToInt16(raw, offset) / 32768.0f;
                case 24:
                    int b0 = raw[offset];
                    int b1 = raw[offset + 1] << 8;
                    int b2 = ((sbyte)raw[offset + 2]) << 16;
                    return (b0 | b1 | b2) / 8388608.0f;
                case 32:
                    return BitConverter.ToInt32(raw, offset) / 2147483648.0f;
                default:
                    throw new NotSupportedException("Khong ho tro do sau bit WAV: " + bitsPerSample);
            }
        }

        private static short[] FloatToShort(float[] samples)
        {
            short[] output = new short[samples.Length];
            for (int i = 0; i < samples.Length; i++)
            {
                int val = (int)(samples[i] * 32767.0f);
                if (val > short.MaxValue) val = short.MaxValue;
                if (val < short.MinValue) val = short.MinValue;
                output[i] = (short)val;
            }
            return output;
        }
    }

    internal sealed class LowLatencyAudioEngine : IDisposable
    {
        private const int ChannelCount = 16;
        private const int MaxBufferSamples = SoundSynthesizer.SampleRate * 2;
        private const int QueueCapacity = 256;
        private const int WAVE_MAPPER = -1;
        private const int WHDR_DONE = 0x00000001;
        private const int WHDR_PREPARED = 0x00000002;

        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        private struct WAVEFORMATEX
        {
            public ushort wFormatTag;
            public ushort nChannels;
            public uint nSamplesPerSec;
            public uint nAvgBytesPerSec;
            public ushort nBlockAlign;
            public ushort wBitsPerSample;
            public ushort cbSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WAVEHDR
        {
            public IntPtr lpData;
            public uint dwBufferLength;
            public uint dwBytesRecorded;
            public IntPtr dwUser;
            public uint dwFlags;
            public uint dwLoops;
            public IntPtr lpNext;
            public IntPtr reserved;
        }

        [DllImport("winmm.dll")]
        private static extern int waveOutOpen(
            out IntPtr phwo,
            int uDeviceID,
            ref WAVEFORMATEX pwfx,
            IntPtr dwCallback,
            IntPtr dwInstance,
            int fdwOpen);

        [DllImport("winmm.dll")]
        private static extern int waveOutPrepareHeader(IntPtr hwo, IntPtr pwh, int cbwh);

        [DllImport("winmm.dll")]
        private static extern int waveOutWrite(IntPtr hwo, IntPtr pwh, int cbwh);

        [DllImport("winmm.dll")]
        private static extern int waveOutUnprepareHeader(IntPtr hwo, IntPtr pwh, int cbwh);

        [DllImport("winmm.dll")]
        private static extern int waveOutReset(IntPtr hwo);

        [DllImport("winmm.dll")]
        private static extern int waveOutClose(IntPtr hwo);

        [StructLayout(LayoutKind.Sequential)]
        private struct PROPERTYKEY
        {
            public Guid fmtid;
            public uint pid;
        }

        [ComImport]
        [Guid("7991EEC9-7E89-4D85-8390-6C703CEC60C0")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMNotificationClient
        {
            [PreserveSig]
            int OnDeviceStateChanged([MarshalAs(UnmanagedType.LPWStr)] string pwstrDeviceId, uint dwNewState);

            [PreserveSig]
            int OnDeviceAdded([MarshalAs(UnmanagedType.LPWStr)] string pwstrDeviceId);

            [PreserveSig]
            int OnDeviceRemoved([MarshalAs(UnmanagedType.LPWStr)] string pwstrDeviceId);

            [PreserveSig]
            int OnDefaultDeviceChanged(int flow, int role, [MarshalAs(UnmanagedType.LPWStr)] string pwstrDefaultDeviceId);

            [PreserveSig]
            int OnPropertyValueChanged([MarshalAs(UnmanagedType.LPWStr)] string pwstrDeviceId, PROPERTYKEY key);
        }

        [ComImport]
        [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig]
            int EnumAudioEndpoints(int dataFlow, uint dwStateMask, out IntPtr ppDevices);

            [PreserveSig]
            int GetDefaultAudioEndpoint(int dataFlow, int role, out IntPtr ppEndpoint);

            [PreserveSig]
            int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string pwstrId, out IntPtr ppDevice);

            [PreserveSig]
            int RegisterEndpointNotificationCallback(IMMNotificationClient pClient);

            [PreserveSig]
            int UnregisterEndpointNotificationCallback(IMMNotificationClient pClient);
        }

        [ComImport]
        [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject
        {
        }

        private sealed class AudioEndpointNotifier : IMMNotificationClient
        {
            private readonly LowLatencyAudioEngine _owner;

            public AudioEndpointNotifier(LowLatencyAudioEngine owner)
            {
                _owner = owner;
            }

            public int OnDeviceStateChanged(string pwstrDeviceId, uint dwNewState)
            {
                return 0;
            }

            public int OnDeviceAdded(string pwstrDeviceId)
            {
                return 0;
            }

            public int OnDeviceRemoved(string pwstrDeviceId)
            {
                return 0;
            }

            public int OnDefaultDeviceChanged(int flow, int role, string pwstrDefaultDeviceId)
            {
                // eRender == 0; eConsole == 0, eMultimedia == 1
                if (flow == 0 && (role == 0 || role == 1))
                {
                    _owner.RequestAudioReopen();
                }
                return 0;
            }

            public int OnPropertyValueChanged(string pwstrDeviceId, PROPERTYKEY key)
            {
                return 0;
            }
        }

        private sealed class WaveOutChannel : IDisposable
        {
            private IntPtr _hWaveOut;
            private readonly short[] _buffer;
            private GCHandle _bufferHandle;
            private IntPtr _hdrPtr;
            private readonly int _hdrSize;
            private bool _isPrepared;
            private bool _disposed;

            public WaveOutChannel(ref WAVEFORMATEX format)
            {
                int res = waveOutOpen(out _hWaveOut, WAVE_MAPPER, ref format, IntPtr.Zero, IntPtr.Zero, 0);
                if (res != 0 || _hWaveOut == IntPtr.Zero)
                {
                    throw new InvalidOperationException("Khong the mo thiet bi am thanh waveOutOpen. Ma loi: " + res);
                }

                _buffer = new short[MaxBufferSamples];
                _bufferHandle = GCHandle.Alloc(_buffer, GCHandleType.Pinned);
                _hdrSize = Marshal.SizeOf(typeof(WAVEHDR));
                _hdrPtr = Marshal.AllocHGlobal(_hdrSize);

                WAVEHDR hdr = new WAVEHDR();
                hdr.lpData = _bufferHandle.AddrOfPinnedObject();
                Marshal.StructureToPtr(hdr, _hdrPtr, false);
            }

            public bool Play(short[] source, float gain)
            {
                if (_disposed || _hWaveOut == IntPtr.Zero || source == null || source.Length == 0)
                {
                    return false;
                }

                if (_isPrepared)
                {
                    WAVEHDR current = (WAVEHDR)Marshal.PtrToStructure(_hdrPtr, typeof(WAVEHDR));
                    if ((current.dwFlags & WHDR_DONE) == 0)
                    {
                        waveOutReset(_hWaveOut);
                    }
                    waveOutUnprepareHeader(_hWaveOut, _hdrPtr, _hdrSize);
                    _isPrepared = false;
                }

                int count = source.Length;
                if (count > MaxBufferSamples) count = MaxBufferSamples;

                if (gain >= 0.999f && gain <= 1.001f)
                {
                    Buffer.BlockCopy(source, 0, _buffer, 0, count * 2);
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        float scaled = (source[i] / 32768.0f) * gain;
                        float limited = SoftLimit(scaled);
                        int val = (int)(limited * 32767.0f);
                        if (val > short.MaxValue) val = short.MaxValue;
                        if (val < short.MinValue) val = short.MinValue;
                        _buffer[i] = (short)val;
                    }
                }

                WAVEHDR hdr = new WAVEHDR();
                hdr.lpData = _bufferHandle.AddrOfPinnedObject();
                hdr.dwBufferLength = (uint)(count * 2);
                hdr.dwBytesRecorded = 0;
                hdr.dwUser = IntPtr.Zero;
                hdr.dwFlags = 0;
                hdr.dwLoops = 0;
                hdr.lpNext = IntPtr.Zero;
                hdr.reserved = IntPtr.Zero;
                Marshal.StructureToPtr(hdr, _hdrPtr, false);

                int prepRes = waveOutPrepareHeader(_hWaveOut, _hdrPtr, _hdrSize);
                if (prepRes != 0)
                {
                    return false;
                }
                _isPrepared = true;
                int writeRes = waveOutWrite(_hWaveOut, _hdrPtr, _hdrSize);
                if (writeRes != 0)
                {
                    waveOutUnprepareHeader(_hWaveOut, _hdrPtr, _hdrSize);
                    _isPrepared = false;
                    return false;
                }
                return true;
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;

                if (_hWaveOut != IntPtr.Zero)
                {
                    waveOutReset(_hWaveOut);
                    if (_isPrepared && _hdrPtr != IntPtr.Zero)
                    {
                        waveOutUnprepareHeader(_hWaveOut, _hdrPtr, _hdrSize);
                        _isPrepared = false;
                    }
                    waveOutClose(_hWaveOut);
                    _hWaveOut = IntPtr.Zero;
                }

                if (_hdrPtr != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_hdrPtr);
                    _hdrPtr = IntPtr.Zero;
                }

                if (_bufferHandle.IsAllocated)
                {
                    _bufferHandle.Free();
                }
            }
        }

        private static float SoftLimit(float x)
        {
            const float knee = 0.80f;
            float ax = Math.Abs(x);
            if (ax <= knee) return x;
            float excess = (ax - knee) / (1.0f - knee);
            float shaped = knee + (1.0f - knee) * (float)Math.Tanh(excess);
            return x < 0.0f ? -shaped : shaped;
        }

        private struct QueuedSound
        {
            public SoundKind Kind;
            public int VariantHint;
            public float GainScale;
        }

        private readonly WaveOutChannel[] _channels;
        private readonly object _channelLock = new object();
        private readonly QueuedSound[] _queue = new QueuedSound[QueueCapacity];
        private readonly object _queueLock = new object();
        private readonly AutoResetEvent _signal = new AutoResetEvent(false);
        private readonly Stopwatch _audioClock = Stopwatch.StartNew();
        private readonly Thread _workerThread;
        private readonly string _profilesDir;
        private readonly string _mouseDir;
        private readonly string _customSoundsDir;
        private readonly bool _connectAudio;

        private IMMDeviceEnumerator _deviceEnumerator;
        private AudioEndpointNotifier _endpointNotifier;

        private int _readIdx;
        private int _writeIdx;
        private int _count;
        private int _nextChannel;
        private int _variantCounter;
        private long _reopenAfterMs;
        private long _nextReconnectMs;
        private volatile bool _reopenPending;
        private volatile bool _running = true;
        private volatile float _volume = 1.00f;
        private volatile short[][][] _activeVariants;
        private volatile bool _audioDeviceAvailable;
        private volatile string _initErrorMessage;

        public bool IsAudioDeviceAvailable { get { return _audioDeviceAvailable; } }
        public string InitErrorMessage { get { return _initErrorMessage; } }
        public SoundProfile CurrentProfile { get; private set; }
        public MouseProfile CurrentMouseProfile { get; private set; }

        public float Volume
        {
            get { return _volume; }
            set
            {
                float v = value;
                if (v < 0.0f) v = 0.0f;
                if (v > SoundFiles.MaxVolumePercent / 100.0f) v = SoundFiles.MaxVolumePercent / 100.0f;
                _volume = v;
            }
        }

        public LowLatencyAudioEngine(string soundsDir)
            : this(Path.Combine(soundsDir, "profiles"), Path.Combine(soundsDir, "mouse"), soundsDir, true)
        {
        }

        public LowLatencyAudioEngine(string profilesDir, string mouseDir, string customSoundsDir, bool connectAudio)
        {
            _profilesDir = profilesDir;
            _mouseDir = mouseDir;
            _customSoundsDir = customSoundsDir;
            _connectAudio = connectAudio;
            SetProfiles(SoundProfile.Rainy75, MouseProfile.Default);

            _channels = new WaveOutChannel[ChannelCount];
            if (!_connectAudio)
            {
                _audioDeviceAvailable = false;
                _initErrorMessage = "Offline mode";
                return;
            }

            lock (_channelLock)
            {
                OpenChannelsLocked();
            }
            if (!_audioDeviceAvailable)
            {
                Interlocked.Exchange(ref _nextReconnectMs, _audioClock.ElapsedMilliseconds + 2000);
            }

            RegisterEndpointNotifier();

            _workerThread = new Thread(AudioWorkerLoop);
            _workerThread.IsBackground = true;
            _workerThread.Priority = ThreadPriority.Highest;
            _workerThread.Name = "KeyboardSoundAudioThread";
            _workerThread.Start();
        }

        public void RequestAudioReopen()
        {
            if (!_running || !_connectAudio) return;
            long target = _audioClock.ElapsedMilliseconds + 300;
            Interlocked.Exchange(ref _reopenAfterMs, target);
            _reopenPending = true;
            _signal.Set();
        }

        private void OpenChannelsLocked()
        {
            DisposeChannelsLocked();

            WAVEFORMATEX format = new WAVEFORMATEX();
            format.wFormatTag = 1;
            format.nChannels = 1;
            format.nSamplesPerSec = SoundSynthesizer.SampleRate;
            format.wBitsPerSample = 16;
            format.nBlockAlign = 2;
            format.nAvgBytesPerSec = SoundSynthesizer.SampleRate * 2;
            format.cbSize = 0;

            try
            {
                for (int i = 0; i < ChannelCount; i++)
                {
                    _channels[i] = new WaveOutChannel(ref format);
                }
                _nextChannel = 0;
                _audioDeviceAvailable = true;
                _initErrorMessage = null;
            }
            catch (Exception ex)
            {
                _audioDeviceAvailable = false;
                _initErrorMessage = ex.Message;
                DisposeChannelsLocked();
            }
        }

        private void DisposeChannelsLocked()
        {
            if (_channels == null) return;
            for (int i = 0; i < ChannelCount; i++)
            {
                if (_channels[i] != null)
                {
                    _channels[i].Dispose();
                    _channels[i] = null;
                }
            }
        }

        private void MaybeReopenChannelsLocked()
        {
            if (!_connectAudio || !_running) return;
            long now = _audioClock.ElapsedMilliseconds;
            bool shouldOpen = false;

            if (_reopenPending)
            {
                long target = Interlocked.Read(ref _reopenAfterMs);
                if (now >= target)
                {
                    _reopenPending = false;
                    shouldOpen = true;
                }
            }
            else if (!_audioDeviceAvailable && now >= Interlocked.Read(ref _nextReconnectMs))
            {
                shouldOpen = true;
            }

            if (shouldOpen)
            {
                lock (_channelLock)
                {
                    OpenChannelsLocked();
                }
                if (!_audioDeviceAvailable)
                {
                    Interlocked.Exchange(ref _nextReconnectMs, now + 2000);
                }
            }
        }

        private void RegisterEndpointNotifier()
        {
            try
            {
                IMMDeviceEnumerator enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                AudioEndpointNotifier notifier = new AudioEndpointNotifier(this);
                int hr = enumerator.RegisterEndpointNotificationCallback(notifier);
                if (hr == 0)
                {
                    _deviceEnumerator = enumerator;
                    _endpointNotifier = notifier;
                }
                else
                {
                    Marshal.ReleaseComObject(enumerator);
                }
            }
            catch
            {
                _deviceEnumerator = null;
                _endpointNotifier = null;
            }
        }

        private void UnregisterEndpointNotifier()
        {
            IMMDeviceEnumerator enumerator = _deviceEnumerator;
            AudioEndpointNotifier notifier = _endpointNotifier;
            _deviceEnumerator = null;
            _endpointNotifier = null;
            if (enumerator != null)
            {
                try
                {
                    if (notifier != null)
                    {
                        enumerator.UnregisterEndpointNotificationCallback(notifier);
                    }
                }
                catch
                {
                }
                try
                {
                    Marshal.ReleaseComObject(enumerator);
                }
                catch
                {
                }
            }
        }

        public string SetProfiles(SoundProfile profile, MouseProfile mouseProfile)
        {
            short[][] fallback = SoundSynthesizer.CreateFallbackSamples();
            short[][][] bank = new short[SoundFiles.FileNames.Length][][];
            List<string> warnings = new List<string>();

            LoadKeyboardSounds(bank, profile, fallback, warnings);
            LoadMouseSounds(bank, mouseProfile, fallback, warnings);

            _activeVariants = bank;
            CurrentProfile = profile;
            CurrentMouseProfile = mouseProfile;

            if (warnings.Count > 0)
            {
                return string.Join("; ", warnings.ToArray());
            }
            return null;
        }

        public string SetProfile(SoundProfile profile)
        {
            return SetProfiles(profile, CurrentMouseProfile);
        }

        public string SetMouseProfile(MouseProfile mouseProfile)
        {
            return SetProfiles(CurrentProfile, mouseProfile);
        }

        public string ReloadCustomWavs()
        {
            return SetProfiles(SoundProfile.CustomWav, CurrentMouseProfile);
        }

        private void LoadCustomRange(short[][][] bank, int beginIdx, int endIdx, short[][] fallback, List<string> warnings)
        {
            SoundSynthesizer.EnsureDefaultWavFiles(_customSoundsDir);
            for (int i = beginIdx; i < endIdx; i++)
            {
                string fileName = SoundFiles.FileNames[i];
                string fullPath = Path.Combine(_customSoundsDir, fileName);
                short[] baseSample;
                try
                {
                    if (File.Exists(fullPath))
                    {
                        baseSample = WavLoader.LoadWavAsMono48000(fullPath, true);
                    }
                    else
                    {
                        baseSample = fallback[i];
                    }
                }
                catch (Exception ex)
                {
                    baseSample = fallback[i];
                    warnings.Add(fileName + ": " + ex.Message);
                }

                bank[i] = BuildVariantsForKind((SoundKind)i, baseSample);
            }
        }

        private void LoadKeyboardSounds(short[][][] bank, SoundProfile profile, short[][] fallback, List<string> warnings)
        {
            int mouseBegin = (int)SoundKind.MouseLeft;
            if (profile == SoundProfile.CustomWav)
            {
                LoadCustomRange(bank, 0, mouseBegin, fallback, warnings);
                return;
            }

            string folder = SoundFiles.GetProfileFolder(profile);
            string profileDir = !string.IsNullOrEmpty(folder)
                ? Path.Combine(_profilesDir, folder)
                : null;

            if (string.IsNullOrEmpty(profileDir) || !Directory.Exists(profileDir))
            {
                warnings.Add("Keyboard profile directory not found: " + (profileDir ?? ""));
                LoadCustomRange(bank, 0, mouseBegin, fallback, warnings);
                return;
            }

            bank[(int)SoundKind.KeyDown] = LoadMultiVariants(profileDir, "-down.wav", fallback[(int)SoundKind.KeyDown]);
            bank[(int)SoundKind.KeyUp] = LoadMultiVariants(profileDir, "-up.wav", fallback[(int)SoundKind.KeyUp]);

            bank[(int)SoundKind.KeySpecial] = BuildVariantsForKind(SoundKind.KeySpecial,
                LoadSingleOrFallback(profileDir, "k28-down.wav", fallback[(int)SoundKind.KeySpecial]));
            bank[(int)SoundKind.KeySpecialUp] = new short[][]
            {
                LoadSingleOrFallback(profileDir, "k28-up.wav", fallback[(int)SoundKind.KeySpecialUp])
            };

            bank[(int)SoundKind.KeyBackspace] = BuildVariantsForKind(SoundKind.KeyBackspace,
                LoadSingleOrFallback(profileDir, "k14-down.wav", fallback[(int)SoundKind.KeyBackspace]));
            bank[(int)SoundKind.KeyBackspaceUp] = new short[][]
            {
                LoadSingleOrFallback(profileDir, "k14-up.wav", fallback[(int)SoundKind.KeyBackspaceUp])
            };

            bank[(int)SoundKind.KeySpace] = BuildVariantsForKind(SoundKind.KeySpace,
                LoadSingleOrFallback(profileDir, "k57-down.wav", fallback[(int)SoundKind.KeySpace]));
            bank[(int)SoundKind.KeySpaceUp] = new short[][]
            {
                LoadSingleOrFallback(profileDir, "k57-up.wav", fallback[(int)SoundKind.KeySpaceUp])
            };

            bank[(int)SoundKind.KeyHold] = BuildVariantsForKind(SoundKind.KeyHold,
                LoadSingleOrFallback(profileDir, "key_hold.wav", fallback[(int)SoundKind.KeyHold]));
        }

        private void LoadMouseSounds(short[][][] bank, MouseProfile mouseProfile, short[][] fallback, List<string> warnings)
        {
            int mouseBegin = (int)SoundKind.MouseLeft;
            if (mouseProfile == MouseProfile.CustomWav)
            {
                LoadCustomRange(bank, mouseBegin, SoundFiles.FileNames.Length, fallback, warnings);
                return;
            }

            string folder = SoundFiles.GetMouseProfileFolder(mouseProfile);
            string mouseDir = !string.IsNullOrEmpty(folder)
                ? Path.Combine(_mouseDir, folder)
                : null;

            if (string.IsNullOrEmpty(mouseDir) || !Directory.Exists(mouseDir))
            {
                warnings.Add("Mouse profile directory not found: " + (mouseDir ?? ""));
                LoadCustomRange(bank, mouseBegin, SoundFiles.FileNames.Length, fallback, warnings);
                return;
            }

            bank[(int)SoundKind.MouseLeft] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_left.wav", fallback[(int)SoundKind.MouseLeft])
            };
            bank[(int)SoundKind.MouseRight] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_right.wav", fallback[(int)SoundKind.MouseRight])
            };
            bank[(int)SoundKind.MouseMiddle] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_middle.wav", fallback[(int)SoundKind.MouseMiddle])
            };
            bank[(int)SoundKind.MouseLeftUp] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_left_up.wav", fallback[(int)SoundKind.MouseLeftUp])
            };
            bank[(int)SoundKind.MouseRightUp] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_right_up.wav", fallback[(int)SoundKind.MouseRightUp])
            };
            bank[(int)SoundKind.MouseMiddleUp] = new short[][]
            {
                LoadSingleOrFallback(mouseDir, "mouse_middle_up.wav", fallback[(int)SoundKind.MouseMiddleUp])
            };
        }

        private static short[][] LoadMultiVariants(string profileDir, string suffix, short[] fallbackSample)
        {
            List<short[]> list = new List<short[]>();
            for (int v = 0; v < 8; v++)
            {
                string path = Path.Combine(profileDir, "v" + v + suffix);
                if (File.Exists(path))
                {
                    try
                    {
                        list.Add(WavLoader.LoadWavAsMono48000(path, false));
                    }
                    catch
                    {
                        // Ignore corrupt variant and continue
                    }
                }
            }

            if (list.Count == 0)
            {
                return BuildPitchVariants(fallbackSample, new double[] { 1.0, 0.985, 1.015, 0.975, 1.022 });
            }
            return list.ToArray();
        }

        private static short[] LoadSingleOrFallback(string profileDir, string fileName, short[] fallbackSample)
        {
            string path = Path.Combine(profileDir, fileName);
            if (!File.Exists(path))
            {
                return fallbackSample;
            }
            try
            {
                return WavLoader.LoadWavAsMono48000(path, false);
            }
            catch
            {
                return fallbackSample;
            }
        }

        private static short[][] BuildVariantsForKind(SoundKind kind, short[] baseSample)
        {
            if (kind == SoundKind.KeyDown || kind == SoundKind.KeyUp)
            {
                return BuildPitchVariants(baseSample, new double[] { 1.000, 0.982, 1.018, 0.974, 1.024, 0.991, 1.009 });
            }
            if (kind == SoundKind.KeySpecial || kind == SoundKind.KeyBackspace || kind == SoundKind.KeySpace || kind == SoundKind.KeyHold)
            {
                return BuildPitchVariants(baseSample, new double[] { 1.000, 0.988, 1.012 });
            }
            return new short[][] { baseSample };
        }

        private static short[][] BuildPitchVariants(short[] baseSample, double[] ratios)
        {
            short[][] variants = new short[ratios.Length][];
            for (int i = 0; i < ratios.Length; i++)
            {
                variants[i] = WavLoader.PitchShiftHermite(baseSample, ratios[i]);
            }
            return variants;
        }

        public void Enqueue(SoundKind kind)
        {
            Enqueue(kind, 0, 1.0f);
        }

        public void Enqueue(SoundKind kind, int vkCode)
        {
            Enqueue(kind, vkCode, 1.0f);
        }

        public void Enqueue(SoundKind kind, int vkCode, float gainScale)
        {
            if (!_running || !IsAudioDeviceAvailable)
            {
                return;
            }

            int seq = Interlocked.Increment(ref _variantCounter);
            int hint = (vkCode * 3 + seq) & 0x7FFFFFFF;

            lock (_queueLock)
            {
                if (_count >= QueueCapacity)
                {
                    _readIdx = (_readIdx + 1) % QueueCapacity;
                    _count--;
                }
                _queue[_writeIdx].Kind = kind;
                _queue[_writeIdx].VariantHint = hint;
                _queue[_writeIdx].GainScale = gainScale;
                _writeIdx = (_writeIdx + 1) % QueueCapacity;
                _count++;
            }
            _signal.Set();
        }

        private void AudioWorkerLoop()
        {
            while (_running)
            {
                if (_reopenPending || !_audioDeviceAvailable)
                {
                    _signal.WaitOne(150);
                }
                else
                {
                    _signal.WaitOne();
                }
                if (!_running) break;

                MaybeReopenChannelsLocked();

                while (_running)
                {
                    QueuedSound item;
                    bool hasItem = false;
                    lock (_queueLock)
                    {
                        if (_count > 0)
                        {
                            item = _queue[_readIdx];
                            _readIdx = (_readIdx + 1) % QueueCapacity;
                            _count--;
                            hasItem = true;
                        }
                        else
                        {
                            item = new QueuedSound();
                        }
                    }

                    if (!hasItem)
                    {
                        break;
                    }

                    short[][][] allVariants = _activeVariants;
                    int index = (int)item.Kind;
                    if (allVariants != null && index >= 0 && index < allVariants.Length)
                    {
                        short[][] variants = allVariants[index];
                        if (variants != null && variants.Length > 0)
                        {
                            short[] sample = variants[item.VariantHint % variants.Length];
                            float gain = _volume * item.GainScale;
                            if (variants.Length > 1)
                            {
                                gain *= (0.94f + 0.01f * (item.VariantHint % 7));
                            }
                            bool playOk = true;
                            lock (_channelLock)
                            {
                                if (_audioDeviceAvailable)
                                {
                                    WaveOutChannel ch = _channels[_nextChannel];
                                    _nextChannel = (_nextChannel + 1) % ChannelCount;
                                    if (ch != null)
                                    {
                                        playOk = ch.Play(sample, gain);
                                    }
                                }
                            }
                            if (!playOk)
                            {
                                RequestAudioReopen();
                            }
                        }
                    }
                }
            }
        }

        public void Dispose()
        {
            _running = false;
            _signal.Set();
            if (_workerThread != null && _workerThread.IsAlive)
            {
                _workerThread.Join(500);
            }

            UnregisterEndpointNotifier();

            lock (_channelLock)
            {
                DisposeChannelsLocked();
            }
            _signal.Close();
        }
    }

    internal sealed class GlobalInputHooks : IDisposable
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;

        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;

        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MBUTTONUP = 0x0208;

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private static GlobalInputHooks _activeInstance;
        private static readonly HookProc _keyboardProc = KeyboardHookCallback;
        private static readonly HookProc _mouseProc = MouseHookCallback;

        private readonly LowLatencyAudioEngine _audio;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly bool[] _keyDownState = new bool[256];
        private readonly long[] _keyDownTime = new long[256];
        private readonly long[] _lastHoldTime = new long[256];

        private IntPtr _keyboardHook = IntPtr.Zero;
        private IntPtr _mouseHook = IntPtr.Zero;

        private volatile string _lastEventText = "Sẵn sàng bắt sự kiện phím & chuột...";
        private int _eventSequence;
        private int _totalEvents;
        private int _muteToggleRequests;

        public volatile bool Muted;
        public volatile bool EnableKeyPress = true;
        public volatile KeyHoldMode KeyHold = KeyHoldMode.BackspaceOnly;
        public volatile bool EnableKeyUp = true;
        public volatile bool EnableMouseClick = true;
        public Action<int, string> OnEventRecorded;

        public IntPtr KeyboardHookHandle { get { return _keyboardHook; } }
        public IntPtr MouseHookHandle { get { return _mouseHook; } }
        public int EventSequence { get { return Thread.VolatileRead(ref _eventSequence); } }
        public int TotalEvents { get { return Thread.VolatileRead(ref _totalEvents); } }
        public string LastEventText { get { return _lastEventText; } }

        public GlobalInputHooks(LowLatencyAudioEngine audio)
        {
            _audio = audio;
            _activeInstance = this;
        }

        public bool Install()
        {
            IntPtr hModule = IntPtr.Zero;
            try
            {
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    if (curModule != null)
                    {
                        hModule = GetModuleHandle(curModule.ModuleName);
                    }
                }
            }
            catch
            {
                hModule = IntPtr.Zero;
            }

            if (hModule == IntPtr.Zero)
            {
                hModule = GetModuleHandle(null);
            }

            _keyboardHook = SetWindowsHookEx(WH_KEYBOARD_LL, _keyboardProc, hModule, 0);
            _mouseHook = SetWindowsHookEx(WH_MOUSE_LL, _mouseProc, hModule, 0);

            return _keyboardHook != IntPtr.Zero && _mouseHook != IntPtr.Zero;
        }

        public bool ConsumeMuteToggleRequest()
        {
            return Interlocked.Exchange(ref _muteToggleRequests, 0) > 0;
        }

        public void PollHeldKeys()
        {
            long now = _clock.ElapsedMilliseconds;
            KeyHoldMode mode = KeyHold;
            for (int vk = 1; vk < 256; vk++)
            {
                if (!_keyDownState[vk]) continue;

                // Release stuck key state if focus changed to an elevated window and WM_KEYUP was missed
                if (now - _keyDownTime[vk] > 150 && (GetAsyncKeyState(vk) & 0x8000) == 0)
                {
                    _keyDownState[vk] = false;
                    continue;
                }

                if (mode == KeyHoldMode.Off) continue;
                if (mode == KeyHoldMode.BackspaceOnly && vk != 0x08) continue;

                // Synthesize hold tick for modifier keys or when OS auto-repeat has not fired recently
                if (now - _keyDownTime[vk] >= 300 && now - _lastHoldTime[vk] >= 90)
                {
                    _lastHoldTime[vk] = now;
                    if (!Muted)
                    {
                        if (vk == 0x08)
                        {
                            _audio.Enqueue(SoundKind.KeyBackspace, 0x08, 0.78f);
                        }
                        else
                        {
                            _audio.Enqueue(SoundKind.KeyHold, vk, 1.0f);
                        }
                    }
                    RecordEvent("Giữ phím: " + GetKeyName(vk));
                }
            }
        }

        private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            GlobalInputHooks inst = _activeInstance;
            if (nCode >= 0 && inst != null)
            {
                int msg = wParam.ToInt32();
                int vkCode = Marshal.ReadInt32(lParam);
                if (vkCode >= 0 && vkCode < 256)
                {
                    if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                    {
                        inst.HandleKeyDown(vkCode);
                    }
                    else if (msg == WM_KEYUP || msg == WM_SYSKEYUP)
                    {
                        inst.HandleKeyUp(vkCode);
                    }
                }
            }
            IntPtr hhk = inst != null ? inst._keyboardHook : IntPtr.Zero;
            return CallNextHookEx(hhk, nCode, wParam, lParam);
        }

        private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            GlobalInputHooks inst = _activeInstance;
            if (nCode >= 0 && inst != null)
            {
                int msg = wParam.ToInt32();
                switch (msg)
                {
                    case WM_LBUTTONDOWN:
                        inst.HandleMouseClick(SoundKind.MouseLeft, "Nhấn chuột trái");
                        break;
                    case WM_LBUTTONUP:
                        inst.HandleMouseClick(SoundKind.MouseLeftUp, "Nhả chuột trái");
                        break;
                    case WM_RBUTTONDOWN:
                        inst.HandleMouseClick(SoundKind.MouseRight, "Nhấn chuột phải");
                        break;
                    case WM_RBUTTONUP:
                        inst.HandleMouseClick(SoundKind.MouseRightUp, "Nhả chuột phải");
                        break;
                    case WM_MBUTTONDOWN:
                        inst.HandleMouseClick(SoundKind.MouseMiddle, "Nhấn chuột giữa");
                        break;
                    case WM_MBUTTONUP:
                        inst.HandleMouseClick(SoundKind.MouseMiddleUp, "Nhả chuột giữa");
                        break;
                }
            }
            IntPtr hhk = inst != null ? inst._mouseHook : IntPtr.Zero;
            return CallNextHookEx(hhk, nCode, wParam, lParam);
        }

        private void HandleKeyDown(int vkCode)
        {
            long now = _clock.ElapsedMilliseconds;
            if (!_keyDownState[vkCode])
            {
                _keyDownState[vkCode] = true;
                _keyDownTime[vkCode] = now;
                _lastHoldTime[vkCode] = now;

                // Global shortcut Ctrl + Shift + M toggles Mute
                if (vkCode == 0x4D && IsCtrlPressed() && IsShiftPressed())
                {
                    Muted = !Muted;
                    Interlocked.Increment(ref _muteToggleRequests);
                    RecordEvent(Muted ? "Đã tắt âm thanh (Ctrl+Shift+M)" : "Đã bật âm thanh (Ctrl+Shift+M)");
                    return;
                }

                if (EnableKeyPress && !Muted)
                {
                    _audio.Enqueue(GetPressSoundKind(vkCode), vkCode);
                }
                RecordEvent("Gõ phím: " + GetKeyName(vkCode));
            }
            else
            {
                KeyHoldMode mode = KeyHold;
                if (mode == KeyHoldMode.Off) return;
                if (mode == KeyHoldMode.BackspaceOnly && vkCode != 0x08) return;

                int intervalMs = (vkCode == 0x08) ? 55 : 45;
                if (now - _lastHoldTime[vkCode] >= intervalMs)
                {
                    _lastHoldTime[vkCode] = now;
                    if (!Muted)
                    {
                        if (vkCode == 0x08)
                        {
                            _audio.Enqueue(SoundKind.KeyBackspace, 0x08, 0.78f);
                        }
                        else
                        {
                            _audio.Enqueue(SoundKind.KeyHold, vkCode, 1.0f);
                        }
                    }
                    RecordEvent("Giữ phím: " + GetKeyName(vkCode));
                }
            }
        }

        private void HandleKeyUp(int vkCode)
        {
            _keyDownState[vkCode] = false;
            if (EnableKeyUp && !Muted)
            {
                _audio.Enqueue(GetReleaseSoundKind(vkCode), vkCode);
                RecordEvent("Nhả phím: " + GetKeyName(vkCode));
            }
        }

        private static SoundKind GetPressSoundKind(int vkCode)
        {
            if (vkCode == 0x20) return SoundKind.KeySpace;
            if (vkCode == 0x08) return SoundKind.KeyBackspace;
            if (IsSpecialKey(vkCode)) return SoundKind.KeySpecial;
            return SoundKind.KeyDown;
        }

        private static SoundKind GetReleaseSoundKind(int vkCode)
        {
            if (vkCode == 0x20) return SoundKind.KeySpaceUp;
            if (vkCode == 0x08) return SoundKind.KeyBackspaceUp;
            if (IsSpecialKey(vkCode)) return SoundKind.KeySpecialUp;
            return SoundKind.KeyUp;
        }

        private void HandleMouseClick(SoundKind kind, string label)
        {
            if (EnableMouseClick && !Muted)
            {
                _audio.Enqueue(kind, (int)kind, 1.0f);
            }
            RecordEvent(label);
        }

        private bool IsCtrlPressed()
        {
            return _keyDownState[0x11] || _keyDownState[0xA2] || _keyDownState[0xA3] ||
                   (GetAsyncKeyState(0x11) & 0x8000) != 0;
        }

        private bool IsShiftPressed()
        {
            return _keyDownState[0x10] || _keyDownState[0xA0] || _keyDownState[0xA1] ||
                   (GetAsyncKeyState(0x10) & 0x8000) != 0;
        }

        private void RecordEvent(string text)
        {
            _lastEventText = text;
            int total = Interlocked.Increment(ref _totalEvents);
            Interlocked.Increment(ref _eventSequence);
            Action<int, string> handler = OnEventRecorded;
            if (handler != null)
            {
                try
                {
                    handler(total, text);
                }
                catch
                {
                }
            }
        }

        private static bool IsSpecialKey(int vkCode)
        {
            return vkCode == 0x20 || vkCode == 0x0D || vkCode == 0x08 || vkCode == 0x09 ||
                   vkCode == 0x14 || vkCode == 0x10 || vkCode == 0xA0 || vkCode == 0xA1 ||
                   vkCode == 0x11 || vkCode == 0xA2 || vkCode == 0xA3 ||
                   vkCode == 0x12 || vkCode == 0xA4 || vkCode == 0xA5;
        }

        private static string GetKeyName(int vkCode)
        {
            switch (vkCode)
            {
                case 0x08: return "BACKSPACE";
                case 0x09: return "TAB";
                case 0x0D: return "ENTER";
                case 0x10:
                case 0xA0: return "LSHIFT";
                case 0xA1: return "RSHIFT";
                case 0x11:
                case 0xA2: return "LCTRL";
                case 0xA3: return "RCTRL";
                case 0x12:
                case 0xA4: return "LALT";
                case 0xA5: return "RALT";
                case 0x14: return "CAPSLOCK";
                case 0x1B: return "ESC";
                case 0x20: return "SPACE";
                case 0x21: return "PAGEUP";
                case 0x22: return "PAGEDOWN";
                case 0x23: return "END";
                case 0x24: return "HOME";
                case 0x25: return "LEFT";
                case 0x26: return "UP";
                case 0x27: return "RIGHT";
                case 0x28: return "DOWN";
                case 0x2E: return "DELETE";
                case 0x5B: return "LWIN";
                case 0x5C: return "RWIN";
                default:
                    Keys key = (Keys)vkCode;
                    return key.ToString().ToUpperInvariant();
            }
        }

        public void Uninstall()
        {
            if (_keyboardHook != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_keyboardHook);
                _keyboardHook = IntPtr.Zero;
            }
            if (_mouseHook != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_mouseHook);
                _mouseHook = IntPtr.Zero;
            }
            if (_activeInstance == this)
            {
                _activeInstance = null;
            }
        }

        public void Dispose()
        {
            Uninstall();
        }
    }

    internal static class AppSettings
    {
        private const string RunRegPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "KeyboardSound";

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegPath, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(RunValueName);
                    return val != null && !string.IsNullOrEmpty(val.ToString());
                }
            }
            catch
            {
                return false;
            }
        }

        public static void SetAutoStart(bool enabled, string exePath)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunRegPath, true))
            {
                if (key == null) return;
                if (enabled)
                {
                    key.SetValue(RunValueName, "\"" + exePath + "\" --minimized");
                }
                else
                {
                    if (key.GetValue(RunValueName) != null)
                    {
                        key.DeleteValue(RunValueName, false);
                    }
                }
            }
        }

        public static void Load(string configPath, GlobalInputHooks hooks, LowLatencyAudioEngine audio)
        {
            if (!File.Exists(configPath)) return;
            try
            {
                SoundProfile profile = SoundProfile.Rainy75;
                MouseProfile mouseProfile = MouseProfile.Default;

                string[] lines = File.ReadAllLines(configPath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    int sep = lines[i].IndexOf('=');
                    if (sep <= 0) continue;
                    string k = lines[i].Substring(0, sep).Trim();
                    if (i == 0 && k.Length > 0 && k[0] == '\uFEFF')
                    {
                        k = k.Substring(1).Trim();
                    }
                    string v = lines[i].Substring(sep + 1).Trim();

                    if (k == "KeyPress") hooks.EnableKeyPress = ParseBool(v, hooks.EnableKeyPress);
                    else if (k == "KeyHold")
                    {
                        KeyHoldMode mode;
                        if (SoundFiles.TryParseKeyHoldConfig(v, out mode))
                        {
                            hooks.KeyHold = mode;
                        }
                    }
                    else if (k == "KeyUp") hooks.EnableKeyUp = ParseBool(v, hooks.EnableKeyUp);
                    else if (k == "MouseClick") hooks.EnableMouseClick = ParseBool(v, hooks.EnableMouseClick);
                    else if (k == "Muted") hooks.Muted = ParseBool(v, hooks.Muted);
                    else if (k == "Volume")
                    {
                        int vol;
                        if (int.TryParse(v, out vol))
                        {
                            if (vol < 0) vol = 0;
                            if (vol > SoundFiles.MaxVolumePercent) vol = SoundFiles.MaxVolumePercent;
                            audio.Volume = vol / 100.0f;
                        }
                    }
                    else if (k == "Profile")
                    {
                        SoundProfile parsedProfile;
                        if (SoundFiles.TryParseProfile(v, out parsedProfile))
                        {
                            profile = parsedProfile;
                        }
                    }
                    else if (k == "MouseProfile")
                    {
                        MouseProfile parsedMouse;
                        if (SoundFiles.TryParseMouseProfile(v, out parsedMouse))
                        {
                            mouseProfile = parsedMouse;
                        }
                    }
                }

                audio.SetProfiles(profile, mouseProfile);
            }
            catch
            {
                // Ignore corrupt config and keep defaults
            }
        }

        public static void Save(string configPath, GlobalInputHooks hooks, LowLatencyAudioEngine audio)
        {
            try
            {
                int volPct = (int)Math.Round(audio.Volume * 100.0f);
                if (volPct < 0) volPct = 0;
                if (volPct > SoundFiles.MaxVolumePercent) volPct = SoundFiles.MaxVolumePercent;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("KeyPress=" + (hooks.EnableKeyPress ? "1" : "0"));
                sb.AppendLine("KeyHold=" + SoundFiles.GetKeyHoldSlug(hooks.KeyHold));
                sb.AppendLine("KeyUp=" + (hooks.EnableKeyUp ? "1" : "0"));
                sb.AppendLine("MouseClick=" + (hooks.EnableMouseClick ? "1" : "0"));
                sb.AppendLine("Muted=" + (hooks.Muted ? "1" : "0"));
                sb.AppendLine("Volume=" + volPct);
                sb.AppendLine("Profile=" + SoundFiles.GetProfileSlug(audio.CurrentProfile));
                sb.AppendLine("MouseProfile=" + SoundFiles.GetMouseProfileSlug(audio.CurrentMouseProfile));
                string parent = Path.GetDirectoryName(configPath);
                if (!string.IsNullOrEmpty(parent) && !Directory.Exists(parent))
                {
                    Directory.CreateDirectory(parent);
                }
                string tmpPath = configPath + ".tmp";
                File.WriteAllText(tmpPath, sb.ToString(), new UTF8Encoding(false));
                try
                {
                    if (File.Exists(configPath))
                    {
                        File.Replace(tmpPath, configPath, null);
                    }
                    else
                    {
                        File.Move(tmpPath, configPath);
                    }
                }
                catch
                {
                    File.Copy(tmpPath, configPath, true);
                    try { File.Delete(tmpPath); } catch { }
                }
            }
            catch
            {
                // Ignore settings write failures in read-only locations
            }
        }

        private static bool ParseBool(string value, bool defaultVal)
        {
            if (value == null) return defaultVal;
            string lower = value.Trim().ToLowerInvariant();
            if (lower == "1" || lower == "true" || lower == "on" || lower == "yes") return true;
            if (lower == "0" || lower == "false" || lower == "off" || lower == "no") return false;
            return defaultVal;
        }
    }

    internal static class WindowsIpcProtocol
    {
        public const string PipeName = "KeyboardSound_IPC_v1";

        public static string ReadLineUtf8(Stream stream, int maxBytes)
        {
            List<byte> bytes = new List<byte>();
            while (bytes.Count < maxBytes)
            {
                int b = stream.ReadByte();
                if (b < 0)
                {
                    if (bytes.Count == 0) return null;
                    break;
                }
                if (b == '\n')
                {
                    break;
                }
                if (b != '\r')
                {
                    bytes.Add((byte)b);
                }
            }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }

        public static bool WriteUtf8(Stream stream, string text)
        {
            try
            {
                byte[] data = new UTF8Encoding(false).GetBytes(text);
                stream.Write(data, 0, data.Length);
                stream.Flush();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    internal sealed class WindowsIpcServer : IDisposable
    {
        private readonly Func<string, string> _commandHandler;
        private readonly ManualResetEvent _stopEvent = new ManualResetEvent(false);
        private readonly object _subLock = new object();
        private readonly List<NamedPipeServerStream> _subscribers = new List<NamedPipeServerStream>();
        private Thread _acceptThread;
        private volatile bool _running;

        public WindowsIpcServer(Func<string, string> commandHandler)
        {
            _commandHandler = commandHandler;
        }

        public void Start()
        {
            if (_running) return;
            _running = true;
            _stopEvent.Reset();
            _acceptThread = new Thread(AcceptLoop);
            _acceptThread.IsBackground = true;
            _acceptThread.Name = "KeyboardSoundIpcAccept";
            _acceptThread.Start();
        }

        private void AcceptLoop()
        {
            WaitHandle[] waitHandles = new WaitHandle[2];
            waitHandles[1] = _stopEvent;

            while (_running)
            {
                NamedPipeServerStream pipe = null;
                try
                {
                    pipe = new NamedPipeServerStream(
                        WindowsIpcProtocol.PipeName,
                        PipeDirection.InOut,
                        NamedPipeServerStream.MaxAllowedServerInstances,
                        PipeTransmissionMode.Byte,
                        PipeOptions.Asynchronous);

                    IAsyncResult ar = pipe.BeginWaitForConnection(null, null);
                    waitHandles[0] = ar.AsyncWaitHandle;
                    int signaled = WaitHandle.WaitAny(waitHandles);
                    if (signaled == 1 || !_running)
                    {
                        SafeDisposePipe(pipe);
                        pipe = null;
                        break;
                    }

                    pipe.EndWaitForConnection(ar);
                    NamedPipeServerStream connected = pipe;
                    pipe = null;
                    ThreadPool.QueueUserWorkItem(delegate { HandleClient(connected); });
                }
                catch
                {
                    if (pipe != null)
                    {
                        SafeDisposePipe(pipe);
                    }
                    if (!_running) break;
                    Thread.Sleep(50);
                }
            }
        }

        private void HandleClient(NamedPipeServerStream pipe)
        {
            bool isSubscriber = false;
            try
            {
                string line = WindowsIpcProtocol.ReadLineUtf8(pipe, 8192);
                if (line == null)
                {
                    return;
                }

                if (line == "SUBSCRIBE")
                {
                    lock (_subLock)
                    {
                        if (!WindowsIpcProtocol.WriteUtf8(pipe, "OK Subscribed\n"))
                        {
                            return;
                        }
                        _subscribers.Add(pipe);
                        isSubscriber = true;
                    }

                    while (_running && pipe.IsConnected)
                    {
                        if (_stopEvent.WaitOne(500))
                        {
                            break;
                        }
                    }
                    return;
                }

                string resp = _commandHandler != null ? _commandHandler(line) : "ERR No handler";
                if (resp == null) resp = "";
                if (!resp.EndsWith("\n"))
                {
                    resp = resp + "\n";
                }
                WindowsIpcProtocol.WriteUtf8(pipe, resp);
                try { pipe.WaitForPipeDrain(); } catch { }
            }
            catch
            {
                // Client disconnected
            }
            finally
            {
                if (isSubscriber)
                {
                    lock (_subLock)
                    {
                        _subscribers.Remove(pipe);
                    }
                }
                SafeDisposePipe(pipe);
            }
        }

        public void BroadcastEvent(int totalEvents, string text)
        {
            if (!_running) return;
            string msg = "EVENT " + totalEvents + " " + text + "\n";
            byte[] payload = new UTF8Encoding(false).GetBytes(msg);

            lock (_subLock)
            {
                if (_subscribers.Count == 0) return;
                for (int i = _subscribers.Count - 1; i >= 0; i--)
                {
                    NamedPipeServerStream sub = _subscribers[i];
                    try
                    {
                        if (sub == null || !sub.IsConnected)
                        {
                            _subscribers.RemoveAt(i);
                            SafeDisposePipe(sub);
                            continue;
                        }
                        sub.Write(payload, 0, payload.Length);
                        sub.Flush();
                    }
                    catch
                    {
                        _subscribers.RemoveAt(i);
                        SafeDisposePipe(sub);
                    }
                }
            }
        }

        private static void SafeDisposePipe(NamedPipeServerStream pipe)
        {
            if (pipe == null) return;
            try { pipe.Close(); } catch { }
            try { pipe.Dispose(); } catch { }
        }

        public void Dispose()
        {
            _running = false;
            _stopEvent.Set();

            lock (_subLock)
            {
                for (int i = 0; i < _subscribers.Count; i++)
                {
                    SafeDisposePipe(_subscribers[i]);
                }
                _subscribers.Clear();
            }

            if (_acceptThread != null && _acceptThread.IsAlive)
            {
                _acceptThread.Join(500);
            }
            _stopEvent.Close();
        }
    }

    internal static class WindowsIpcClient
    {
        public static bool SendCommand(string command, out string response, out string error)
        {
            response = "";
            error = null;
            string wire = command == null ? "" : command;
            if (wire.Length == 0 || !wire.EndsWith("\n"))
            {
                wire = wire + "\n";
            }

            try
            {
                using (NamedPipeClientStream client = new NamedPipeClientStream(".", WindowsIpcProtocol.PipeName, PipeDirection.InOut))
                {
                    client.Connect(1500);
                    if (!WindowsIpcProtocol.WriteUtf8(client, wire))
                    {
                        error = "Failed writing IPC command";
                        return false;
                    }

                    byte[] buf = new byte[1024];
                    using (MemoryStream ms = new MemoryStream())
                    {
                        int n;
                        while ((n = client.Read(buf, 0, buf.Length)) > 0)
                        {
                            ms.Write(buf, 0, n);
                        }
                        response = Encoding.UTF8.GetString(ms.ToArray());
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = "Cannot connect to running KeyboardSound instance: " + ex.Message;
                return false;
            }
        }

        public static int StreamMonitor()
        {
            try
            {
                using (NamedPipeClientStream client = new NamedPipeClientStream(".", WindowsIpcProtocol.PipeName, PipeDirection.InOut))
                {
                    client.Connect(1500);
                    if (!WindowsIpcProtocol.WriteUtf8(client, "SUBSCRIBE\n"))
                    {
                        Console.Error.WriteLine("Failed subscribing to KeyboardSound monitor");
                        return 1;
                    }

                    bool firstAck = true;
                    while (true)
                    {
                        string line = WindowsIpcProtocol.ReadLineUtf8(client, 8192);
                        if (line == null) break;
                        if (firstAck && line == "OK Subscribed")
                        {
                            firstAck = false;
                            Console.WriteLine("Live monitor attached (Ctrl+C to exit)...");
                            continue;
                        }
                        if (line.StartsWith("EVENT "))
                        {
                            Console.WriteLine("[" + line.Substring(6) + "]");
                        }
                        else
                        {
                            Console.WriteLine(line);
                        }
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Cannot connect to running KeyboardSound instance: " + ex.Message);
                return 1;
            }
        }
    }

    internal sealed class MainForm : Form
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private const int WM_DEVICECHANGE = 0x0219;
        private const long DBT_DEVNODES_CHANGED = 0x0007;
        private const long DBT_DEVICEARRIVAL = 0x8000;
        private const long DBT_DEVICEREMOVECOMPLETE = 0x8004;

        private readonly LowLatencyAudioEngine _audio;
        private readonly GlobalInputHooks _hooks;
        private readonly string _profilesDir;
        private readonly string _mouseDir;
        private readonly string _customSoundsDir;
        private readonly string _configPath;
        private readonly string _exePath;
        private readonly bool _startMinimized;

        private NotifyIcon _trayIcon;
        private Icon _appIcon;
        private ToolStripMenuItem _trayMuteItem;
        private ToolStripMenuItem _trayAutoStartItem;
        private ToolStripMenuItem _trayVolumeMenu;
        private ToolStripMenuItem[] _trayProfileItems;
        private ToolStripMenuItem[] _trayMouseProfileItems;
        private ToolStripMenuItem[] _trayVolumePresetItems;
        private ToolStripMenuItem _trayKeyPressItem;
        private ToolStripMenuItem _trayKeyUpItem;
        private ToolStripMenuItem _trayMouseClickItem;
        private ToolStripMenuItem[] _trayKeyHoldItems;

        private static readonly int[] VolumePresets = new int[] { 200, 150, 125, 100, 75, 50, 25 };

        private Label _statusBadgeLabel;
        private Label _liveEventLabel;
        private Label _eventCountLabel;
        private Button _muteButton;
        private CheckBox _chkKeyPress;
        private CheckBox _chkKeyUp;
        private CheckBox _chkMouseClick;
        private ComboBox _cmbKeyHold;
        private ComboBox _cmbProfile;
        private ComboBox _cmbMouseProfile;
        private TrackBar _trkVolume;
        private Label _lblVolumeValue;
        private CheckBox _chkAutoStart;

        private System.Windows.Forms.Timer _pollTimer;
        private int _lastSeenSeq = -1;
        private bool _allowClose;
        private bool _shownMinimizeTip;
        private bool _suppressUiEvents;

        public MainForm(
            LowLatencyAudioEngine audio,
            GlobalInputHooks hooks,
            string profilesDir,
            string mouseDir,
            string customSoundsDir,
            string configPath,
            string exePath,
            bool startMinimized)
        {
            _audio = audio;
            _hooks = hooks;
            _profilesDir = profilesDir;
            _mouseDir = mouseDir;
            _customSoundsDir = customSoundsDir;
            _configPath = configPath;
            _exePath = exePath;
            _startMinimized = startMinimized;

            InitializeUi();
            InitializeTray();
            SyncUiFromState();

            _pollTimer = new System.Windows.Forms.Timer();
            _pollTimer.Interval = 50;
            _pollTimer.Tick += OnPollTimerTick;
            _pollTimer.Start();

            if (!_audio.IsAudioDeviceAvailable)
            {
                _liveEventLabel.Text = "Cảnh báo: Không mở được thiết bị âm thanh (" + _audio.InitErrorMessage + ")";
                _liveEventLabel.ForeColor = Color.FromArgb(245, 158, 11);
            }
        }

        private void InitializeUi()
        {
            Text = "Keyboard & Mouse Sound - Độ trễ thấp";
            ClientSize = new Size(460, 558);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(24, 26, 32);
            ForeColor = Color.FromArgb(238, 241, 246);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            _appIcon = CreateAppIcon();
            Icon = _appIcon;

            Panel headerPanel = new Panel();
            headerPanel.Location = new Point(16, 16);
            headerPanel.Size = new Size(428, 76);
            headerPanel.BackColor = Color.FromArgb(34, 38, 48);
            Controls.Add(headerPanel);

            Label titleLabel = new Label();
            titleLabel.Text = "Keyboard & Mouse Sound";
            titleLabel.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(14, 12);
            titleLabel.AutoSize = true;
            headerPanel.Controls.Add(titleLabel);

            _statusBadgeLabel = new Label();
            _statusBadgeLabel.Text = "Đang hoạt động";
            _statusBadgeLabel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _statusBadgeLabel.ForeColor = Color.FromArgb(74, 222, 128);
            _statusBadgeLabel.Location = new Point(15, 42);
            _statusBadgeLabel.AutoSize = true;
            headerPanel.Controls.Add(_statusBadgeLabel);

            _muteButton = new Button();
            _muteButton.Size = new Size(146, 38);
            _muteButton.Location = new Point(268, 19);
            _muteButton.FlatStyle = FlatStyle.Flat;
            _muteButton.FlatAppearance.BorderSize = 0;
            _muteButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _muteButton.Cursor = Cursors.Hand;
            _muteButton.Click += delegate
            {
                _hooks.Muted = !_hooks.Muted;
                SyncUiFromState();
                SaveSettings();
            };
            headerPanel.Controls.Add(_muteButton);

            Panel livePanel = new Panel();
            livePanel.Location = new Point(16, 104);
            livePanel.Size = new Size(428, 66);
            livePanel.BackColor = Color.FromArgb(30, 34, 43);
            Controls.Add(livePanel);

            Label liveTitle = new Label();
            liveTitle.Text = "SỰ KIỆN TRỰC TIẾP (LIVE MONITOR)";
            liveTitle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            liveTitle.ForeColor = Color.FromArgb(148, 163, 184);
            liveTitle.Location = new Point(14, 10);
            liveTitle.AutoSize = true;
            livePanel.Controls.Add(liveTitle);

            _eventCountLabel = new Label();
            _eventCountLabel.Text = "0 sự kiện";
            _eventCountLabel.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            _eventCountLabel.ForeColor = Color.FromArgb(148, 163, 184);
            _eventCountLabel.Location = new Point(310, 10);
            _eventCountLabel.Size = new Size(104, 18);
            _eventCountLabel.TextAlign = ContentAlignment.TopRight;
            livePanel.Controls.Add(_eventCountLabel);

            _liveEventLabel = new Label();
            _liveEventLabel.Text = "Sẵn sàng bắt sự kiện phím & chuột...";
            _liveEventLabel.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            _liveEventLabel.ForeColor = Color.FromArgb(96, 165, 250);
            _liveEventLabel.Location = new Point(14, 32);
            _liveEventLabel.Size = new Size(400, 24);
            livePanel.Controls.Add(_liveEventLabel);

            GroupBox grpEvents = new GroupBox();
            grpEvents.Text = " Sự kiện phát âm thanh ";
            grpEvents.ForeColor = Color.FromArgb(203, 213, 225);
            grpEvents.Location = new Point(16, 182);
            grpEvents.Size = new Size(428, 128);
            Controls.Add(grpEvents);

            _chkKeyPress = CreateCheckBox("Gõ phím (Key Press)", 18, 26);
            _chkKeyUp = CreateCheckBox("Nhả phím (Key Up)", 220, 26);
            _chkMouseClick = CreateCheckBox("Click chuột (Trái/Phải/Giữa)", 18, 58);

            _chkKeyPress.CheckedChanged += OnOptionChanged;
            _chkKeyUp.CheckedChanged += OnOptionChanged;
            _chkMouseClick.CheckedChanged += OnOptionChanged;

            grpEvents.Controls.Add(_chkKeyPress);
            grpEvents.Controls.Add(_chkKeyUp);
            grpEvents.Controls.Add(_chkMouseClick);

            Label lblKeyHold = new Label();
            lblKeyHold.Text = "Giữ phím (Key Hold):";
            lblKeyHold.Location = new Point(18, 92);
            lblKeyHold.AutoSize = true;
            grpEvents.Controls.Add(lblKeyHold);

            _cmbKeyHold = new ComboBox();
            _cmbKeyHold.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbKeyHold.Location = new Point(162, 88);
            _cmbKeyHold.Size = new Size(248, 26);
            _cmbKeyHold.BackColor = Color.FromArgb(40, 44, 56);
            _cmbKeyHold.ForeColor = Color.White;
            _cmbKeyHold.Items.AddRange(new object[]
            {
                "Tắt (Off)",
                "Chỉ Backspace (Mặc định)",
                "Tất cả phím (All)"
            });
            _cmbKeyHold.SelectedIndexChanged += OnKeyHoldChanged;
            grpEvents.Controls.Add(_cmbKeyHold);

            GroupBox grpAudio = new GroupBox();
            grpAudio.Text = " Bộ âm thanh & Âm lượng ";
            grpAudio.ForeColor = Color.FromArgb(203, 213, 225);
            grpAudio.Location = new Point(16, 320);
            grpAudio.Size = new Size(428, 146);
            Controls.Add(grpAudio);

            Label lblProfile = new Label();
            lblProfile.Text = "Tiếng bàn phím:";
            lblProfile.Location = new Point(16, 28);
            lblProfile.AutoSize = true;
            grpAudio.Controls.Add(lblProfile);

            _cmbProfile = new ComboBox();
            _cmbProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbProfile.Location = new Point(124, 25);
            _cmbProfile.Size = new Size(220, 26);
            _cmbProfile.BackColor = Color.FromArgb(40, 44, 56);
            _cmbProfile.ForeColor = Color.White;
            for (int i = 0; i < SoundFiles.ProfileCount; i++)
            {
                _cmbProfile.Items.Add(SoundFiles.GetProfileDisplayName((SoundProfile)i));
            }
            _cmbProfile.SelectedIndexChanged += OnProfileChanged;
            grpAudio.Controls.Add(_cmbProfile);

            Button btnPreview = new Button();
            btnPreview.Text = "Nghe thử";
            btnPreview.Location = new Point(350, 24);
            btnPreview.Size = new Size(64, 27);
            btnPreview.FlatStyle = FlatStyle.Flat;
            btnPreview.FlatAppearance.BorderColor = Color.FromArgb(96, 165, 250);
            btnPreview.BackColor = Color.FromArgb(37, 99, 235);
            btnPreview.ForeColor = Color.White;
            btnPreview.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnPreview.Cursor = Cursors.Hand;
            btnPreview.Click += delegate { PlayPreviewSequence(); };
            grpAudio.Controls.Add(btnPreview);

            Label lblMouseProfile = new Label();
            lblMouseProfile.Text = "Tiếng chuột:";
            lblMouseProfile.Location = new Point(16, 64);
            lblMouseProfile.AutoSize = true;
            grpAudio.Controls.Add(lblMouseProfile);

            _cmbMouseProfile = new ComboBox();
            _cmbMouseProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMouseProfile.Location = new Point(124, 61);
            _cmbMouseProfile.Size = new Size(220, 26);
            _cmbMouseProfile.BackColor = Color.FromArgb(40, 44, 56);
            _cmbMouseProfile.ForeColor = Color.White;
            for (int i = 0; i < SoundFiles.MouseProfileCount; i++)
            {
                _cmbMouseProfile.Items.Add(SoundFiles.GetMouseProfileDisplayName((MouseProfile)i));
            }
            _cmbMouseProfile.SelectedIndexChanged += OnMouseProfileChanged;
            grpAudio.Controls.Add(_cmbMouseProfile);

            Button btnPreviewMouse = new Button();
            btnPreviewMouse.Text = "Thử chuột";
            btnPreviewMouse.Location = new Point(350, 60);
            btnPreviewMouse.Size = new Size(64, 27);
            btnPreviewMouse.FlatStyle = FlatStyle.Flat;
            btnPreviewMouse.FlatAppearance.BorderColor = Color.FromArgb(96, 165, 250);
            btnPreviewMouse.BackColor = Color.FromArgb(37, 99, 235);
            btnPreviewMouse.ForeColor = Color.White;
            btnPreviewMouse.Font = new Font("Segoe UI", 8.0f, FontStyle.Bold);
            btnPreviewMouse.Cursor = Cursors.Hand;
            btnPreviewMouse.Click += delegate { PlayMousePreviewSequence(); };
            grpAudio.Controls.Add(btnPreviewMouse);

            Label lblVol = new Label();
            lblVol.Text = "Âm lượng:";
            lblVol.Location = new Point(16, 104);
            lblVol.AutoSize = true;
            grpAudio.Controls.Add(lblVol);

            _trkVolume = new TrackBar();
            _trkVolume.Minimum = 0;
            _trkVolume.Maximum = SoundFiles.MaxVolumePercent;
            _trkVolume.TickFrequency = 25;
            _trkVolume.LargeChange = 10;
            _trkVolume.SmallChange = 5;
            _trkVolume.Location = new Point(124, 96);
            _trkVolume.Size = new Size(234, 38);
            _trkVolume.Scroll += OnVolumeScrolled;
            grpAudio.Controls.Add(_trkVolume);

            _lblVolumeValue = new Label();
            _lblVolumeValue.Text = "100%";
            _lblVolumeValue.Location = new Point(362, 104);
            _lblVolumeValue.Size = new Size(52, 20);
            _lblVolumeValue.TextAlign = ContentAlignment.MiddleRight;
            _lblVolumeValue.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grpAudio.Controls.Add(_lblVolumeValue);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = "Khởi động cùng Windows";
            _chkAutoStart.Location = new Point(20, 478);
            _chkAutoStart.AutoSize = true;
            _chkAutoStart.ForeColor = Color.FromArgb(226, 232, 240);
            _chkAutoStart.CheckedChanged += OnAutoStartChanged;
            Controls.Add(_chkAutoStart);

            Label hotkeyHint = new Label();
            hotkeyHint.Text = "Phím tắt: Ctrl + Shift + M";
            hotkeyHint.Location = new Point(272, 480);
            hotkeyHint.Size = new Size(170, 20);
            hotkeyHint.TextAlign = ContentAlignment.MiddleRight;
            hotkeyHint.ForeColor = Color.FromArgb(148, 163, 184);
            hotkeyHint.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            Controls.Add(hotkeyHint);

            Button btnOpenSounds = CreateActionButton("Mở thư mục sounds/", 16, 510, 146);
            btnOpenSounds.Click += delegate
            {
                SoundSynthesizer.EnsureDefaultWavFiles(_customSoundsDir);
                Process.Start("explorer.exe", _customSoundsDir);
            };
            Controls.Add(btnOpenSounds);

            Button btnReloadWav = CreateActionButton("Nạp lại file WAV", 170, 510, 130);
            btnReloadWav.Click += delegate
            {
                string warning = _audio.ReloadCustomWavs();
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted)
                {
                    _audio.Enqueue(SoundKind.KeyDown, 65);
                }
                if (warning != null)
                {
                    MessageBox.Show("Một số file WAV không đọc được và đã dùng âm mặc định:\n" + warning,
                        "Keyboard & Mouse Sound", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            Controls.Add(btnReloadWav);

            Button btnHideTray = CreateActionButton("Thu xuống khay", 308, 510, 136);
            btnHideTray.Click += delegate { HideToTray(); };
            Controls.Add(btnHideTray);
        }

        private CheckBox CreateCheckBox(string text, int x, int y)
        {
            CheckBox chk = new CheckBox();
            chk.Text = text;
            chk.Location = new Point(x, y);
            chk.AutoSize = true;
            chk.ForeColor = Color.FromArgb(238, 241, 246);
            return chk;
        }

        private Button CreateActionButton(string text, int x, int y, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 32);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btn.BackColor = Color.FromArgb(40, 44, 56);
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void InitializeTray()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem openItem = new ToolStripMenuItem("Mở bảng điều khiển");
            openItem.Font = new Font(openItem.Font, FontStyle.Bold);
            openItem.Click += delegate { ShowFromTray(); };
            menu.Items.Add(openItem);

            _trayMuteItem = new ToolStripMenuItem("Tạm tắt âm thanh (Ctrl+Shift+M)");
            _trayMuteItem.Click += delegate
            {
                _hooks.Muted = !_hooks.Muted;
                SyncUiFromState();
                SaveSettings();
            };
            menu.Items.Add(_trayMuteItem);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem profileMenu = new ToolStripMenuItem("Tiếng bàn phím");
            _trayProfileItems = new ToolStripMenuItem[SoundFiles.ProfileCount];
            for (int i = 0; i < SoundFiles.ProfileCount; i++)
            {
                int idx = i;
                ToolStripMenuItem pItem = new ToolStripMenuItem(SoundFiles.GetProfileShortName((SoundProfile)idx));
                pItem.Click += delegate
                {
                    _audio.SetProfile((SoundProfile)idx);
                    SyncUiFromState();
                    SaveSettings();
                    if (!_hooks.Muted)
                    {
                        _audio.Enqueue(SoundKind.KeyDown, 65);
                    }
                };
                _trayProfileItems[i] = pItem;
                profileMenu.DropDownItems.Add(pItem);
            }
            menu.Items.Add(profileMenu);

            ToolStripMenuItem mouseProfileMenu = new ToolStripMenuItem("Tiếng chuột");
            _trayMouseProfileItems = new ToolStripMenuItem[SoundFiles.MouseProfileCount];
            for (int i = 0; i < SoundFiles.MouseProfileCount; i++)
            {
                int idx = i;
                ToolStripMenuItem mItem = new ToolStripMenuItem(SoundFiles.GetMouseProfileShortName((MouseProfile)idx));
                mItem.Click += delegate
                {
                    _audio.SetMouseProfile((MouseProfile)idx);
                    SyncUiFromState();
                    SaveSettings();
                    if (!_hooks.Muted)
                    {
                        _audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                    }
                };
                _trayMouseProfileItems[i] = mItem;
                mouseProfileMenu.DropDownItems.Add(mItem);
            }
            menu.Items.Add(mouseProfileMenu);

            _trayVolumeMenu = new ToolStripMenuItem("Âm lượng (100%)");
            ToolStripMenuItem volUpItem = new ToolStripMenuItem("+ Tăng 10%");
            volUpItem.Click += delegate { AdjustVolume(10); };
            _trayVolumeMenu.DropDownItems.Add(volUpItem);

            ToolStripMenuItem volDownItem = new ToolStripMenuItem("- Giảm 10%");
            volDownItem.Click += delegate { AdjustVolume(-10); };
            _trayVolumeMenu.DropDownItems.Add(volDownItem);

            _trayVolumeMenu.DropDownItems.Add(new ToolStripSeparator());

            _trayVolumePresetItems = new ToolStripMenuItem[VolumePresets.Length];
            for (int i = 0; i < VolumePresets.Length; i++)
            {
                int pct = VolumePresets[i];
                ToolStripMenuItem vItem = new ToolStripMenuItem(pct + "%");
                vItem.Click += delegate { SetVolumePercent(pct, true); };
                _trayVolumePresetItems[i] = vItem;
                _trayVolumeMenu.DropDownItems.Add(vItem);
            }
            menu.Items.Add(_trayVolumeMenu);

            ToolStripMenuItem eventsMenu = new ToolStripMenuItem("Sự kiện âm thanh");
            _trayKeyPressItem = new ToolStripMenuItem("Gõ phím (Press)");
            _trayKeyPressItem.Click += delegate
            {
                _hooks.EnableKeyPress = !_hooks.EnableKeyPress;
                SyncUiFromState();
                SaveSettings();
            };
            eventsMenu.DropDownItems.Add(_trayKeyPressItem);

            _trayKeyUpItem = new ToolStripMenuItem("Nhả phím (Up)");
            _trayKeyUpItem.Click += delegate
            {
                _hooks.EnableKeyUp = !_hooks.EnableKeyUp;
                SyncUiFromState();
                SaveSettings();
            };
            eventsMenu.DropDownItems.Add(_trayKeyUpItem);

            _trayMouseClickItem = new ToolStripMenuItem("Click chuột");
            _trayMouseClickItem.Click += delegate
            {
                _hooks.EnableMouseClick = !_hooks.EnableMouseClick;
                SyncUiFromState();
                SaveSettings();
            };
            eventsMenu.DropDownItems.Add(_trayMouseClickItem);

            eventsMenu.DropDownItems.Add(new ToolStripSeparator());

            string[] holdLabels = new string[]
            {
                "Giữ phím: Tắt",
                "Giữ phím: Backspace",
                "Giữ phím: Tất cả"
            };
            _trayKeyHoldItems = new ToolStripMenuItem[holdLabels.Length];
            for (int i = 0; i < holdLabels.Length; i++)
            {
                int modeIdx = i;
                ToolStripMenuItem hItem = new ToolStripMenuItem(holdLabels[i]);
                hItem.Click += delegate
                {
                    _hooks.KeyHold = (KeyHoldMode)modeIdx;
                    SyncUiFromState();
                    SaveSettings();
                };
                _trayKeyHoldItems[i] = hItem;
                eventsMenu.DropDownItems.Add(hItem);
            }
            menu.Items.Add(eventsMenu);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem previewItem = new ToolStripMenuItem("Nghe thử");
            previewItem.Click += delegate { PlayPreviewSequence(); };
            menu.Items.Add(previewItem);

            ToolStripMenuItem resetAudioItem = new ToolStripMenuItem("Kết nối lại âm thanh");
            resetAudioItem.Click += delegate
            {
                _audio.RequestAudioReopen();
                _liveEventLabel.Text = "Đang kết nối lại thiết bị âm thanh...";
            };
            menu.Items.Add(resetAudioItem);

            _trayAutoStartItem = new ToolStripMenuItem("Khởi động cùng Windows");
            _trayAutoStartItem.Click += delegate
            {
                bool next = !AppSettings.IsAutoStartEnabled();
                AppSettings.SetAutoStart(next, _exePath);
                SyncUiFromState();
            };
            menu.Items.Add(_trayAutoStartItem);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Thoát chương trình");
            exitItem.Click += delegate
            {
                _allowClose = true;
                Close();
            };
            menu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = _appIcon;
            SetTrayTooltip("Keyboard & Mouse Sound");
            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += delegate { ShowFromTray(); };
        }

        private void SetTrayTooltip(string text)
        {
            if (_trayIcon == null) return;
            if (text == null) text = "";
            if (text.Length > 63)
            {
                text = text.Substring(0, 60) + "...";
            }
            _trayIcon.Text = text;
        }

        private void SyncUiFromState()
        {
            _suppressUiEvents = true;
            try
            {
                _chkKeyPress.Checked = _hooks.EnableKeyPress;
                _chkKeyUp.Checked = _hooks.EnableKeyUp;
                _chkMouseClick.Checked = _hooks.EnableMouseClick;

                int holdIdx = (int)_hooks.KeyHold;
                if (holdIdx >= 0 && holdIdx < _cmbKeyHold.Items.Count)
                {
                    _cmbKeyHold.SelectedIndex = holdIdx;
                }

                int volPct = (int)Math.Round(_audio.Volume * 100.0f);
                if (volPct < 0) volPct = 0;
                if (volPct > SoundFiles.MaxVolumePercent) volPct = SoundFiles.MaxVolumePercent;
                _trkVolume.Value = volPct;
                _lblVolumeValue.Text = volPct + "%";

                int profileIdx = (int)_audio.CurrentProfile;
                if (profileIdx >= 0 && profileIdx < _cmbProfile.Items.Count)
                {
                    _cmbProfile.SelectedIndex = profileIdx;
                }

                int mouseIdx = (int)_audio.CurrentMouseProfile;
                if (mouseIdx >= 0 && mouseIdx < _cmbMouseProfile.Items.Count)
                {
                    _cmbMouseProfile.SelectedIndex = mouseIdx;
                }

                string shortSummary = SoundFiles.GetProfileShortName(_audio.CurrentProfile) +
                    " + " + SoundFiles.GetMouseProfileShortName(_audio.CurrentMouseProfile) +
                    " · " + volPct + "%";

                if (_hooks.Muted)
                {
                    _statusBadgeLabel.Text = "Đang tạm tắt (Muted)";
                    _statusBadgeLabel.ForeColor = Color.FromArgb(248, 113, 113);
                    _muteButton.Text = "Bật âm thanh";
                    _muteButton.BackColor = Color.FromArgb(34, 197, 94);
                    _muteButton.ForeColor = Color.Black;
                    SetTrayTooltip("KeyboardSound (Tắt) · " + volPct + "%");
                }
                else
                {
                    _statusBadgeLabel.Text = "Đang hoạt động (Độ trễ thấp)";
                    _statusBadgeLabel.ForeColor = Color.FromArgb(74, 222, 128);
                    _muteButton.Text = "Tạm tắt âm thanh";
                    _muteButton.BackColor = Color.FromArgb(239, 68, 68);
                    _muteButton.ForeColor = Color.White;
                    SetTrayTooltip("KS: " + shortSummary);
                }

                bool autoStart = AppSettings.IsAutoStartEnabled();
                _chkAutoStart.Checked = autoStart;

                if (_trayMuteItem != null)
                {
                    _trayMuteItem.Text = _hooks.Muted
                        ? "Bật âm thanh (Ctrl+Shift+M)"
                        : "Tạm tắt âm thanh (Ctrl+Shift+M)";
                    _trayMuteItem.Checked = _hooks.Muted;
                }
                if (_trayAutoStartItem != null) _trayAutoStartItem.Checked = autoStart;
                if (_trayVolumeMenu != null)
                {
                    _trayVolumeMenu.Text = "Âm lượng (" + volPct + "%)";
                }
                if (_trayVolumePresetItems != null)
                {
                    for (int i = 0; i < _trayVolumePresetItems.Length; i++)
                    {
                        _trayVolumePresetItems[i].Checked = (volPct == VolumePresets[i]);
                    }
                }
                if (_trayProfileItems != null)
                {
                    for (int i = 0; i < _trayProfileItems.Length; i++)
                    {
                        _trayProfileItems[i].Checked = (i == profileIdx);
                    }
                }
                if (_trayMouseProfileItems != null)
                {
                    for (int i = 0; i < _trayMouseProfileItems.Length; i++)
                    {
                        _trayMouseProfileItems[i].Checked = (i == mouseIdx);
                    }
                }
                if (_trayKeyPressItem != null) _trayKeyPressItem.Checked = _hooks.EnableKeyPress;
                if (_trayKeyUpItem != null) _trayKeyUpItem.Checked = _hooks.EnableKeyUp;
                if (_trayMouseClickItem != null) _trayMouseClickItem.Checked = _hooks.EnableMouseClick;
                if (_trayKeyHoldItems != null)
                {
                    for (int i = 0; i < _trayKeyHoldItems.Length; i++)
                    {
                        _trayKeyHoldItems[i].Checked = (i == holdIdx);
                    }
                }
            }
            finally
            {
                _suppressUiEvents = false;
            }
        }

        private void OnPollTimerTick(object sender, EventArgs e)
        {
            _hooks.PollHeldKeys();

            if (_hooks.ConsumeMuteToggleRequest())
            {
                SyncUiFromState();
                SaveSettings();
            }

            int seq = _hooks.EventSequence;
            if (seq != _lastSeenSeq)
            {
                _lastSeenSeq = seq;
                _liveEventLabel.Text = _hooks.LastEventText;
                _eventCountLabel.Text = _hooks.TotalEvents + " sự kiện";
            }
        }

        private void OnOptionChanged(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            _hooks.EnableKeyPress = _chkKeyPress.Checked;
            _hooks.EnableKeyUp = _chkKeyUp.Checked;
            _hooks.EnableMouseClick = _chkMouseClick.Checked;
            SyncUiFromState();
            SaveSettings();
        }

        private void OnKeyHoldChanged(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            int idx = _cmbKeyHold.SelectedIndex;
            if (idx >= 0 && idx <= 2)
            {
                _hooks.KeyHold = (KeyHoldMode)idx;
                SyncUiFromState();
                SaveSettings();
            }
        }

        private void OnProfileChanged(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            int idx = _cmbProfile.SelectedIndex;
            if (idx >= 0 && idx < SoundFiles.ProfileCount)
            {
                _audio.SetProfile((SoundProfile)idx);
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted)
                {
                    _audio.Enqueue(SoundKind.KeyDown, 65);
                }
            }
        }

        private void OnMouseProfileChanged(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            int idx = _cmbMouseProfile.SelectedIndex;
            if (idx >= 0 && idx < SoundFiles.MouseProfileCount)
            {
                _audio.SetMouseProfile((MouseProfile)idx);
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted)
                {
                    _audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                }
            }
        }

        private void PlayPreviewSequence()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                int[] keys = new int[] { 67, 65, 76, 32, 73, 78, 32, 67, 8, 13 };
                for (int i = 0; i < keys.Length; i++)
                {
                    int vk = keys[i];
                    SoundKind press = vk == 32 ? SoundKind.KeySpace : (vk == 8 ? SoundKind.KeyBackspace : (vk == 13 ? SoundKind.KeySpecial : SoundKind.KeyDown));
                    SoundKind rel = vk == 32 ? SoundKind.KeySpaceUp : (vk == 8 ? SoundKind.KeyBackspaceUp : (vk == 13 ? SoundKind.KeySpecialUp : SoundKind.KeyUp));
                    _audio.Enqueue(press, vk);
                    Thread.Sleep(55);
                    if (_hooks.EnableKeyUp)
                    {
                        _audio.Enqueue(rel, vk);
                    }
                    Thread.Sleep(vk == 32 ? 95 : 70);
                }
                _audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                Thread.Sleep(65);
                _audio.Enqueue(SoundKind.MouseLeftUp, (int)SoundKind.MouseLeftUp, 1.0f);
                Thread.Sleep(140);
                _audio.Enqueue(SoundKind.MouseRight, (int)SoundKind.MouseRight, 1.0f);
                Thread.Sleep(65);
                _audio.Enqueue(SoundKind.MouseRightUp, (int)SoundKind.MouseRightUp, 1.0f);
            });
        }

        private void PlayMousePreviewSequence()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                _audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                Thread.Sleep(65);
                _audio.Enqueue(SoundKind.MouseLeftUp, (int)SoundKind.MouseLeftUp, 1.0f);
                Thread.Sleep(140);
                _audio.Enqueue(SoundKind.MouseRight, (int)SoundKind.MouseRight, 1.0f);
                Thread.Sleep(65);
                _audio.Enqueue(SoundKind.MouseRightUp, (int)SoundKind.MouseRightUp, 1.0f);
            });
        }

        private void SetVolumePercent(int pct, bool playClick)
        {
            if (pct < 0) pct = 0;
            if (pct > SoundFiles.MaxVolumePercent) pct = SoundFiles.MaxVolumePercent;
            _audio.Volume = pct / 100.0f;
            SyncUiFromState();
            SaveSettings();
            if (playClick && !_hooks.Muted)
            {
                _audio.Enqueue(SoundKind.KeyDown, 65);
            }
        }

        private void AdjustVolume(int delta)
        {
            int cur = (int)Math.Round(_audio.Volume * 100.0f);
            SetVolumePercent(cur + delta, true);
        }

        private void OnVolumeScrolled(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            _audio.Volume = _trkVolume.Value / 100.0f;
            _lblVolumeValue.Text = _trkVolume.Value + "%";
            if (_trayVolumeMenu != null)
            {
                _trayVolumeMenu.Text = "Âm lượng (" + _trkVolume.Value + "%)";
            }
            if (_trayVolumePresetItems != null)
            {
                for (int i = 0; i < _trayVolumePresetItems.Length; i++)
                {
                    _trayVolumePresetItems[i].Checked = (_trkVolume.Value == VolumePresets[i]);
                }
            }
            SaveSettings();
        }

        private void OnAutoStartChanged(object sender, EventArgs e)
        {
            if (_suppressUiEvents) return;
            try
            {
                AppSettings.SetAutoStart(_chkAutoStart.Checked, _exePath);
                SyncUiFromState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật Registry khởi động cùng Windows:\n" + ex.Message,
                    "Keyboard & Mouse Sound", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SyncUiFromState();
            }
        }

        private void SaveSettings()
        {
            AppSettings.Save(_configPath, _hooks, _audio);
        }

        private void HideToTray()
        {
            Hide();
            ShowInTaskbar = false;
            if (!_shownMinimizeTip)
            {
                _shownMinimizeTip = true;
                _trayIcon.ShowBalloonTip(1800, "Keyboard & Mouse Sound",
                    "Ứng dụng đang chạy ngầm dưới khay hệ thống. Nhấn đúp biểu tượng để mở lại.", ToolTipIcon.Info);
            }
        }

        private void ShowFromTray()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        public string HandleIpcCommand(string line)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return "ERR Application is not ready";
            }
            if (InvokeRequired)
            {
                try
                {
                    return (string)Invoke(new Func<string, string>(HandleIpcCommand), new object[] { line });
                }
                catch
                {
                    return "ERR Application is shutting down";
                }
            }

            if (line == null) return "ERR Empty command";
            string trimmed = line.Trim();
            if (trimmed.Length == 0) return "ERR Empty command";

            string[] parts = trimmed.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string cmd = parts[0].ToLowerInvariant();
            string arg1 = parts.Length >= 2 ? parts[1] : "";
            string arg2 = parts.Length >= 3 ? parts[2] : "";

            if (cmd == "status")
            {
                return FormatStatus();
            }
            if (cmd == "toggle")
            {
                _hooks.Muted = !_hooks.Muted;
                SyncUiFromState();
                SaveSettings();
                return "OK Muted=" + (_hooks.Muted ? "1" : "0");
            }
            if (cmd == "mute")
            {
                _hooks.Muted = true;
                SyncUiFromState();
                SaveSettings();
                return "OK Muted=1";
            }
            if (cmd == "unmute")
            {
                _hooks.Muted = false;
                SyncUiFromState();
                SaveSettings();
                return "OK Muted=0";
            }
            if (cmd == "profile")
            {
                if (arg1.Length == 0)
                {
                    SoundProfile cur = _audio.CurrentProfile;
                    return "OK Profile=" + (int)cur + " (" + SoundFiles.GetProfileSlug(cur) + " - " + SoundFiles.GetProfileDisplayName(cur) + ")";
                }
                SoundProfile parsed;
                if (!SoundFiles.TryParseProfile(arg1, out parsed))
                {
                    return "ERR Unknown profile: " + arg1;
                }
                string warn = _audio.SetProfile(parsed);
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted) _audio.Enqueue(SoundKind.KeyDown, 65);
                string res = "OK Profile=" + (int)parsed + " (" + SoundFiles.GetProfileSlug(parsed) + " - " + SoundFiles.GetProfileDisplayName(parsed) + ")";
                if (!string.IsNullOrEmpty(warn)) res = res + " [warn: " + warn + "]";
                return res;
            }
            if (cmd == "mouse")
            {
                if (arg1.Length == 0)
                {
                    MouseProfile curM = _audio.CurrentMouseProfile;
                    return "OK MouseProfile=" + (int)curM + " (" + SoundFiles.GetMouseProfileSlug(curM) + " - " + SoundFiles.GetMouseProfileDisplayName(curM) + ")";
                }
                MouseProfile parsedM;
                if (!SoundFiles.TryParseMouseProfile(arg1, out parsedM))
                {
                    return "ERR Unknown mouse profile: " + arg1;
                }
                string warnM = _audio.SetMouseProfile(parsedM);
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted) _audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                string resM = "OK MouseProfile=" + (int)parsedM + " (" + SoundFiles.GetMouseProfileSlug(parsedM) + " - " + SoundFiles.GetMouseProfileDisplayName(parsedM) + ")";
                if (!string.IsNullOrEmpty(warnM)) resM = resM + " [warn: " + warnM + "]";
                return resM;
            }
            if (cmd == "volume")
            {
                int curVol = (int)Math.Round(_audio.Volume * 100.0f);
                if (arg1.Length == 0)
                {
                    return "OK Volume=" + curVol;
                }
                int nextVol;
                if ((arg1.StartsWith("+") || arg1.StartsWith("-")) && int.TryParse(arg1, out nextVol))
                {
                    nextVol = curVol + nextVol;
                }
                else if (!int.TryParse(arg1, out nextVol))
                {
                    return "ERR Invalid volume: " + arg1;
                }
                if (nextVol < 0) nextVol = 0;
                if (nextVol > SoundFiles.MaxVolumePercent) nextVol = SoundFiles.MaxVolumePercent;
                SetVolumePercent(nextVol, true);
                return "OK Volume=" + nextVol;
            }
            if (cmd == "set")
            {
                string key = arg1.ToLowerInvariant();
                string val = arg2.ToLowerInvariant();
                if (key == "keyhold")
                {
                    KeyHoldMode mode;
                    if (!SoundFiles.TryParseKeyHoldConfig(val, out mode))
                    {
                        return "ERR Invalid keyhold mode (use off|backspace|all)";
                    }
                    _hooks.KeyHold = mode;
                    SyncUiFromState();
                    SaveSettings();
                    return "OK keyhold=" + SoundFiles.GetKeyHoldSlug(mode);
                }
                bool enabled;
                if (val == "1" || val == "on" || val == "true") enabled = true;
                else if (val == "0" || val == "off" || val == "false") enabled = false;
                else return "ERR Invalid boolean value (use on/off or 1/0)";

                if (key == "keypress") _hooks.EnableKeyPress = enabled;
                else if (key == "keyup") _hooks.EnableKeyUp = enabled;
                else if (key == "mouseclick") _hooks.EnableMouseClick = enabled;
                else return "ERR Unknown setting (keypress|keyhold|keyup|mouseclick)";

                SyncUiFromState();
                SaveSettings();
                return "OK " + key + "=" + (enabled ? "on" : "off");
            }
            if (cmd == "preview")
            {
                if (arg1.ToLowerInvariant() == "mouse")
                {
                    PlayMousePreviewSequence();
                    return "OK Mouse preview started";
                }
                PlayPreviewSequence();
                return "OK Preview started";
            }
            if (cmd == "reload")
            {
                string warnR = _audio.ReloadCustomWavs();
                SyncUiFromState();
                SaveSettings();
                if (!_hooks.Muted) _audio.Enqueue(SoundKind.KeyDown, 65);
                if (!string.IsNullOrEmpty(warnR))
                {
                    return "WARN Reloaded custom WAVs with warnings: " + warnR;
                }
                return "OK Reloaded custom WAVs (profile=custom)";
            }
            if (cmd == "audio-reset")
            {
                _audio.RequestAudioReopen();
                return "OK Audio reopen requested";
            }
            if (cmd == "show")
            {
                ShowFromTray();
                return "OK Window shown";
            }
            if (cmd == "quit" || cmd == "stop")
            {
                BeginInvoke(new MethodInvoker(delegate
                {
                    _allowClose = true;
                    Close();
                }));
                return "OK Daemon stopping";
            }
            return "ERR Unknown IPC command: " + cmd;
        }

        private string FormatStatus()
        {
            SoundProfile p = _audio.CurrentProfile;
            MouseProfile mp = _audio.CurrentMouseProfile;
            int volPct = (int)Math.Round(_audio.Volume * 100.0f);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Profile: " + (int)p + " (" + SoundFiles.GetProfileSlug(p) + " - " + SoundFiles.GetProfileDisplayName(p) + ")");
            sb.AppendLine("MouseProfile: " + (int)mp + " (" + SoundFiles.GetMouseProfileSlug(mp) + " - " + SoundFiles.GetMouseProfileDisplayName(mp) + ")");
            sb.AppendLine("Volume: " + volPct + "%");
            sb.AppendLine("Muted: " + (_hooks.Muted ? "yes" : "no"));
            sb.AppendLine("KeyPress: " + (_hooks.EnableKeyPress ? "on" : "off"));
            sb.AppendLine("KeyHold: " + SoundFiles.GetKeyHoldSlug(_hooks.KeyHold));
            sb.AppendLine("KeyUp: " + (_hooks.EnableKeyUp ? "on" : "off"));
            sb.AppendLine("MouseClick: " + (_hooks.EnableMouseClick ? "on" : "off"));
            sb.AppendLine("Audio: " + (_audio.IsAudioDeviceAvailable ? "available" : "unavailable (" + (_audio.InitErrorMessage ?? "unknown") + ")"));
            sb.AppendLine("TotalEvents: " + _hooks.TotalEvents);
            sb.AppendLine("LastEvent: " + _hooks.LastEventText);
            sb.AppendLine("ConfigPath: " + _configPath);
            sb.AppendLine("CustomSoundsDir: " + _customSoundsDir);
            sb.AppendLine("ProfilesDir: " + _profilesDir);
            sb.Append("MouseDir: " + _mouseDir);
            return sb.ToString();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_DEVICECHANGE && _audio != null)
            {
                long evt = m.WParam.ToInt64();
                if (evt == DBT_DEVNODES_CHANGED || evt == DBT_DEVICEARRIVAL || evt == DBT_DEVICEREMOVECOMPLETE)
                {
                    _audio.RequestAudioReopen();
                }
            }
            base.WndProc(ref m);
        }

        protected override void SetVisibleCore(bool value)
        {
            if (_startMinimized && !IsHandleCreated)
            {
                CreateHandle();
                value = false;
                ShowInTaskbar = false;
            }
            base.SetVisibleCore(value);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            if (_pollTimer != null)
            {
                _pollTimer.Stop();
                _pollTimer.Dispose();
                _pollTimer = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            SaveSettings();
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _appIcon != null)
            {
                _appIcon.Dispose();
                _appIcon = null;
            }
            base.Dispose(disposing);
        }

        private static Icon CreateAppIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush bg = new SolidBrush(Color.FromArgb(37, 99, 235)))
                {
                    g.FillEllipse(bg, 1, 1, 30, 30);
                }
                using (SolidBrush keyCap = new SolidBrush(Color.White))
                {
                    g.FillRectangle(keyCap, 7, 10, 18, 13);
                }
                using (Pen inner = new Pen(Color.FromArgb(37, 99, 235), 2f))
                {
                    g.DrawLine(inner, 11, 15, 11, 18);
                    g.DrawLine(inner, 16, 13, 16, 20);
                    g.DrawLine(inner, 21, 15, 21, 18);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }
        }
    }

    internal static class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int dwProcessId);

        private static void EnsureConsoleAttached()
        {
            if (!Console.IsOutputRedirected)
            {
                AttachConsole(-1);
            }
        }

        private static bool IsDirectoryWritable(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return false;
                string probe = Path.Combine(dir, ".ks-write-test-" + Guid.NewGuid().ToString("N"));
                using (FileStream fs = new FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    fs.WriteByte(0);
                }
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void PrintUsage()
        {
            Console.WriteLine("KeyboardSound v1.2 (Windows WinForms + Tray + Named Pipe CLI)");
            Console.WriteLine();
            Console.WriteLine("Usage:");
            Console.WriteLine("  KeyboardSound.exe [command] [options]");
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  (no command)             Run GUI + system tray + IPC server");
            Console.WriteLine("  show                     Restore the running window from tray");
            Console.WriteLine("  status                   Show live status, profiles, volume, and paths");
            Console.WriteLine("  monitor                  Stream live keyboard/mouse events from app");
            Console.WriteLine("  toggle | mute | unmute   Toggle or set global mute state (Ctrl+Shift+M)");
            Console.WriteLine("  profile [list | <name>]  List or switch keyboard sound profile");
            Console.WriteLine("  mouse [list | <name>]    List or switch mouse click sound profile");
            Console.WriteLine("  volume [<0-200|+N|-N>]   Get or set volume percentage (0..200%)");
            Console.WriteLine("  set keypress <on|off>    Enable/disable key press sound");
            Console.WriteLine("  set keyup <on|off>       Enable/disable key release sound");
            Console.WriteLine("  set mouseclick <on|off>  Enable/disable mouse click sound");
            Console.WriteLine("  set keyhold <mode>       Hold repeat mode: off | backspace | all");
            Console.WriteLine("  preview [mouse]          Play a typing+click (or mouse-only) preview");
            Console.WriteLine("  reload                   Reload Custom WAVs from custom sounds dir");
            Console.WriteLine("  audio-reset              Force reopen of audio output channels");
            Console.WriteLine("  sounds-dir [--open]      Ensure default WAVs exist and print (or open) dir");
            Console.WriteLine("  quit | stop              Stop the running KeyboardSound instance");
            Console.WriteLine("  self-test [--offline]    Run diagnostics (--offline skips audio/hooks)");
            Console.WriteLine();
            Console.WriteLine("Keyboard Profiles:");
            for (int i = 0; i < SoundFiles.ProfileCount; i++)
            {
                SoundProfile p = (SoundProfile)i;
                Console.WriteLine("  " + i + "  " + SoundFiles.GetProfileSlug(p) + "\t" + SoundFiles.GetProfileDisplayName(p));
            }
            Console.WriteLine();
            Console.WriteLine("Mouse Profiles:");
            for (int i = 0; i < SoundFiles.MouseProfileCount; i++)
            {
                MouseProfile m = (MouseProfile)i;
                Console.WriteLine("  " + i + "  " + SoundFiles.GetMouseProfileSlug(m) + "\t" + SoundFiles.GetMouseProfileDisplayName(m));
            }
            Console.WriteLine();
            Console.WriteLine("Options:");
            Console.WriteLine("  --minimized              Start hidden in system tray");
            Console.WriteLine("  --config <path>          Override settings.cfg path");
            Console.WriteLine("  --profiles-dir <path>    Override built-in keyboard profiles dir");
            Console.WriteLine("  --mouse-dir <path>       Override built-in mouse profiles dir");
            Console.WriteLine("  --sounds-dir <path>      Override custom WAV directory");
            Console.WriteLine("  --self-test              Alias for self-test");
            Console.WriteLine("  --offline                Skip audio device & hooks during self-test");
            Console.WriteLine("  --open                   Open folder with explorer.exe in sounds-dir");
        }

        [STAThread]
        private static int Main(string[] args)
        {
            bool isSelfTest = false;
            bool offline = false;
            bool openDir = false;
            bool startMinimized = false;
            bool showHelp = false;

            string configOverride = null;
            string customSoundsOverride = null;
            string profilesOverride = null;
            string mouseOverride = null;
            List<string> posArgs = new List<string>();

            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string arg = args[i];
                    if (string.Equals(arg, "--self-test", StringComparison.OrdinalIgnoreCase))
                    {
                        isSelfTest = true;
                    }
                    else if (string.Equals(arg, "--offline", StringComparison.OrdinalIgnoreCase))
                    {
                        offline = true;
                    }
                    else if (string.Equals(arg, "--open", StringComparison.OrdinalIgnoreCase))
                    {
                        openDir = true;
                    }
                    else if (string.Equals(arg, "--minimized", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(arg, "-minimized", StringComparison.OrdinalIgnoreCase))
                    {
                        startMinimized = true;
                    }
                    else if (string.Equals(arg, "-h", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(arg, "--help", StringComparison.OrdinalIgnoreCase))
                    {
                        showHelp = true;
                    }
                    else if (string.Equals(arg, "--config", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        configOverride = args[++i];
                    }
                    else if (string.Equals(arg, "--sounds-dir", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        customSoundsOverride = args[++i];
                    }
                    else if (string.Equals(arg, "--profiles-dir", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        profilesOverride = args[++i];
                    }
                    else if (string.Equals(arg, "--mouse-dir", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                    {
                        mouseOverride = args[++i];
                    }
                    else
                    {
                        posArgs.Add(arg);
                    }
                }
            }

            string exePath = Application.ExecutablePath;
            string baseDir = Path.GetDirectoryName(exePath);
            if (string.IsNullOrEmpty(baseDir))
            {
                baseDir = Environment.CurrentDirectory;
            }

            string defaultBuiltInSounds = Path.Combine(baseDir, "sounds");
            string profilesDir = !string.IsNullOrEmpty(profilesOverride)
                ? profilesOverride
                : Path.Combine(defaultBuiltInSounds, "profiles");
            string mouseDir = !string.IsNullOrEmpty(mouseOverride)
                ? mouseOverride
                : Path.Combine(defaultBuiltInSounds, "mouse");

            bool portableWritable = IsDirectoryWritable(baseDir);
            string appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KeyboardSound");

            string configPath = !string.IsNullOrEmpty(configOverride)
                ? configOverride
                : Path.Combine(portableWritable ? baseDir : appDataDir, "settings.cfg");
            string customSoundsDir = !string.IsNullOrEmpty(customSoundsOverride)
                ? customSoundsOverride
                : (portableWritable ? defaultBuiltInSounds : Path.Combine(appDataDir, "sounds"));

            if (showHelp || (posArgs.Count > 0 && string.Equals(posArgs[0], "help", StringComparison.OrdinalIgnoreCase)))
            {
                EnsureConsoleAttached();
                PrintUsage();
                return 0;
            }

            if (isSelfTest || (posArgs.Count > 0 && string.Equals(posArgs[0], "self-test", StringComparison.OrdinalIgnoreCase)))
            {
                return RunSelfTest(offline, profilesDir, mouseDir);
            }

            if (posArgs.Count > 0)
            {
                EnsureConsoleAttached();
                string cmd = posArgs[0].ToLowerInvariant();

                if (cmd == "sounds-dir")
                {
                    SoundSynthesizer.EnsureDefaultWavFiles(customSoundsDir);
                    Console.WriteLine(customSoundsDir);
                    if (openDir)
                    {
                        Process.Start("explorer.exe", customSoundsDir);
                    }
                    return 0;
                }

                if (cmd == "profile" && posArgs.Count >= 2 && posArgs[1].ToLowerInvariant() == "list")
                {
                    for (int i = 0; i < SoundFiles.ProfileCount; i++)
                    {
                        SoundProfile p = (SoundProfile)i;
                        Console.WriteLine(i + "  " + SoundFiles.GetProfileSlug(p) + "\t" + SoundFiles.GetProfileDisplayName(p));
                    }
                    return 0;
                }

                if (cmd == "mouse" && posArgs.Count >= 2 && posArgs[1].ToLowerInvariant() == "list")
                {
                    for (int i = 0; i < SoundFiles.MouseProfileCount; i++)
                    {
                        MouseProfile m = (MouseProfile)i;
                        Console.WriteLine(i + "  " + SoundFiles.GetMouseProfileSlug(m) + "\t" + SoundFiles.GetMouseProfileDisplayName(m));
                    }
                    return 0;
                }

                if (cmd == "monitor")
                {
                    return WindowsIpcClient.StreamMonitor();
                }

                if (cmd == "status" || cmd == "toggle" || cmd == "mute" || cmd == "unmute" ||
                    cmd == "preview" || cmd == "reload" || cmd == "profile" || cmd == "mouse" ||
                    cmd == "volume" || cmd == "set" || cmd == "audio-reset" || cmd == "show" ||
                    cmd == "quit" || cmd == "stop")
                {
                    StringBuilder wire = new StringBuilder(cmd);
                    for (int i = 1; i < posArgs.Count; i++)
                    {
                        wire.Append(' ');
                        wire.Append(posArgs[i]);
                    }
                    string resp;
                    string err;
                    if (!WindowsIpcClient.SendCommand(wire.ToString(), out resp, out err))
                    {
                        Console.Error.WriteLine(err);
                        Console.Error.WriteLine("Tip: start KeyboardSound.exe first.");
                        return 1;
                    }
                    Console.Write(resp);
                    if (resp.Length > 0 && !resp.EndsWith("\n"))
                    {
                        Console.WriteLine();
                    }
                    return resp.StartsWith("ERR ") ? 1 : 0;
                }

                Console.Error.WriteLine("Unknown command: " + posArgs[0]);
                Console.Error.WriteLine();
                PrintUsage();
                return 2;
            }

            bool createdNew;
            using (Mutex singleInstanceMutex = new Mutex(true, "KeyboardSound_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    string showResp;
                    string showErr;
                    if (WindowsIpcClient.SendCommand("show", out showResp, out showErr))
                    {
                        return 0;
                    }
                    MessageBox.Show(
                        "Keyboard & Mouse Sound đang chạy rồi (kiểm tra biểu tượng dưới khay hệ thống).",
                        "Keyboard & Mouse Sound",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                using (LowLatencyAudioEngine audio = new LowLatencyAudioEngine(profilesDir, mouseDir, customSoundsDir, true))
                using (GlobalInputHooks hooks = new GlobalInputHooks(audio))
                {
                    AppSettings.Load(configPath, hooks, audio);

                    if (!hooks.Install())
                    {
                        MessageBox.Show(
                            "Không thể cài đặt Global Hook cho bàn phím/chuột. Vui lòng thử chạy lại với quyền phù hợp.",
                            "Keyboard & Mouse Sound - Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return 1;
                    }

                    using (MainForm form = new MainForm(audio, hooks, profilesDir, mouseDir, customSoundsDir, configPath, exePath, startMinimized))
                    using (WindowsIpcServer ipc = new WindowsIpcServer(form.HandleIpcCommand))
                    {
                        hooks.OnEventRecorded = ipc.BroadcastEvent;
                        ipc.Start();
                        Application.Run(form);
                        hooks.OnEventRecorded = null;
                    }
                }
            }

            return 0;
        }

        private static int RunSelfTest(bool offline, string profilesDir, string mouseDir)
        {
            EnsureConsoleAttached();

            string tmpSounds = Path.Combine(Path.GetTempPath(), "keyboardsound-selftest-" + Process.GetCurrentProcess().Id);
            try
            {
                if (Directory.Exists(tmpSounds))
                {
                    Directory.Delete(tmpSounds, true);
                }

                SoundSynthesizer.EnsureDefaultWavFiles(tmpSounds);
                for (int i = 0; i < SoundFiles.FileNames.Length; i++)
                {
                    string wavPath = Path.Combine(tmpSounds, SoundFiles.FileNames[i]);
                    if (!File.Exists(wavPath))
                    {
                        Console.WriteLine("SELF_TEST_FAILED: Missing WAV file " + wavPath);
                        return 1;
                    }
                    short[] loaded = WavLoader.LoadWavAsMono48000(wavPath);
                    if (loaded == null || loaded.Length == 0)
                    {
                        Console.WriteLine("SELF_TEST_FAILED: Empty WAV data " + wavPath);
                        return 1;
                    }
                }

                short[] synth = SoundSynthesizer.CreateFallbackSamples()[(int)SoundKind.KeyDown];
                short[] shifted = WavLoader.PitchShiftHermite(synth, 1.024);
                if (shifted == null || shifted.Length == 0)
                {
                    Console.WriteLine("SELF_TEST_FAILED: PitchShiftHermite produced empty output");
                    return 1;
                }

                if (!Directory.Exists(profilesDir))
                {
                    Console.WriteLine("SELF_TEST_FAILED: Missing profiles dir " + profilesDir);
                    return 1;
                }
                if (!Directory.Exists(mouseDir))
                {
                    Console.WriteLine("SELF_TEST_FAILED: Missing mouse dir " + mouseDir);
                    return 1;
                }

                using (LowLatencyAudioEngine audio = new LowLatencyAudioEngine(profilesDir, mouseDir, tmpSounds, !offline))
                {
                    if (!offline && !audio.IsAudioDeviceAvailable)
                    {
                        Console.WriteLine("SELF_TEST_FAILED: " + audio.InitErrorMessage);
                        return 2;
                    }

                    audio.Volume = 0.2f;
                    for (int p = 0; p < SoundFiles.ProfileCount; p++)
                    {
                        SoundProfile prof = (SoundProfile)p;
                        if (prof != SoundProfile.CustomWav)
                        {
                            string pDir = Path.Combine(profilesDir, SoundFiles.GetProfileFolder(prof));
                            if (!Directory.Exists(pDir))
                            {
                                Console.WriteLine("SELF_TEST_FAILED: Missing profile folder " + pDir);
                                return 1;
                            }
                        }
                        string warn = audio.SetProfile(prof);
                        if (warn != null)
                        {
                            Console.WriteLine("SELF_TEST_FAILED: Profile " + SoundFiles.GetProfileSlug(prof) + " warning: " + warn);
                            return 1;
                        }
                        if (!offline)
                        {
                            audio.Enqueue(SoundKind.KeyDown, 65 + p);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.KeySpace, 32);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.KeyBackspace, 8);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.KeySpecial, 13);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.KeyHold, 65);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.KeyUp, 65 + p);
                            Thread.Sleep(15);
                        }
                    }

                    for (int m = 0; m < SoundFiles.MouseProfileCount; m++)
                    {
                        MouseProfile mprof = (MouseProfile)m;
                        if (mprof != MouseProfile.CustomWav)
                        {
                            string mDir = Path.Combine(mouseDir, SoundFiles.GetMouseProfileFolder(mprof));
                            if (!Directory.Exists(mDir))
                            {
                                Console.WriteLine("SELF_TEST_FAILED: Missing mouse profile folder " + mDir);
                                return 1;
                            }
                        }
                        string warn = audio.SetMouseProfile(mprof);
                        if (warn != null)
                        {
                            Console.WriteLine("SELF_TEST_FAILED: Mouse profile " + SoundFiles.GetMouseProfileSlug(mprof) + " warning: " + warn);
                            return 1;
                        }
                        if (!offline)
                        {
                            audio.Enqueue(SoundKind.MouseLeft, (int)SoundKind.MouseLeft, 1.0f);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.MouseLeftUp, (int)SoundKind.MouseLeftUp, 1.0f);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.MouseRight, (int)SoundKind.MouseRight, 1.0f);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.MouseRightUp, (int)SoundKind.MouseRightUp, 1.0f);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.MouseMiddle, (int)SoundKind.MouseMiddle, 1.0f);
                            Thread.Sleep(15);
                            audio.Enqueue(SoundKind.MouseMiddleUp, (int)SoundKind.MouseMiddleUp, 1.0f);
                            Thread.Sleep(15);
                        }
                    }

                    if (!offline)
                    {
                        using (GlobalInputHooks hooks = new GlobalInputHooks(audio))
                        {
                            if (!hooks.Install() ||
                                hooks.KeyboardHookHandle == IntPtr.Zero ||
                                hooks.MouseHookHandle == IntPtr.Zero)
                            {
                                Console.WriteLine("SELF_TEST_FAILED: Hook installation failed");
                                return 3;
                            }
                            Application.DoEvents();
                            hooks.Uninstall();
                        }
                    }
                }

                Console.WriteLine("SELF_TEST_PASSED");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("SELF_TEST_FAILED: " + ex);
                return 4;
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tmpSounds))
                    {
                        Directory.Delete(tmpSounds, true);
                    }
                }
                catch
                {
                }
            }
        }
    }
}
