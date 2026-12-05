using FoopaArenaArsenal.Common.Utilities;
using Terraria;
using Terraria.ModLoader;

namespace FoopaArenaArsenal.Common.Systems
{
    public class NoiseSystem : ModSystem
    {
        private static FastNoiseLite noise;

        public static FastNoiseLite Noise
        {
            get
            {
                if (noise == null)
                {
                    noise = new FastNoiseLite(Main.rand.Next());
                    // noise.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
                    // noise.SetFrequency(0.1f);

                    // noise.SetNoiseType(FastNoiseLite.NoiseType.Cellular);
                    // noise.SetCellularReturnType(FastNoiseLite.CellularReturnType.CellValue);
                    noise.SetFrequency(0.21f); 
                }
                return noise;
            }
        }

        public override void OnWorldLoad() => noise = null;
        public override void Unload() => noise = null;
    }
}