public interface ISpriteResources<TKey, TValue>
{
	TValue this[TKey key] { get; set; }
}
