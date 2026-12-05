using OpenCiv1.Graphics;

namespace OpenCiv1.UI
{
	public struct MouseEvent
	{
		public GPoint Position;
		public MouseButtonsEnum Buttons;

		public MouseEvent(GPoint position, MouseButtonsEnum buttons)
		{
			this.Position = position;
			this.Buttons = buttons;
		}
	}
}
