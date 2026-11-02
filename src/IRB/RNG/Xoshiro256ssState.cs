using System.Xml.Serialization;

namespace IRB.RNG
{
	public class Xoshiro256ssState
	{
		private ulong[] _state = new ulong[4]; // Array for the state

		public Xoshiro256ssState() { }

		public Xoshiro256ssState(ulong seed)
		{
			do
			{
				ulong seed1 = seed;

				for (int i = 0; i < 4; i++)
				{
					_state[i] = Mix64(ref seed1);
				}

				seed++;
			}
			while ((_state[0] | _state[1] | _state[2] | _state[3]) == 0);
		}

		private ulong Mix64(ref ulong seed)
		{
			ulong result = (seed += 0x9E3779B97F4A7C15);
			result = (result ^ (result >> 30)) * 0xBF58476D1CE4E5B9;
			result = (result ^ (result >> 27)) * 0x94D049BB133111EB;

			return result ^ (result >> 31);
		}

		[XmlArray]
		public ulong[] State { get => _state; set => _state = value; }
	}
}