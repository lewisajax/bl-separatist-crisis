using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.RegionalClones
{
	internal sealed class CultureSprite : Sprite
	{
		private readonly Texture texture;

		public override Texture Texture => texture;

		public CultureSprite(string name, Texture t, int w, int h)
			: base(name, w, h, SpriteNinePatchParameters.Empty)
		{
			texture = t;
		}

		public override Vec2 GetMinUvs()
		{
			return Vec2.Zero;
		}

		public override Vec2 GetMaxUvs()
		{
			return Vec2.One;
		}
	}
}
