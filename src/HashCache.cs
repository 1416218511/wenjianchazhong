using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FileDedup
{
    // 哈希缓存：按「完整路径 + 文件大小 + 修改时间」记住上次算过的指纹。
    // 同一批文件再扫一遍时直接复用，不必重新读盘。
    // 文件格式（TSV）：修改时间Ticks \t 大小 \t 采样指纹 \t 全文指纹 \t 路径
    internal class HashCache
    {
        private const int MaxEntries = 300000;

        private Dictionary<string, Entry> _map = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        private bool _dirty;
        private string _path;
        private bool _loaded;

        private class Entry
        {
            public string Sample;
            public string Full;
        }

        public HashCache()
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FileDedupTool");
                _path = Path.Combine(dir, "hashcache.tsv");
            }
            catch { _path = null; }
        }

        private static string Key(string path, long size, long ticks)
        {
            return path + "\u0001" + size + "\u0001" + ticks;
        }

        public string GetSample(string path, long size, long ticks)
        {
            if (_path == null) return null;
            EnsureLoaded();
            Entry e;
            if (!_map.TryGetValue(Key(path, size, ticks), out e)) return null;
            return e.Sample;
        }

        public string GetFull(string path, long size, long ticks)
        {
            if (_path == null) return null;
            EnsureLoaded();
            Entry e;
            if (!_map.TryGetValue(Key(path, size, ticks), out e)) return null;
            return e.Full;
        }

        public void SetSample(string path, long size, long ticks, string hash)
        {
            Entry e = Touch(path, size, ticks);
            if (e == null) return;
            e.Sample = hash;
            _dirty = true;
        }

        public void SetFull(string path, long size, long ticks, string hash)
        {
            Entry e = Touch(path, size, ticks);
            if (e == null) return;
            e.Full = hash;
            _dirty = true;
        }

        private Entry Touch(string path, long size, long ticks)
        {
            if (_path == null) return null;
            EnsureLoaded();
            string k = Key(path, size, ticks);
            Entry e;
            if (!_map.TryGetValue(k, out e))
            {
                e = new Entry();
                _map[k] = e;
            }
            return e;
        }

        private void EnsureLoaded()
        {
            if (_loaded) return;
            _loaded = true;
            try
            {
                if (_path == null || !File.Exists(_path)) return;
                string[] lines = File.ReadAllLines(_path, Encoding.UTF8);
                int start = Math.Max(0, lines.Length - MaxEntries);
                for (int i = start; i < lines.Length; i++)
                {
                    string[] p = lines[i].Split('\t');
                    if (p.Length < 5) continue;
                    long ticks = 0, size = 0;
                    if (!long.TryParse(p[0], out ticks)) continue;
                    if (!long.TryParse(p[1], out size)) continue;
                    Entry e = new Entry();
                    e.Sample = (p[2].Length > 0) ? p[2] : null;
                    e.Full = (p[3].Length > 0) ? p[3] : null;
                    string path = p[4];
                    _map[Key(path, size, ticks)] = e;
                }
            }
            catch { }
        }

        public void Save()
        {
            if (!_dirty || _path == null) return;
            try
            {
                EnsureLoaded();
                string dir = Path.GetDirectoryName(_path);
                if (dir != null && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                StringBuilder sb = new StringBuilder(16 * 1024);
                int written = 0;
                foreach (KeyValuePair<string, Entry> kv in _map)
                {
                    if (written >= MaxEntries) break;
                    string[] parts = kv.Key.Split('\u0001');
                    if (parts.Length < 3) continue;
                    Entry e = kv.Value;
                    sb.Append(parts[2]).Append('\t');   // ticks
                    sb.Append(parts[1]).Append('\t');   // size
                    sb.Append(e.Sample == null ? "" : e.Sample).Append('\t');
                    sb.Append(e.Full == null ? "" : e.Full).Append('\t');
                    sb.Append(parts[0]).Append('\n');   // path
                    written++;
                }
                File.WriteAllText(_path, sb.ToString(), Encoding.UTF8);
                _dirty = false;
            }
            catch { }
        }
    }
}
