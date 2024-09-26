using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundSifa : Sound
    {
        public SoundSifa(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
