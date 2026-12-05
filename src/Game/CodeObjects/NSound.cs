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
		/// ?
		/// </summary>
		/// <returns></returns>
		public int F0_0000_0048_InitSound()
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_0048_InitSound'(Cdecl, Far) at 0x0000:0x0048");

			// function body
			bufferPosition = 0;

			return 0;
		}

		/// <summary>
		/// ?
		/// </summary>
		/// <returns></returns>
		public int F0_0000_0055_SoundWorker()
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_0055_SoundWorker'(Cdecl, Far) at 0x0000:0x0055");

			// function body
			bufferPosition++;
			
			return 0;
		}

		/// <summary>
		/// ?
		/// </summary>
		public void F0_0000_005c_FastSoundWorker()
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_005c_FastSoundWorker'(Cdecl, Far) at 0x0000:0x005c");

			// function body
		}

		/// <summary>
		/// ?
		/// </summary>
		/// <returns></returns>
		public int F0_0000_005d_SoundTimer()
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_005d_SoundTimer'(Cdecl, Far) at 0x0000:0x005d");

			// function body
			return bufferPosition;
		}

		/// <summary>
		/// ?
		/// </summary>
		/// <param name="tune"></param>
		/// <param name="param2"></param>
		public void F0_0000_0062_PlayTune(short tune, ushort param2)
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_0062_PlayTune'(Cdecl, Far) at 0x0000:0x0062");

			// function body
			bufferPosition = 0;
		}

		/// <summary>
		/// ?
		/// </summary>
		/// <returns></returns>
		public int F0_0000_006a_CloseSound()
		{
			//this.oCPU.Log.EnterBlock("'F0_0000_006a_CloseSound'(Cdecl, Far) at 0x0000:0x006a");

			// function body
			return 0;
		}
	}
}
