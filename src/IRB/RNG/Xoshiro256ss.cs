namespace IRB.RNG
{
	/// <summary>
	/// xoshiro256** (Xoshiro256StarStar) pseudorandom number generator
	/// 
	/// xoshiro256** uses multiplication rather than addition in its output function.
	/// It is worth noting, however, that the output function is invertible, allowing the underlying state to be trivially uncovered.
	/// 
	/// Xorshift random number generators, also called shift-register generators, are a class of pseudorandom number generators that were invented by George Marsaglia.
	/// 
	/// <license>
	///		MIT
	/// 
	/// Authors:
	///		- George Marsaglia
	/// 	- Rajko Horvat (https://codeberg.com/rhorvat), C# version, 2026
	/// </license>
	/// </summary>
	public class Xoshiro256ss
	{
		private Xoshiro256ssState _state;
		private const double doubleMultiplier = 1.0 / ulong.MaxValue;

		public Xoshiro256ss() : this((uint)Environment.TickCount)
		{ }

		/// <summary>
		/// Initializes state with a seed
		/// </summary>
		/// <param name="seed"></param>
		public Xoshiro256ss(ulong seed)
		{
			this._state = new Xoshiro256ssState(seed);
		}

		private ulong Rol64(ulong x, int k)
		{
			return (x << k) | (x >> (64 - k));
		}

		private ulong InternalSample()
		{
			ulong result = Rol64(_state.State[1] * 5, 7) * 9;
			ulong t = _state.State[1] << 17;

			_state.State[2] ^= _state.State[0];
			_state.State[3] ^= _state.State[1];
			_state.State[1] ^= _state.State[2];
			_state.State[0] ^= _state.State[3];

			_state.State[2] ^= t;
			_state.State[3] = Rol64(_state.State[3], 45);

			return result;
		}

		public virtual uint NextUint32()
		{
			return (uint)(this.InternalSample() & 0xffffffff);
		}

		public virtual ulong NextUint64()
		{
			return this.InternalSample();
		}

		public virtual int NextInt32()
		{
			return (int)((this.InternalSample() & 0xffffffff) >> 1);
		}

		public virtual long NextInt64()
		{
			return (long)(this.InternalSample() >> 1);
		}

		/// <summary>
		/// Generates a random number on [0, maxValue) interval
		/// </summary>
		/// <param name="maxValue"></param>
		/// <returns></returns>
		/// <exception cref="ArgumentOutOfRangeException"></exception>
		public virtual int NextInt32(int maxValue)
		{
			return (int)((int)((this.InternalSample() & 0xffffffff) >> 1) % maxValue);
		}

		/// <summary>
		/// Generates a random number on [0, maxValue) interval
		/// </summary>
		/// <param name="maxValue"></param>
		/// <returns></returns>
		/// <exception cref="ArgumentOutOfRangeException"></exception>
		public virtual long NextInt64(long maxValue)
		{
			return (long)((long)(this.InternalSample() >> 1) % maxValue);
		}

		/// <summary>
		/// Generates a random number on [minValue, maxValue] interval
		/// </summary>
		/// <param name="minValue"></param>
		/// <param name="maxValue"></param>
		/// <returns></returns>
		/// <exception cref="ArgumentOutOfRangeException"></exception>
		public virtual long NextInt64(long minValue, long maxValue)
		{
			if (minValue > maxValue)
			{
				throw new ArgumentOutOfRangeException("minValue", "'minValue' cannot be greater than 'maxValue'.");
			}

			long num = maxValue - minValue;

			return (((long)(this.InternalSample() >> 1) % (num + 1)) + minValue);
		}

		/// <summary>
		/// Generates a random number on [minValue, maxValue] interval
		/// </summary>
		/// <param name="minValue"></param>
		/// <param name="maxValue"></param>
		/// <returns></returns>
		/// <exception cref="ArgumentOutOfRangeException"></exception>
		public virtual int NextInt32(int minValue, int maxValue)
		{
			if (minValue > maxValue)
			{
				throw new ArgumentOutOfRangeException("minValue", "'minValue' cannot be greater than 'maxValue'.");
			}

			int num = maxValue - minValue;

			return (((int)((this.InternalSample() & 0xffffffff) >> 1) % (num + 1)) + minValue);
		}

		public virtual void NextBytes(byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			for (int i = 0; i < buffer.Length; i++)
			{
				// (this.InternalSample() & 0xff) is the same, but faster than (this.InternalSample() % 0x100)
				buffer[i] = (byte)(this.InternalSample() & 0xff);
			}
		}

		/// <summary>
		/// Generates a random number on [0,1) real interval
		/// </summary>
		/// <returns></returns>
		public virtual double NextDouble()
		{
			return this.Sample();
		}

		/// <summary>
		/// Generates a random number on [0,1) real interval
		/// </summary>
		/// <returns></returns>
		protected virtual double Sample()
		{
			return (this.InternalSample() * doubleMultiplier);
		}

		public Xoshiro256ssState State { get => this._state; set => this._state = value; }
	}
}