using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundHoch : Sound
    {
        public SoundHoch(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
