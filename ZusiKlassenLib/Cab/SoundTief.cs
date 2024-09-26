using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SoundTief : Sound
    {
        public SoundTief(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
