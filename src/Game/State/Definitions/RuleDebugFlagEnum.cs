namespace OpenCivOne
{
	[Flags]
	public enum RuleDebugFlagEnum
	{
		None = 0,
		Bit0 = 0x1,
		Bit1 = 0x2,
		Bit2 = 0x4,
		Bit3 = 0x8,
		DefaultValue = Bit0 | Bit1 | Bit2 | Bit3
	}
}
