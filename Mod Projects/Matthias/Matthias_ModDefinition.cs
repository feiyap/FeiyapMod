using System;
using ChronoArkMod;

namespace Matthias
{
    public class Matthias_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
