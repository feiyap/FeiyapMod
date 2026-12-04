using System;
using ChronoArkMod;

namespace Callisto
{
    public class Callisto_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}