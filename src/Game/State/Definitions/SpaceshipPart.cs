using OpenCivOne.Graphics;

namespace OpenCivOne
{
	public class SpaceshipPart
	{
		public string Name;
		public int Mass;
		public GRectangle Rectangle;

		public SpaceshipPart(string name, int mass, GRectangle rectangle)
		{
			this.Name = name;
			this.Mass = mass;
			this.Rectangle = rectangle;
		}
	}
}
