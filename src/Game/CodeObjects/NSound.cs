namespace OpenCiv1
{
	public class NSound
	{
		private OpenCiv1Game parent;
		private int bufferPosition = 0;

		public NSound(OpenCiv1Game parent)
		{
			this.parent = parent;
		}

		/// <summary>
		/// Initializes the sound engine
		/// </summary>
		/// <returns></returns>
		public int InitSoundEngine()
		{
			bufferPosition = 0;

			return 0;
		}

		/// <summary>
		/// Used for a sound decoding
		/// </summary>
		/// <returns></returns>
		public int SoundWorker()
		{
			bufferPosition++;
			
			return 0;
		}

		/// <summary>
		/// Used for a fast sound decoding
		/// </summary>
		public void FastSoundWorker()
		{
		}

		/// <summary>
		/// Gets the sound buffer position
		/// </summary>
		/// <returns></returns>
		public int SoundTimer()
		{
			return bufferPosition;
		}

		/// <summary>
		/// Plays the tune
		/// </summary>
		/// <param name="tune"></param>
		/// <param name="param2"></param>
		public void PlayTune(short tune, ushort param2)
		{
			bufferPosition = 0;
		}

		/// <summary>
		/// Closes the sound engine
		/// </summary>
		/// <returns></returns>
		public int CloseSoundEngine()
		{
			return 0;
		}
	}
}
