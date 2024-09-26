using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundIndusiHupe : Sound
    {
        public SoundIndusiHupe(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
