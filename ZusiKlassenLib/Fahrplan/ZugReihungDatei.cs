using System;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Fahrplan
{
    [Serializable]
    public class ZugReihungDatei : ZusiDocument<ZugReihung>
    {
        public ZugReihungDatei(string path)
            : base(null, path, null, "FahrzeugVarianten")
        { }
    }
}
