using System;

namespace OpenCiv1.Compression
{
	/// <summary>
	/// Run-length compression algorithm as implemented in original game
	/// </summary>
	public static class RLE
	{
		public static void Compress(Stream output, Stream input, int minCount)
		{
			int oldValue = -1;
			int count = 0;
			int c;
			minCount = Math.Max(minCount, 2);

			while ((c = input.ReadByte()) >= 0)
			{
				if (c < 0)
					break;

				if (c == oldValue && count < 255)
				{
					count++;
				}
				else
				{
					if (count > minCount)
					{
						output.WriteByte((byte)oldValue);
						if (oldValue == 0x90)
							output.WriteByte(0);
						output.WriteByte(0x90);
						output.WriteByte((byte)count);

						oldValue = c;
						count = 1;
					}
					else
					{
						for (int i = 0; i < count; i++)
						{
							output.WriteByte((byte)oldValue);
							if (oldValue == 0x90)
								output.WriteByte(0);
						}
						oldValue = c;
						count = 1;
					}
				}
			}
			if (count > minCount)
			{
				output.WriteByte((byte)oldValue);
				if (oldValue == 0x90)
					output.WriteByte(0);
				output.WriteByte(0x90);
				output.WriteByte((byte)count);
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					output.WriteByte((byte)oldValue);
					if (oldValue == 0x90)
						output.WriteByte(0);
				}
			}
		}

		public static void Decompress(Stream output, Stream input)
		{
			byte oldValue = 0;
			int c;

			while ((c = input.ReadByte()) >= 0)
			{
				if (c == 0x90)
				{
					int length = input.ReadByte();

					if (length < 0)
						break;

					if (length == 0)
					{
						oldValue = (byte)c;
						output.WriteByte(oldValue);
					}
					else
					{
						for (int i = 1; i < length; i++)
						{
							output.WriteByte(oldValue);
						}
					}
				}
				else
				{
					oldValue = (byte)c;
					output.WriteByte(oldValue);
				}
			}
		}
	}
}
