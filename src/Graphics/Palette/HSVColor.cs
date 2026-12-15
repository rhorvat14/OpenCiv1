using Avalonia.Media;

[Serializable]
public class HSVColor
{
	private double _alpha = 1.0;
	private double _hue = 0.0;
	private double _saturation = 0.0;
	private double _value = 0.0;

	public HSVColor()
	{ }

	public HSVColor(HSVColor proto)
		: this(proto.Alpha, proto.Hue, proto.Saturation, proto.Value)
	{ }

	public HSVColor(double hue, double saturation, double value) : this(1.0, hue, saturation, value)
	{ }

	public HSVColor(double alpha, double hue, double saturation, double value)
	{
		this._alpha = Math.Max(0.0, Math.Min(alpha, 1.0));

		// normalize hue
		if (!double.IsNaN(hue) && !double.IsInfinity(hue))
		{
			if (hue < 0.0)
			{
				hue = 360.0 - (Math.Abs(hue) % 360.0);
			}
			else if (hue > 360.0)
			{
				hue = hue % 360.0;
			}
		}
		else
		{
			hue = 0.0;
		}
		this._hue = hue;

		this._saturation = Math.Max(0.0, Math.Min(saturation, 1.0));
		this._value = Math.Max(0.0, Math.Min(value, 1.0));
	}

	public static HSVColor FromColor(Color color)
	{
		return HSVColor.FromRGB(color.A, color.R, color.G, color.B);
	}

	public static HSVColor FromRGB(byte r, byte g, byte b)
	{
		return HSVColor.FromRGB(255, r, g, b);
	}
	public static HSVColor FromRGB(byte a, byte r, byte g, byte b)
	{
		// Normalize the RGB values by scaling them to be between 0 and 1
		double alpha = (double)a / 255.0;
		double red = (double)r / 255.0;
		double green = (double)g / 255.0;
		double blue = (double)b / 255.0;

		double minValue = Math.Min(red, Math.Min(green, blue));
		double maxValue = Math.Max(red, Math.Max(green, blue));
		double delta = maxValue - minValue;

		double h = 0.0;
		double s = 0.0;
		double v = maxValue; // value it between 0 and 1

		// Calculate the hue (in degrees of a circle, between 0 and 360)
		if (maxValue == red)
		{
			if (green >= blue)
			{
				if (delta == 0.0)
				{
					h = 0.0;
				}
				else
				{
					h = 60.0 * (green - blue) / delta;
				}
			}
			else
			{
				h = 60.0 * (green - blue) / delta + 360.0;
			}
		}
		else if (maxValue == green)
		{
			h = 60.0 * (blue - red) / delta + 120.0;
		}
		else
		{
			h = 60.0 * (red - green) / delta + 240.0;
		}

		// Calculate the saturation (between 0 and 1)
		if (maxValue == 0.0)
		{
			s = 0.0;
		}
		else
		{
			s = 1.0 - (minValue / maxValue);
		}

		// Return a color in the new color space
		return new HSVColor(alpha, h, s, v);
	}

	public Color ToColor()
	{
		double a = this._alpha;
		double r = 0.0;
		double g = 0.0;
		double b = 0.0;

		if (this._saturation == 0.0)
		{
			// If the saturation is 0, then all colors are the same.
			// (This is some flavor of gray.)
			r = this._value;
			g = this._value;
			b = this._value;
		}
		else
		{
			// Calculate the appropriate sector of a 6-part color wheel
			double sectorPos = this._hue / 60.0;
			int sectorNumber = Convert.ToInt32(Math.Floor(sectorPos));

			// Get the fractional part of the sector
			// (that is, how many degrees into the sector you are)
			double fractionalSector = sectorPos - sectorNumber;

			// Calculate values for the three axes of the color
			double p = this._value * (1.0 - this._saturation);
			double q = this._value * (1.0 - (this._saturation * fractionalSector));
			double t = this._value * (1.0 - (this._saturation * (1.0 - fractionalSector)));

			// Assign the fractional colors to red, green, and blue
			// components based on the sector the angle is in
			switch (sectorNumber)
			{
				case 0:
				case 6:
					r = this._value;
					g = t;
					b = p;
					break;
				case 1:
					r = q;
					g = this._value;
					b = p;
					break;
				case 2:
					r = p;
					g = this._value;
					b = t;
					break;
				case 3:
					r = p;
					g = q;
					b = this._value;
					break;
				case 4:
					r = t;
					g = p;
					b = this._value;
					break;
				case 5:
					r = this._value;
					g = p;
					b = q;
					break;
			}
		}

		// Scale the alpha, red, green, and blue values to be between 0 and 255
		a *= 255.0;
		r *= 255.0;
		g *= 255.0;
		b *= 255.0;

		// Return a color in the new color space
		return Color.FromArgb(Convert.ToByte(Math.Round(a, MidpointRounding.AwayFromZero)),
			Convert.ToByte(Math.Round(r, MidpointRounding.AwayFromZero)),
			Convert.ToByte(Math.Round(g, MidpointRounding.AwayFromZero)),
			Convert.ToByte(Math.Round(b, MidpointRounding.AwayFromZero)));
	}

	public double Alpha
	{
		get
		{
			return this._alpha;
		}
		set
		{
			this._alpha = Math.Max(0.0, Math.Min(value, 1.0));
		}
	}

	public double Hue
	{
		get
		{
			return this._hue;
		}
		set
		{
			this._hue = value;

			// normalize hue
			if (!double.IsNaN(this._hue) && !double.IsInfinity(this._hue))
			{
				if (this._hue < 0.0)
				{
					this._hue = 360.0 - (Math.Abs(this._hue) % 360.0);
				}
				else if (this._hue > 360.0)
				{
					this._hue = this._hue % 360.0;
				}
			}
			else
			{
				this._hue = 0.0;
			}
		}
	}

	public double Saturation
	{
		get
		{
			return this._saturation;
		}
		set
		{
			this._saturation = Math.Max(0.0, Math.Min(value, 1.0));
		}
	}

	public double Value
	{
		get
		{
			return this._value;
		}
		set
		{
			this._value = Math.Max(0.0, Math.Min(value, 1.0));
		}
	}

	public override string ToString()
	{
		return $"{{A: {this._alpha}, H: {this._hue}, S: {this._saturation}, V: {this._value}}}";
	}
}
