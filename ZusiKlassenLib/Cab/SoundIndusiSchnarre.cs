using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundIndusiSchnarre : Sound
    {
        public SoundIndusiSchnarre(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
