using System;
using OpenCiv1.Graphics;

namespace OpenCiv1
{
	/// <summary>
	/// Image loading functions - RLE and LZW compression was used
	/// </summary>
	public class ImageTools
	{
		private OpenCiv1Game parent;

		public ImageTools(OpenCiv1Game parent)
		{
			this.parent = parent;
		}

		#region New Image loading functions
		/// <summary>
		/// Loads and .pic or .map Image from given filename
		/// </summary>
		/// <param name="screenID"></param>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="filenamePtr"></param>
		/// <exception cref="Exception"></exception>
		public void F0_2fa1_01a2_LoadBitmapOrPalette(int screenID, int x, int y, string filename, bool applyPalette)
		{
			byte[] palette;

			F0_2fa1_01a2_LoadBitmapOrPalette(screenID, x, y, filename, out palette);

			if (applyPalette)
			{
				this.parent.Graphics.SetColorsFromColorStruct(palette);
			}
		}

		/// <summary>
		/// Loads and .pic or .map Image from given filename with optional palette data
		/// </summary>
		/// <param name="screenID"></param>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="filename"></param>
		/// <param name="palette"></param>
		/// <exception cref="Exception"></exception>
		public void F0_2fa1_01a2_LoadBitmapOrPalette(int screenID, int x, int y, string filename, out byte[] palette)
		{
			string filename1 = OpenCiv1Game.ResourcePath + OpenCiv1Game.GetDOSFileName(filename);

			//this.CPU.Log.EnterBlock($"F0_2fa1_01a2_LoadBitmapOrPalette(0x{screenID:x4}, 0x{xPos:x4}, 0x{yPos:x4}, '{filename1}')");

			if (screenID >= 0 && (Path.GetExtension(filename1).Equals(".pic", StringComparison.InvariantCultureIgnoreCase) ||
				Path.GetExtension(filename1).Equals(".map", StringComparison.InvariantCultureIgnoreCase)))
			{
				if (this.parent.Graphics.Screens.ContainsKey(screenID))
				{
					this.parent.Graphics.Screens.GetValueByKey(screenID).LoadPIC(filename1, x, y, out palette);
				}
				else
				{
					throw new Exception($"The page {screenID} is not allocated");
				}
			}
			else
			{
				GBitmap.ReadPaletteFromPICFile(filename1, out palette);
			}
		}

		/// <summary>
		/// Loads an Bitmap (Icon) from given image filename
		/// </summary>
		/// <param name="filenamePtr"></param>
		public int F0_2fa1_044c_LoadIcon(string filename)
		{
			return this.parent.Graphics.LoadIcon(filename);
		}
		#endregion
	}
}
