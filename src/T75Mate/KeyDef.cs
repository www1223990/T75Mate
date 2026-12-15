namespace T75Mate
{
	internal class KeyDef
	{
		public string Label;

		public uint Vk;

		public float W;

		public KeyDef(string label, uint vk, float w)
		{
			Label = label;
			Vk = vk;
			W = w;
		}
	}
}
