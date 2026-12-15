using Avalonia.Media;
using IRB.Collections.Generic;
using IRB.RNG;
using OpenCiv1.Resources;
using OpenCiv1.UI;
using System.IO.Compression;

namespace OpenCiv1.Graphics
{
	public class GDriver
	{
		private OpenCiv1Game parent;

		private BDictionary<int, GBitmap> screens = new BDictionary<int, GBitmap>();
		private int nextBitmapID = 0xb000;
		private BDictionary<int, GBitmap> bitmaps = new BDictionary<int, GBitmap>();
		private GFonts fonts;

		public GDriver(OpenCiv1Game parent)
		{
			this.parent = parent;

			this.screens.Add(0, new GBitmap()); // Main screen

			byte[] fonts = CommonResources.Fonts_xml;

			Stream fonts1 = new GZipStream(new MemoryStream(fonts), CompressionMode.Decompress);
			//Stream fonts1 = new MemoryStream(fonts);
			this.fonts = GFonts.Deserialize(fonts1);

			fonts1.Close();
			
			//Stream writer = new GZipStream(new FileStream("Fonts.xml.gz", FileMode.Create), CompressionMode.Compress);
			//writer.Write(fonts, 0, fonts.Length);
			//writer.Flush();
			//writer.Close();
		}

		#region Properties
		public BDictionary<int, GBitmap> Screens
		{
			get { return this.screens; }
		}

		public BDictionary<int, GBitmap> Bitmaps
		{
			get { return this.bitmaps; }
		}
		#endregion

		#region Memory and Initialization functions
		public void AllocateScreen(int screenID)
		{
			if (!this.screens.ContainsKey(screenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap bitmap = new GBitmap();
					bitmap.Visible = false; // additional screens are not shown by default
					this.screens.Add(screenID, bitmap);
				}
			}
		}

		/// <summary>
		/// Free bitmap resource, shows Memory error dialog if an error happens
		/// </summary>
		/// <param name="bitmapID"></param>
		/// <param name="text"></param>
		public void FreeResource(int bitmapID, string text)
		{
			// ignore unallocated bitmaps
			if (bitmapID != 0)
			{
				// Instruction address 0x2dc4:0x0529, size: 5
				if (this.parent.Graphics.Bitmaps.ContainsKey(bitmapID))
				{
					this.parent.Graphics.Bitmaps.RemoveByKey(bitmapID);
				}
				else
				{
					if (string.IsNullOrEmpty(text))
					{
						MessageBox.Show("Unspecified memory error", "Memory error", MessageBoxIcon.Error, MessageBoxButtons.OK);
					}
					else
					{
						MessageBox.Show(text, "Memory error", MessageBoxIcon.Error, MessageBoxButtons.OK);
					}
				}
			}
		}
		#endregion

		#region Palette functions
		public void SetPaletteColor(byte index, Color color)
		{
			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				// set colors to all planes, as this is what original code does
				for (int i = 0; i < this.screens.Count; i++)
				{
					this.screens[i].Value.SetPaletteColor(index, color);
				}
			}
		}

