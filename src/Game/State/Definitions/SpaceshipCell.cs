using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenCiv1
{
	public class SpaceshipCell
	{
		public int X;
		public int Y;
		public int BitmapIndex;

		public SpaceshipCell(int x, int y, int bitmapIndex)
		{
			this.X = x;
			this.Y = y;
			this.BitmapIndex = bitmapIndex;
		}
	}
}
