using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class LuftpresserAus : Schalter
    {
        public LuftpresserAus(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
