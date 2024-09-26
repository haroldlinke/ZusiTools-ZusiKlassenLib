using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundSchliessvorgang : Sound
    {
        public SoundSchliessvorgang(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
