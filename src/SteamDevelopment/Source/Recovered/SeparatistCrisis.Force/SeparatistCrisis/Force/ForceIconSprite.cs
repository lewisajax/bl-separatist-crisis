using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Force;

internal sealed class ForceIconSprite : Sprite
{
	private readonly Texture _texture;

	public override Texture Texture => _texture;

	public ForceIconSprite(string name, Texture texture, int width, int height)
		: base(name, width, height, SpriteNinePatchParameters.Empty)
	{
		_texture = texture;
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