		public void SetPaletteFromBitmap(GBitmap bitmap)
		{
			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				// set colors to all planes, as this is what original code does
				for (int i = 0; i < this.screens.Count; i++)
				{
					this.screens[i].Value.SetPaletteFromBitmap(bitmap);
				}
			}
		}

		public Color GetPaletteColor(byte index)
		{
			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				// set colors to all planes, as this is what original code does
				if (this.screens.Count > 0)
				{
					return this.screens[0].Value.GetPaletteColor(index);
				}
			}

			return Color.FromUInt32(0);
		}

		public void SetColorsFromColorStruct(byte[] colorStruct)
		{
			int structPosition = 0;

			if (colorStruct[structPosition] == 0x4d && colorStruct[structPosition + 1] == 0x30)
			{
				int fromIndex = colorStruct[structPosition + 4];
				int toIndex = colorStruct[structPosition + 5];
				int colorCount = (toIndex - fromIndex) + 1;
				structPosition += 6;

				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					Color[] colors = new Color[colorCount];

					for (int i = 0; i < colorCount; i++)
					{
						colors[i] = GBitmap.Color18ToColor(colorStruct[structPosition + (i * 3)],
							colorStruct[structPosition + (i * 3) + 1], colorStruct[structPosition + (i * 3) + 2]);
					}

					// set colors to all screens, as this is what original code does
					for (int i = 0; i < this.screens.Count; i++)
					{
						this.screens[i].Value.SetPaletteFromColorArray(colors, fromIndex, fromIndex, colorCount);
					}
				}
			}
		}
		#endregion

		#region Drawing functions
		public void DrawScreenToScreen0WithEffect(int screenID)
		{
			if (this.parent.GlobalPreferences.Debug.FastMode)
			{
				DrawScreenToScreen0(screenID);
			}
			else
			{
				// this is either random fade in image, or a scrolling from right to left
				if (screenID != 0)
				{
					if (this.screens.ContainsKey(screenID))
					{
						MT19937 rng = new MT19937();
						GBitmap screen0 = this.screens.GetValueByKey(0);
						GBitmap newScreen = this.screens.GetValueByKey(screenID);
						bool[,] pixels = new bool[newScreen.Width, newScreen.Height];

						for (int i = 0; i < newScreen.Width; i++)
						{
							for (int j = 0; j < newScreen.Height; j++)
							{
								pixels[i, j] = false;
							}
						}

						int totalPixelCount = 0;
						int pixelCount = newScreen.Width * newScreen.Height;

						while (totalPixelCount < pixelCount)
						{
							// draw it in batches, because of the slow timer
							lock (OpenCiv1Game.KeyboardAndMouseLock)
							{
								for (int k = 0; k < 80 && totalPixelCount < pixelCount; k++)
								{
									int x = rng.Next(newScreen.Width);
									int y = rng.Next(newScreen.Height);

									while (pixels[x, y])
									{
										x = rng.Next(newScreen.Width);
										y = rng.Next(newScreen.Height);
									}

									pixels[x, y] = true;
									totalPixelCount++;
									screen0.SetPixel(x, y, newScreen.GetPixel(x, y));
								}
							}

							if (this.parent.kbhit() != 0 || this.parent.PeekMouseEvent().Buttons != MouseButtonsEnum.None)
							{
								screen0.DrawBitmap(newScreen);
								break;
							}

							Thread.Sleep(1);
						}
					}
					else
					{
						throw new Exception($"The screen {screenID} is not allocated");
					}
				}
			}
		}

		public void DrawScreenToScreen0(int screenID)
		{
			if (screenID != 0)
			{
				if (this.screens.ContainsKey(screenID))
				{
					GBitmap screen0 = this.screens.GetValueByKey(0);
					GBitmap newScreen = this.screens.GetValueByKey(screenID);

					lock (OpenCiv1Game.KeyboardAndMouseLock)
					{
						screen0.DrawBitmap(newScreen);
					}
				}
				else
				{
					throw new Exception($"The screen {screenID} is not allocated");
				}
			}
		}

		public void DrawImage(CRectangle srcRect, int xFrom, int yFrom, int width, int height, CRectangle dstRect, int xTo, int yTo)
		{
			int xOffsetFrom = srcRect.Left + xFrom;
			int yOffsetFrom = srcRect.Top + yFrom;
			int xOffsetTo = dstRect.Left + xTo;
			int yOffsetTo = dstRect.Top + yTo;

			if (this.screens.ContainsKey(srcRect.ScreenID))
			{
				GBitmap srcBitmap = this.screens.GetValueByKey(srcRect.ScreenID);

				if (this.screens.ContainsKey(dstRect.ScreenID))
				{
					lock (OpenCiv1Game.KeyboardAndMouseLock)
					{
						GBitmap destBitmap = this.screens.GetValueByKey(dstRect.ScreenID);

						destBitmap.DrawBitmap(xOffsetTo, yOffsetTo, srcBitmap, new GRectangle(xOffsetFrom, yOffsetFrom, width, height), false);
					}
				}
				else
				{
					throw new Exception($"The screen {dstRect.ScreenID} is not allocated");
				}
			}
			else
			{
				throw new Exception($"The screen {srcRect.ScreenID} is not allocated");
			}
		}

		public int BitmapToBitmap(GBitmap bitmap, int x, int y, int width, int height)
		{
			int newBitmapID = -1;

			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				GBitmap newBitmap = new GBitmap(width, height);
				GRectangle rect = new GRectangle(x, y, width, height);
				newBitmapID = this.nextBitmapID;

				bitmap.CopyPalette(newBitmap);

				newBitmap.DrawBitmap(0, 0, bitmap, rect, false);

				this.bitmaps.Add(newBitmapID, newBitmap);

				this.nextBitmapID++;
			}

			return newBitmapID;
		}

		public int ScreenToBitmap(int screenID, int x, int y, int width, int height)
		{
			int newBitmapID = -1;

			if (this.screens.ContainsKey(screenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(screenID);
					GBitmap bitmap = new GBitmap(width, height);
					GRectangle rect = new GRectangle(x, y, width, height);
					newBitmapID = this.nextBitmapID;

					screen.CopyPalette(bitmap);

					bitmap.DrawBitmap(0, 0, screen, rect, false);

					this.bitmaps.Add(newBitmapID, bitmap);

					//bitmap.Bitmap.SaveToPIC($"Bitmaps{Path.DirectorySeparatorChar}Image_{this.iNextBitmapID:x4}.png", ImageFormat.Png);

					this.nextBitmapID++;
				}
			}
			else
			{
				throw new Exception($"The screen {screenID} is not allocated");
			}

			return newBitmapID;
		}

		public void DrawBitmapToScreen(CRectangle rect, int x, int y, int bitmapID)
		{
			if (this.screens.ContainsKey(rect.ScreenID))
			{
				if (this.bitmaps.ContainsKey(bitmapID))
				{
					lock (OpenCiv1Game.KeyboardAndMouseLock)
					{
						GBitmap screen = this.screens.GetValueByKey(rect.ScreenID);
						GBitmap bitmap = this.bitmaps.GetValueByKey(bitmapID);

						screen.DrawBitmap(rect.Left + x, rect.Top + y, bitmap, true);
					}
				}
				else
				{
					throw new Exception($"The bitmap {bitmapID} is not allocated");
				}
			}
			else
			{
				throw new Exception($"The screen {rect.ScreenID} is not allocated");
			}
		}

		public void DrawBitmapToScreen(CRectangle rect, int x, int y, GBitmap bitmap)
		{
			if (this.screens.ContainsKey(rect.ScreenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(rect.ScreenID);

					screen.DrawBitmap(rect.Left + x, rect.Top + y, bitmap, true);
				}
			}
			else
			{
				throw new Exception($"The screen {rect.ScreenID} is not allocated");
			}
		}

		public void DrawBitmapToScreen(GBitmap bitmap, int xFrom, int yFrom, int width, int height, CRectangle dstRect, int xTo, int yTo)
		{
			if (this.screens.ContainsKey(dstRect.ScreenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(dstRect.ScreenID);

					screen.DrawBitmap(dstRect.Left + xTo, dstRect.Top + yTo, bitmap, new GRectangle(xFrom, yFrom, width, height), false);
				}
			}
			else
			{
				throw new Exception($"The screen {dstRect.ScreenID} is not allocated");
			}
		}

		public int LoadIcon(string filename)
		{
			byte[] palette;
			GBitmap? bitmap = GBitmap.FromPICFile($"{OpenCiv1Game.ResourcePath}{filename}", out palette, true);
			int bitmapID = -1;

			if (bitmap != null)
			{
				this.bitmaps.Add(this.nextBitmapID, bitmap);

				bitmapID = this.nextBitmapID;
				this.nextBitmapID++;
			}

			return bitmapID;
		}

		public byte GetPixel(int screenID, int x, int y)
		{
			if (this.screens.ContainsKey(screenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					return this.screens.GetValueByKey(screenID).GetPixel(x, y);
				}
			}
			else
			{
				throw new Exception($"The screen {screenID} is not allocated");
			}
		}

		public void SetPixel(int screenID, int x, int y, byte frontColor)
		{
			SetPixel(screenID, x, y, frontColor, 0);
		}

		public void SetPixel(int screenID, int x, int y, byte frontColor, byte pixelMode)
		{
			if (this.screens.ContainsKey(screenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(screenID);

					screen.SetPixel(x, y, frontColor, (PixelWriteModeEnum)pixelMode);
				}
			}
			else
			{
				throw new Exception($"The screen {screenID} is not allocated");
			}
		}

		public void DrawLine(CRectangle rect, int x1, int y1, int x2, int y2, ushort mode)
		{
			if (this.screens.ContainsKey(rect.ScreenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(rect.ScreenID);

					x1 += rect.Left;
					y1 += rect.Top;
					x2 += rect.Left;
					y2 += rect.Top;

					screen.DrawLine(x1, y1, x2, y2, (byte)(mode & 0xff), (PixelWriteModeEnum)((mode & 0xff00) >> 8));
				}
			}
			else
			{
				throw new Exception($"The screen {rect.ScreenID} is not allocated");
			}
		}

		public void FillRectangle(int screenID, GRectangle rect, byte frontColor, byte pixelMode)
		{
			if (this.screens.ContainsKey(screenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					this.screens.GetValueByKey(screenID).FillRectangle(rect, frontColor, (PixelWriteModeEnum)pixelMode);
				}
			}
			else
			{
				throw new Exception($"The screen {screenID} is not allocated");
			}
		}

		public void ReplaceColor(CRectangle rect, int x, int y, int width, int height, byte oldColor, byte newColor)
		{
			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				int left = rect.Left + x;
				int top = rect.Top + y;

				if (this.screens.ContainsKey(rect.ScreenID))
				{
					this.screens.GetValueByKey(rect.ScreenID).ReplaceColor(new GRectangle(left, top, width, height), oldColor, newColor);
				}
				else
				{
					throw new Exception($"The screen {rect.ScreenID} is not allocated");
				}
			}
		}
		#endregion

		#region Fonts
		public int GetCharWidth(int fontID, byte ch)
		{
			return GetDrawStringSize(fontID, new string((char)ch, 1)).Width;
		}

		public int GetCharWidth(int fontID, char ch)
		{
			return GetDrawStringSize(fontID, new string(ch, 1)).Width;
		}

		public GSize GetDrawStringSize(int fontID, string text)
		{
			int width = 0;
			int height = 0;

			if (!this.fonts.ContainsKey(fontID))
			{
				fontID = 1; // default font
			}

			GFont font = this.fonts.GetValueByKey(fontID);

			for (int i = 0; i < text.Length; i++)
			{
				char ch = text[i];
				GFontChar fontCh;

				//if (i > 0)
				width += font.CharacterWidthSpacing;

				if (font.Characters.ContainsKey(ch))
				{
					fontCh = font.Characters.GetValueByKey(ch);
				}
				else
				{
					// unknown char, use '?'
					fontCh = font.Characters.GetValueByKey('?');
				}
				width += fontCh.Width;
				height = Math.Max(height, fontCh.Height + font.LineSpacing);
			}

			return new GSize(width, height);
		}

		public int GetTextHeight(int fontID)
		{
			return GetDrawStringSize(fontID, "?").Height;
		}

		public void DrawString(CRectangle rect, int x, int y, string text)
		{
			if (!this.fonts.ContainsKey(rect.FontID))
			{
				rect.FontID = 1; // default font
			}

			GFont font = this.fonts.GetValueByKey(rect.FontID);

			if (this.screens.ContainsKey(rect.ScreenID))
			{
				lock (OpenCiv1Game.KeyboardAndMouseLock)
				{
					GBitmap screen = this.screens.GetValueByKey(rect.ScreenID);
					GRectangle rect1 = new GRectangle(rect.Left + x, rect.Top + y, rect.Width, rect.Height);

					screen.DrawString(text, font, rect1, rect.FrontColor, rect.BackColor, (PixelWriteModeEnum)rect.PixelMode);
				}
			}
			else
			{
				throw new Exception($"The screen {rect.ScreenID} is not allocated");
			}
		}
		#endregion
	}
}
