using System.Xml.Serialization;

namespace IRB.RNG
{
	public class MT19937State
	{
		private uint[] _matrix; // Array for the state vector
		private int _matrixIndex; // matrixIndex == matrixLength + 1 means matrix[matrixLength] is not initialized

		public MT19937State()
		{
			this._matrix = new uint[1];
			this._matrixIndex = 1;
		}

		internal MT19937State(int matrixLength)
		{
			this._matrix = new uint[matrixLength];
			this._matrixIndex = matrixLength + 1;
		}

		[XmlArray]
		public uint[] Matrix { get => _matrix; set => _matrix = value; }

		public int MatrixIndex { get => _matrixIndex; set => _matrixIndex = value; }
	}
}