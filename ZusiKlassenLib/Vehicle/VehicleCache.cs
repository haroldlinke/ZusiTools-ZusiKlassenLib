using Sovoma;
using System.Collections.Generic;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Vehicle
{
    public class VehicleCache : Singleton<VehicleCache>, ISingletonBase
    {
        private readonly Dictionary<string, Fahrzeug> _cache = new();

        //---------------------------------------------------------------------
        internal static void Add(string path, Fahrzeug fahrzeug)
        {
            Instance.Add_impl(path, fahrzeug);
        }

        //---------------------------------------------------------------------
        public static Fahrzeug GetFahrzeug(Datei datei)
        {
            return Instance.GetFahrzeug_impl(datei);
        }

        //---------------------------------------------------------------------
        public static Fahrzeug GetFahrzeug(string fullPath)
        {
            return Instance.GetFahrzeug_impl(fullPath);
        }

        //---------------------------------------------------------------------
        public void Initialize()
        { }

        //---------------------------------------------------------------------
        internal static void RemoveFahrzeug(string path)
        {
            Instance.RemoveFahrzeug_impl(path);
        }

        //---------------------------------------------------------------------
        private void Add_impl(string path, Fahrzeug fahrzeug)
        {
            _cache[path] = fahrzeug;
        }

        //---------------------------------------------------------------------
        private Fahrzeug GetFahrzeug_impl(Datei datei)
        {
            return GetFahrzeug_impl(datei.FullPath);
        }

        //---------------------------------------------------------------------
        private Fahrzeug GetFahrzeug_impl(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            path = path.ToLower();
            if (!_cache.ContainsKey(path))
            {
                FahrzeugDatei fd = new(path);
                fd.Parse();
                if (fd.Root == null)
                {
                    return null;
                }
                _cache[path] = fd.Root;
            }

            return _cache[path];
        }

        //---------------------------------------------------------------------
        private void RemoveFahrzeug_impl(string path)
        {
            if (!string.IsNullOrEmpty(path))
            {
                _cache.Remove(path.ToLower());
            }
        }
    }
}
