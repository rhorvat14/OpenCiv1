using System;

namespace OpenCiv1.Graphics
{
	[Serializable]
	public class GFontChar
	{
		private int _width = 8;
		private int _height = 8;
		private int[][] bitmaps;

		public GFontChar()
		{
			this.bitmaps = new int[this._height][];

			for (int i = 0; i < _height; i++)
			{
				this.bitmaps[i] = new int[this._width];

				for (int j = 0; j < this._width; j++)
				{
					this.bitmaps[i][j] = 0;
				}
			}
		}

		public int Width
		{
			get { return this._width; }
			set { this._width = value; }
		}

		public int Height
		{
			get { return this._height; }
			set { this._height = value; }
		}

		public int[][] Bitmap
		{
			get { return this.bitmaps; }
			set { this.bitmaps = value; }
		}
	}
}
