using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization;
using System.Xml;
using System.Security.Cryptography;
using System.Text;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    [Serializable]
    internal sealed class StudioSlot
    {
        public int version = 1;
        public string studio, company, name;
        public int week;
        public long savedUtc;
        public bool automatic;
        [NonSerialized] internal string path;
    }

    [Serializable]
    internal sealed class StudioSnapshot
    {
        public RosterSnapshot world;
        public int week, step, tier;
        public OfficePhase phase;
        public GameSpeed speed;
        public double fraction;
        public TileGrid.Layout[] offices;
        public Arrival[] hires;

        [Serializable] public struct Arrival
        {
            public string employee;
            public float start;
        }

        internal void RestoreClock(SimulationManager clock)
        {
            clock.RestorePosition(week, step, fraction, phase);
            clock.SetSpeed(speed);
        }

        internal GameState RestoreWorld(int endYear)
        {
            var clock = new SimulationManager(endYear);
            RestoreClock(clock);
            var game = GameState.Restore(world);
            if (game.Player == null || game.Year == null || game.AwaitingEditor ||
                game.Year.Week != (clock.Finished ? week : week - 1) ||
                game.Publishing.CurrentTick != (clock.Finished ? 0 : step) ||
                step > 0 && !clock.Finished && game.Publishing.TickWeek != week)
                throw new InvalidDataException("The save and publishing calendar disagree.");
            return game;
        }
    }

    // Read only a small header when browsing. Validate the entire file before loading.
    // Slot names are labels, never filesystem paths. A new studio always gets a new
    // ID, even if another playthrough has the same company name and seed.
    internal sealed class StudioSaves
    {
        const int Magic = 0x31504D4D; // MMP1
        const int DigestBytes = 32;
        const int MaxHeader = 4096;
        const int MaxBody = 256 * 1024 * 1024;
        readonly string folder;
        public StudioSaves(string folder) => this.folder = folder;

        static StudioSlot Header(BinaryReader reader, string path)
        {
            if (reader.ReadInt32() != Magic) throw new InvalidDataException();
            int bytes = reader.ReadInt32();
            if (bytes < 1 || bytes > MaxHeader) throw new InvalidDataException();
            var meta = JsonUtility.FromJson<StudioSlot>(Encoding.UTF8.GetString(reader.ReadBytes(bytes)));
            if (meta == null || meta.version != 1 || !Guid.TryParseExact(meta.studio, "N", out _) ||
                string.IsNullOrWhiteSpace(meta.name) || string.IsNullOrWhiteSpace(meta.company) ||
                meta.week < 1 || meta.week > CalendarDate.WeeksPerYear * 50 ||
                meta.savedUtc <= 0 || meta.savedUtc > DateTime.MaxValue.Ticks)
                throw new InvalidDataException();
            meta.path = path;
            return meta;
        }

        public List<StudioSlot> List(out int unreadable)
        {
            unreadable = 0;
            var slots = new List<StudioSlot>();
            if (!Directory.Exists(folder)) return slots;
            foreach (var path in Directory.EnumerateFiles(folder, "*.mmp"))
            {
                try
                {
                    using var reader = new BinaryReader(File.OpenRead(path));
                    slots.Add(Header(reader, path));
                }
                catch (Exception e) when (e is IOException or InvalidDataException or ArgumentException or UnauthorizedAccessException)
                {
                    unreadable++;
                }
            }
            slots.Sort((a,b) => b.savedUtc.CompareTo(a.savedUtc));
            return slots;
        }

        // Unity's JSON reader can change the last bits of production points and
        // rates on every reload. Use typed binary values for the simulation.
        static readonly DataContractSerializer Format = new(typeof(StudioSnapshot),
            new DataContractSerializerSettings { MaxItemsInObjectGraph = 16000000 });

        static byte[] Encode(StudioSnapshot data)
        {
            using var bytes = new MemoryStream();
            using (var zip = new GZipStream(bytes, System.IO.Compression.CompressionLevel.Fastest, true))
            using (var xml = XmlDictionaryWriter.CreateBinaryWriter(zip, null, null, false))
                Format.WriteObject(xml, data);
            return bytes.ToArray();
        }

        static StudioSnapshot Decode(byte[] bytes, int start, int count)
        {
            using var source = new MemoryStream(bytes, start, count, false);
            using var zip = new GZipStream(source, CompressionMode.Decompress);
            var limits = new XmlDictionaryReaderQuotas { MaxArrayLength = 1000000, MaxStringContentLength = 1000000 };
            using var xml = XmlDictionaryReader.CreateBinaryReader(zip, limits);
            return (StudioSnapshot)Format.ReadObject(xml);
        }

        public StudioSlot Write(string studio, string name, StudioSnapshot data, bool automatic, StudioSlot replace = null)
        {
            if (!Guid.TryParseExact(studio, "N", out _) || string.IsNullOrWhiteSpace(name) ||
                replace != null && (automatic || replace.automatic || replace.studio != studio))
                throw new ArgumentException("Invalid save slot.");
            var slot = new StudioSlot {
                studio = studio, company = data.world.settings.company, name = name.Trim(),
                week = data.week, savedUtc = DateTime.UtcNow.Ticks, automatic = automatic
            };
            string id = automatic ? studio + "-monthly" : Guid.NewGuid().ToString("N");
            slot.path = replace?.path ?? Path.Combine(folder, id + ".mmp");
            var header = Encoding.UTF8.GetBytes(JsonUtility.ToJson(slot));
            var body = Encode(data);
            if (header.Length > MaxHeader || body.Length > MaxBody) throw new InvalidDataException("Save too large.");
            Directory.CreateDirectory(folder);
            string temp = slot.path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
                using (var writer = new BinaryWriter(stream))
                using (var sha = SHA256.Create())
                {
                    writer.Write(Magic);
                    writer.Write(header.Length);
                    writer.Write(header);
                    writer.Write(body);
                    writer.Flush();
                    stream.Position = 0;
                    writer.Write(sha.ComputeHash(stream));
                    stream.Flush(true);
                }
                // Never truncate a good manual save or last month's autosave in place.
                if (File.Exists(slot.path)) File.Replace(temp, slot.path, null);
                else File.Move(temp, slot.path);
                return slot;
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        public StudioSnapshot Read(StudioSlot slot)
        {
            using var stream = File.OpenRead(slot.path);
            using var reader = new BinaryReader(stream);
            var meta = Header(reader, slot.path);
            long bytes = stream.Length - stream.Position - DigestBytes;
            if (bytes < 1 || bytes > MaxBody || meta.studio != slot.studio || meta.savedUtc != slot.savedUtc)
                throw new InvalidDataException("Incomplete or changed save.");
            int start = (int)stream.Position;
            stream.Position = 0;
            byte[] payload = reader.ReadBytes(start + (int)bytes);
            using var sha = SHA256.Create();
            foreach (byte value in sha.ComputeHash(payload))
                if (reader.ReadByte() != value) throw new InvalidDataException("Damaged save.");
            var data = Decode(payload, start, (int)bytes);
            if (data == null || data.week != meta.week || data.world?.settings?.company != meta.company)
                throw new InvalidDataException("Invalid studio.");
            return data;
        }
    }
}
