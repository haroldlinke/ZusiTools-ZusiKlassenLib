using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class LokbremseEntlueften : Schalter
    {
        public LokbremseEntlueften(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
