using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundSifaZB : Sound
    {
        public SoundSifaZB(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
