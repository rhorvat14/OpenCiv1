using System.IO.Compression;
using System.Xml.Serialization;
using IRB.Collections.Generic;

namespace OpenCiv1.Graphics
{
	public class GFonts: BDictionary<int, GFont>
	{
		public GFonts() : base()
		{ }

		public static GFonts ImportFromOldStructure(byte[] fontStruct)
		{
			GFonts fonts = new GFonts();

			int count = FontStructReadWord(fontStruct, 0);

			for (int i = 0; i < count; i++)
			{
				GFont font = new GFont();
				int fontPtr = FontStructReadWord(fontStruct, (i + 1) * 2);

				char firstCharCode = (char)fontStruct[fontPtr - 8];
				char lastCharCode = (char)fontStruct[fontPtr - 7];
				int bytesPerChar = fontStruct[fontPtr - 6];
				int charWidth = fontStruct[fontPtr - 5];
				int charHeight = fontStruct[fontPtr - 4];
				int charWidthSpacing = fontStruct[fontPtr - 3];
				int lineSpacing = fontStruct[fontPtr - 2];
				int charCodeRange = lastCharCode - firstCharCode;
				int fontWidthTablePtr = 0;

				if (charWidth == 0)
				{
					fontWidthTablePtr = (ushort)(fontPtr - 9 - charCodeRange);
				}
				
				int charTableRowWitdh = (ushort)((charCodeRange + 1) << (bytesPerChar - 1));

				font.CharacterWidthSpacing = charWidthSpacing;
				font.LineSpacing = lineSpacing;

				for (int j = 0; j <= charCodeRange; j++)
				{
					GFontChar fontChar = new GFontChar();
					char ch = (char)(firstCharCode + j);

					if (fontWidthTablePtr != 0)
					{
						fontChar.Width = fontStruct[fontWidthTablePtr + j];
					}
					else
					{
						fontChar.Width = charWidth;
					}
					fontChar.Height = charHeight;

					// parse bitmap
					int charPtr = fontPtr + (bytesPerChar * j);
					int[][] bitmaps = new int[fontChar.Height][];

					for (int k = 0; k < fontChar.Height; k++)
					{
						int bitCount = 0;
						int value = fontStruct[charPtr];
						int byteCount = 0;
						bitmaps[k] = new int[fontChar.Width];

						for (int l = 0; l < fontChar.Width; l++)
						{
							if (bitCount >= 8)
							{
								bitCount = 0;
								byteCount++;
								value = fontStruct[charPtr + byteCount];
							}
							bitmaps[k][l] = 0;
							if ((value & 0x80) != 0)
							{
								bitmaps[k][l] = 1;
							}
							bitCount++;
							value <<= 1;
						}
						charPtr += charTableRowWitdh;
					}
					fontChar.Bitmap = bitmaps;

					font.Characters.Add(ch, fontChar);
				}

				fonts.Add(i + 1, font);
			}

			return fonts;
		}

		private static ushort FontStructReadWord(byte[] fontBuffer, int position)
		{
			return (ushort)((ushort)fontBuffer[position] | ((ushort)fontBuffer[position + 1] << 8));
		}

		/// <summary>
		/// Deserializes a CivFonts object.
		/// </summary>
		/// <param name="path">A path to the CivFonts xml</param>
		/// <returns>A deserialized CivFonts object</returns>
		public static GFonts Deserialize(string path, bool gzipped)
		{
			return Deserialize(path + (gzipped ? ".gz" : ""));
		}

		/// <summary>
		/// Deserializes a GeneOntology object.
		/// Assumes file is gzipped, if the filename ends with .gz
		/// </summary>
		/// <param name="path">A path to CivFonts xml</param>
		/// <returns>A deserialized CivFonts object</returns>
		public static GFonts Deserialize(string path)
		{
			Stream reader;

			if (path.EndsWith(".gz"))
			{
				reader = new GZipStream(new BufferedStream(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), 65536), CompressionMode.Decompress);
			}
			else
			{
				reader = new BufferedStream(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read), 65536);
			}

			GFonts oObject = Deserialize(reader);

			reader.Close();

			return oObject;
		}

		/// <summary>
		/// Deserializes a CivFonts object.
		/// </summary>
		/// <param name="reader">A stream to read the object from.</param>
		/// <returns>A deserialized CivFonts object.</returns>
		public static GFonts Deserialize(Stream reader)
		{
			XmlSerializer ser = new XmlSerializer(typeof(GFonts));
			object? obj = ser.Deserialize(reader);

			if (obj == null)
				throw new Exception("Can't deserialize object");

			GFonts newObj = (GFonts)obj;

			return newObj;
		}

		/// <summary>
		/// Serializes a CivFonts object.
		/// </summary>
		/// <param name="path">A path to serialize CivFonts to</param>
		public void Serialize(string path, bool gzipped)
		{
			Serialize(path + (gzipped ? ".gz" : ""));
		}

		/// <summary>
		/// Serializes a CivFonts object.
		/// Assumes file is gzipped, if the filename ends with .gz
		/// </summary>
		/// <param name="filePath">A path to a object xml file</param>
		public void Serialize(string filePath)
		{
			StreamWriter writer;

			if (filePath.EndsWith(".gz"))
			{
				writer = new StreamWriter(new GZipStream(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read), CompressionMode.Compress));
			}
			else
			{
				writer = new StreamWriter(new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.Read));
			}

			Serialize(writer);

			writer.Flush();
			writer.Close();
		}

		/// <summary>
		/// Serializes a CivFonts object.
		/// </summary>
		/// <param name="writer">A stream to serialize the object to.</param>
		public void Serialize(StreamWriter writer)
		{
			XmlSerializer ser = new XmlSerializer(typeof(GFonts));

			ser.Serialize(writer, this);
		}
	}
}
