using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenCivOne
{
	public class ImprovementDefinition
	{
		public int ID = -1;

		// Total size: 30 bytes
		public string Name = ""; // (24 bytes)
		public int Cost = 0;
		public int MaintenanceCost = 0;
		public TechnologyAdvanceEnum RequiredDiscovery = TechnologyAdvanceEnum.None;
		public TechnologyAdvanceEnum ObsoletesAfterDiscovery = TechnologyAdvanceEnum.None;

		public ImprovementDefinition()
		{ }

		public ImprovementDefinition(int id, string name, int cost, int maintenanceCost, TechnologyAdvanceEnum requiredDiscovery, TechnologyAdvanceEnum obsoletesAfterDiscovery)
		{
			this.ID = id;
			this.Name = name;
			this.Cost = cost;
			this.MaintenanceCost = maintenanceCost;
			this.RequiredDiscovery = requiredDiscovery;
			this.ObsoletesAfterDiscovery = obsoletesAfterDiscovery;
		}
	}
}
