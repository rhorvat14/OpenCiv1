using OpenCivOne.Graphics;

namespace OpenCivOne
{
	public class SpaceshipPart
	{
		public int ID;
		public string Name;
		public int Mass;
		public GRectangle Rectangle;

		public SpaceshipPart(int id, string name, int mass, GRectangle rectangle)
		{
			this.ID = id;
			this.Name = name;
			this.Mass = mass;
			this.Rectangle = rectangle;
		}
	}
}
