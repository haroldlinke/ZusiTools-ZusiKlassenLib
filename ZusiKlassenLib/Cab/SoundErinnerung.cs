using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundErinnerung : Sound
    {
        public SoundErinnerung(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
