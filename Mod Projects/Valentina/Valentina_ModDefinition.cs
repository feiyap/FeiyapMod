using System;
using ChronoArkMod;

namespace Valentina
{
    public class Valentina_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
