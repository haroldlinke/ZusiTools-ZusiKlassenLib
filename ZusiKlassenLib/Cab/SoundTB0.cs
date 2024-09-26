using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundTB0 : Sound
    {
        public SoundTB0(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
