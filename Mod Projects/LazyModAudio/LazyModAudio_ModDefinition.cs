using ChronoArkMod;
using ChronoArkMod.Template;
using System;

namespace LazyModAudio
{
    public class LazyModAudio_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
