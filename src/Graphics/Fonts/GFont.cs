using System;
using IRB.Collections.Generic;

namespace OpenCiv1.Graphics
{
	[Serializable]
	public class GFont
	{
		private BDictionary<char, GFontChar> _characters = new BDictionary<char, GFontChar>();
		private int _characterWidthSpacing = 1;
		private int _lineSpacing = 1;

		public GFont()
		{ }

		public int LineSpacing
		{
			get { return this._lineSpacing; }
			set { this._lineSpacing = value; }
		}

		public int CharacterWidthSpacing
		{
			get { return this._characterWidthSpacing; }
			set { this._characterWidthSpacing = value; }
		}

		public BDictionary<char, GFontChar> Characters
		{
			get { return this._characters; }
		}
	}
}
