using System;
using ChronoArkMod;

namespace Rien
{
    public class Rien_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}