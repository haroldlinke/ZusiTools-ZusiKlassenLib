/*
 * Copyright 2018 Holger Maaß
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *   http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
*/

using System;
using System.Xml;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Fahrplan
{
    [Serializable]
    public class ZugdatenIndusiRechner : Zugdaten
    {
        #region attributes & elements
#pragma warning disable IDE0052
        private static readonly string[] _knownAttribs =
        {
            "TfNummer",
            "BRA",
            "BRH",
        };
#pragma warning restore IDE0052
        #endregion

        private readonly IntAttribute _brh;
        private readonly IntAttribute _bra;
        private readonly StringAttribute _tfNummer;

        //---------------------------------------------------------------------
        public int BRH
        {
            get => _brh;
            set => _brh.Value = value;
        }

        //---------------------------------------------------------------------
        public int BRA
        {
            get => _bra;
            set => _bra.Value = value;
        }

        //---------------------------------------------------------------------
        public string TfNummer
        {
            get => _tfNummer;
            set => _tfNummer.Value = value;
        }

        //---------------------------------------------------------------------
        public ZugdatenIndusiRechner()
        { }

        //---------------------------------------------------------------------
        public ZugdatenIndusiRechner(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        {
            _tfNummer = new StringAttribute(x, "TfNummer");
            _bra = new IntAttribute(x, "BRA");
            _brh = new IntAttribute(x, "BRH");
        }

        //---------------------------------------------------------------------
        public ZugdatenIndusiRechner(IZusiObjectParent parent, ZugdatenIndusiRechner source)
            : base(parent, source)
        {
            _tfNummer = new StringAttribute(source._tfNummer);
            _bra = new IntAttribute(source._bra);
            _brh = new IntAttribute(source._brh);
        }

        //---------------------------------------------------------------------
        protected override void SaveAttributes(XmlWriter writer)
        {
            base.SaveAttributes(writer);

            _tfNummer.Write(writer);
            _bra.Write(writer);
            _brh.Write(writer);
        }
    }
}
