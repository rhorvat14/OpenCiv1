using OpenCiv1.Graphics;

namespace OpenCiv1
{
	/// <summary>
	/// This class encapsulates new GoTo algorithm.
	/// The old Goto Algorithm is included for archival purposes. It is unreliable and produces array index out of bounds often.
	/// </summary>
	public class UnitGoTo
	{
		private OpenCiv1Game parent;
		private GameData gameData;

		#region Old unfixable GoTo algorithm
		public int[] Arr_6594_PathX = new int[256];
		public int[] Arr_6694_PathY = new int[256];
		public int Var_6794 = 0;
		public int Var_6796_LastDestinationX = 0;
		public int Var_6798_LastDestinationY = 0;
		public int[,] Arr_b780 = new int[16, 16];
		public int[,] Arr_d816 = new int[20, 13]; // Divided by 4
		public int[,] Arr_db44_LandPath = new int[20, 13]; // Divided by 4
		public int[,] Arr_7f38_WaterPath = new int[20, 13]; // Divided by 4
		#endregion

		public UnitGoTo(OpenCiv1Game parent)
		{
			this.parent = parent;
			this.gameData = parent.GameData;

			#region Old unfixable GoTo algorithm
			// Ensure that all arrays contain zero value initially

			for (int i = 0; i < this.Arr_6594_PathX.Length; i++)
			{
				this.Arr_6594_PathX[i] = 0;
			}

			for (int i = 0; i < this.Arr_6694_PathY.Length; i++)
			{
				this.Arr_6694_PathY[i] = 0;
			}

			for (int i = 0; i < this.Arr_db44_LandPath.GetLength(0); i++)
			{
				for (int j = 0; j < this.Arr_db44_LandPath.GetLength(1); j++)
				{
					this.Arr_db44_LandPath[i, j] = 0;
				}
			}

			for (int i = 0; i < this.Arr_7f38_WaterPath.GetLength(0); i++)
			{
				for (int j = 0; j < this.Arr_7f38_WaterPath.GetLength(1); j++)
				{
					this.Arr_7f38_WaterPath[i, j] = 0;
				}
			}

			for (int i = 0; i < this.Arr_b780.GetLength(0); i++)
			{
				for (int j = 0; j < this.Arr_b780.GetLength(1); j++)
				{
					this.Arr_b780[i, j] = 0;
				}
			}

			for (int i = 0; i < this.Arr_d816.GetLength(0); i++)
			{
				for (int j = 0; j < this.Arr_d816.GetLength(1); j++)
				{
					this.Arr_d816[i, j] = 0;
				}
			}
			#endregion
		}

		/// <summary>
		/// Gets the next position that this unit should move to
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		/// <returns></returns>
		public int GetNextGoToMove(int playerID, int unitID)
		{
			Unit unit;

			if (playerID > 0 && (this.parent.GameData.ActiveCivilizations & (1 << playerID)) != 0 && unitID >= 0 && unitID < 128 &&
				(unit = this.parent.GameData.Players[playerID].Units[unitID]).UnitType != UnitTypeEnum.None)
			{
				unit.PlayerID = (short)playerID;

				return GetNextGoToMove(unit, true);
			}

			return -1;
		}

		/// <summary>
		/// Gets the next position that this unit should move to
		/// </summary>
		public int GetNextGoToMove(Unit unit, bool testVisibility)
		{
			int direction = -1;

			if (this.parent.MapManagement.ValidateMapCoordinates(unit.GoToDestination) && unit.Position != unit.GoToDestination)
			{
				GPoint? newPos = (unit.GoToPath.Count == 0) ? null : unit.GoToPath.Pop();

				if (newPos == null && unit.GoToDestination != OpenCiv1Game.InvalidPosition)
				{
					// We have changed unit destination, recompute unit path
					this.FindGoToPath(unit, testVisibility);

					newPos = (unit.GoToPath.Count == 0) ? null : unit.GoToPath.Pop();
				}

				if (newPos == null)
				{
					// We couldn't find a path for a destination
					unit.GoToDestination = OpenCiv1Game.InvalidPosition;
				}
				else
				{
					// !!! Possible improvement, recompute unit path if, for example, a road or railroad was encountered
					direction = this.parent.MapManagement.GetMoveDirection(this.parent.MapManagement.GetDistanceOffset(unit.Position, newPos!.Value));

					if (direction > 8)
					{
						// A stored path goes stale when the unit did not move along it, for example when its
						// move was blocked or it ran out of moves!
						// !!! Note: This should never happen because code erases current path with Unit.GoToNextDirection = -1 so the path should never go beyond ring 1
						//throw new Exception("Error in GoTo algorithm!");

						// Invalidate stale path
						unit.GoToPath.Clear();

						return GetNextGoToMove(unit, testVisibility);
					}
				}
			}
			else
			{
				// When the destination is not valid or the position equals go to position
				unit.GoToDestination = OpenCiv1Game.InvalidPosition;
			}

			unit.GoToNextDirection = (short)direction;

			return direction;
		}

		/// <summary>
		/// Validates if the given destination coordinates are reachable for a given unit movement type
		/// </summary>
		/// <param name="src"></param>
		/// <param name="dest"></param>
		/// <param name="movementType"></param>
		/// <param name="maxMoves"></param>
		/// <returns></returns>
		public int GetGoToDistance(int srcX, int srcY, int dstX, int dstY, UnitMovementTypeEnum movementType, int maxMoves)
		{
			return GetGoToDistance(new GPoint(srcX, srcY), new GPoint(dstX, dstY), movementType, maxMoves);
		}

		/// <summary>
		/// Validates if the given destination coordinates are reachable for a given unit movement type
		/// </summary>
		/// <param name="src"></param>
		/// <param name="dest"></param>
		/// <param name="movementType"></param>
		/// <param name="maxMoves"></param>
		/// <returns></returns>
		public int GetGoToDistance(GPoint src, GPoint dest, UnitMovementTypeEnum movementType, int maxMoves)
		{
			Unit unit;

			switch (movementType)
			{
				case UnitMovementTypeEnum.Land:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Militia;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				case UnitMovementTypeEnum.Water:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Trireme;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				case UnitMovementTypeEnum.Air:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Fighter;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				default:
					return -1;
			}

			FindGoToPath(unit, false);

			int distance = -1;

			if (unit.GoToDestination != OpenCiv1Game.InvalidPosition && unit.GoToPath.Count > 0 && unit.GoToPath.Count < maxMoves)
			{
				distance = unit.GoToPath.Count;
			}

			return distance;
		}

		/// <summary>
		/// Validates if the given destination coordinates are reachable for a given unit movement type
		/// </summary>
		/// <param name="src"></param>
		/// <param name="dest"></param>
		/// <param name="movementType"></param>
		/// <param name="maxMoves"></param>
		/// <returns></returns>
		public bool IsValidGoToPath(GPoint src, GPoint dest, UnitMovementTypeEnum movementType, int maxMoves)
		{
			Unit unit;

			switch (movementType)
			{
				case UnitMovementTypeEnum.Land:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Militia;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				case UnitMovementTypeEnum.Water:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Trireme;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				case UnitMovementTypeEnum.Air:
					unit = new Unit();
					unit.UnitType = UnitTypeEnum.Fighter;
					unit.Position = src;
					unit.GoToDestination = dest;
					break;

				default:
					return false;
			}

			FindGoToPath(unit, false);

			return unit.GoToDestination != OpenCiv1Game.InvalidPosition && unit.GoToPath.Count > 0 && unit.GoToPath.Count < maxMoves;
		}

		#region AStar (A*) Path finding algorithm
		/// <summary>
		/// A Function to find the shortest path between tho points according to AStar (A*) Algorithm
		/// </summary>
		/// <param name="unit"></param>
		/// <param name="testVisibility">ID of the unit</param>
		private void FindGoToPath(Unit unit, bool testVisibility)
		{
			if (unit.GoToDestination != OpenCiv1Game.InvalidPosition)
			{
				// Rules to satisfy:
				// 1) Source or destination cell position is out of range
				// 2) Destination is the same as the source position
				// 3) Destination has to be in the same movement group that the unit is
				// 4) For the unit that is moving on Land or Water we have to be on the same group
				// 4.1) Exception: water unit entering or exiting from a coastal city
				// 4.2) Exception: land unit embarking or disembarking to/from a transport
				// 5) Destination cell has to be visible to the Player

				bool destinationReached = false; // remains false if we can't find a path to a destination
				TerrainMapGroupTypeEnum group1; // The unit can move on this terrain type
				TerrainMapGroupTypeEnum group2; // The unit can move on this terrain type
				TerrainMapGroupTypeEnum group3; // The unit can move on this terrain type only when a destination has been reached
				UnitMovementTypeEnum unitMovementType = this.gameData.Units[(int)unit.UnitType].MovementType;
				MapManagement map = this.parent.MapManagement;
				GPoint[] moveDirections = this.parent.MoveDirections;
				int startGroup = map.GetGroupID(unit.Position.X, unit.Position.Y);
				TerrainMapGroupTypeEnum startGroupType = map.GetGroupType(unit.Position);
				int destinationGroup = map.GetGroupID(unit.GoToDestination.X, unit.GoToDestination.Y);
				TerrainMapGroupTypeEnum destinationGroupType = map.GetGroupType(unit.GoToDestination);

				unit.GoToPath.Clear();

				switch (unitMovementType)
				{
					case UnitMovementTypeEnum.Land:
						group1 = TerrainMapGroupTypeEnum.Land;
						group2 = TerrainMapGroupTypeEnum.Land;
						break;

					case UnitMovementTypeEnum.Water:
						group1 = TerrainMapGroupTypeEnum.Water;
						group2 = TerrainMapGroupTypeEnum.Water;
						break;

					case UnitMovementTypeEnum.Air:
						group1 = TerrainMapGroupTypeEnum.Water;
						group2 = TerrainMapGroupTypeEnum.Land;
						break;

					default:
						throw new Exception("Unknown Unit Movement Type"); // should never happen, but we want to make compiler happy
				}

				group3 = group2;

				// Exception rules temporary values
				bool startGroupAdjacentToDestination = startGroup == destinationGroup && startGroupType == destinationGroupType; // the start group is adjacent to unit destination position
				bool destinationGroupAdjacentToStart = startGroup == destinationGroup && startGroupType == destinationGroupType; // the destination group is adjacent to unit current position

				if (!destinationGroupAdjacentToStart)
				{
					for (int i = 1; i < 9; i++)
					{
						GPoint newPosition = unit.Position + moveDirections[i];

						if (map.ValidateMapCoordinates(newPosition) && 
							destinationGroup == map.GetGroupID(newPosition) && destinationGroupType == map.GetGroupType(newPosition))
						{
							destinationGroupAdjacentToStart = true;
							break;
						}
					}
				}

				if (!startGroupAdjacentToDestination)
				{
					for (int i = 1; i < 9; i++)
					{
						GPoint newPosition = unit.Position + moveDirections[i];

						if (map.ValidateMapCoordinates(newPosition) && 
							startGroup == map.GetGroupID(newPosition) && startGroupType == map.GetGroupType(newPosition))
						{
							startGroupAdjacentToDestination = true;
							break;
						}
					}
				}

				bool startIsTransportUnit = this.parent.UnitManagement.F0_1866_1380_GetStackUnitCount(unit.PlayerID, unit.ID, UnitStrategyTypeEnum.SeaTransport) > 0;
				int destinationPlayerID = map.GetCellActiveUnitPlayerID(unit.GoToDestination.X, unit.GoToDestination.Y);
				int destinationUnitID = map.GetCellActiveUnitID(unit.GoToDestination.X, unit.GoToDestination.Y);
				bool destinationIsTransportUnit = (destinationPlayerID >= 0 && destinationUnitID >= 0 && 
					this.parent.UnitManagement.F0_1866_1380_GetStackUnitCount(destinationPlayerID, destinationUnitID, UnitStrategyTypeEnum.SeaTransport) > 0);
				int goToDistance = map.GetDistance(unit.Position, unit.GoToDestination);

				int startCityID = this.parent.MapManagement.GetCityByLocation(unit.Position.X, unit.Position.Y);
				int destinationCityID = this.parent.MapManagement.GetCityByLocation(unit.GoToDestination.X, unit.GoToDestination.Y);

				// Exception rules

				// water unit entering or exiting from a coastal city
				bool waterUnitCanMove = (unitMovementType == UnitMovementTypeEnum.Water) && 
					((startGroupAdjacentToDestination && destinationCityID >= 0 && startGroupType == TerrainMapGroupTypeEnum.Water && destinationGroupType == TerrainMapGroupTypeEnum.Land) ||
						(destinationGroupAdjacentToStart && startCityID >= 0 && startGroupType == TerrainMapGroupTypeEnum.Land && destinationGroupType == TerrainMapGroupTypeEnum.Water));

				// land unit embarking or disembarking to/from a transport
				bool landUnitCanMove = (unitMovementType == UnitMovementTypeEnum.Land) &&
					((startGroupAdjacentToDestination && startGroupType == TerrainMapGroupTypeEnum.Land && destinationIsTransportUnit) ||
						(destinationGroupAdjacentToStart && destinationGroupType == TerrainMapGroupTypeEnum.Land && startIsTransportUnit) ||
						(startGroupType == TerrainMapGroupTypeEnum.Water && startIsTransportUnit && destinationGroupType == TerrainMapGroupTypeEnum.Water && destinationIsTransportUnit));

				if (!map.ValidateMapCoordinates(unit.Position) || !map.ValidateMapCoordinates(unit.GoToDestination) ||
					unit.Position == unit.GoToDestination ||
					(map.GetGroupType(unit.GoToDestination) != group1 && map.GetGroupType(unit.GoToDestination) != group2 && !landUnitCanMove && !waterUnitCanMove) ||
					(unitMovementType != UnitMovementTypeEnum.Air && startGroup != destinationGroup && !landUnitCanMove && !waterUnitCanMove) ||
					(testVisibility && (this.parent.GameData.MapVisibility[unit.GoToDestination.X, unit.GoToDestination.Y] & (1 << unit.PlayerID)) == 0))
				{
					return;
				}

				// This assignment of group3 is because of exception rules, so we can cover these
				if (landUnitCanMove || waterUnitCanMove)
				{
					group3 = (startGroupType != group1 || startGroupType != group2) ? startGroupType :
						((destinationGroupType != group1 || destinationGroupType != group2) ? destinationGroupType : group3);
				}

				AStarCell[,] cells = new AStarCell[80, 50];

				for (int i = 0; i < cells.GetLength(0); i++)
				{
					for (int j = 0; j < cells.GetLength(1); j++)
					{
						cells[i, j] = new AStarCell(i, j);
					}
				}

				// Create a sorted open list in descending order (sorted from higher to lower value)
				// We compare this list by cell's f value
				List<AStarCell> openCells = new List<AStarCell>();

				// Initialize start cell
				AStarCell cell = cells[unit.Position.X, unit.Position.Y];
				cell.GCost = 0.0;
				cell.HCost = 0.0;
				cell.FCost = 0.0;
				cell.ParentPos = cell.Position;

				// Put the starting cell on the open list
				openCells.Add(cell);

				while (openCells.Count > 0)
				{
					// Our most favorable current cell is the cell with lowest FCost value
					cell = openCells[openCells.Count - 1];
					GPoint pos = cell.Position;

					openCells.RemoveAt(openCells.Count - 1);

					// Mark this cell as closed
					cell.IsCellClosed = true;

					// Generate all 8 successors of this cell
					for (int i = -1; i <= 1 && !destinationReached; i++)
					{
						for (int j = -1; j <= 1 && !destinationReached; j++)
						{
							if (i == 0 && j == 0)
								continue;

							GPoint newPos = pos.Offset(j, i);
							newPos = new(this.parent.MapManagement.AdjustXPosition(newPos.X), newPos.Y);

							// If new cell successor position is a valid position
							if (map.ValidateMapCoordinates(newPos))
							{
								AStarCell newCell = cells[newPos.X, newPos.Y];
								TerrainMapGroupTypeEnum cellGroupType = map.GetGroupType(newPos.X, newPos.Y);

								if (cellGroupType == group1 || cellGroupType == group2 || (newPos == unit.GoToDestination && cellGroupType == group3))
								{
									// If the destination cell is the same as the current successor cell
									// we have reached our destination
									if (newPos == unit.GoToDestination)
									{
										newCell.GCost = cell.GCost + VisibleMovementCost(unit.PlayerID, newPos.X, newPos.Y);
										newCell.HCost = 0.0;
										newCell.FCost = newCell.GCost + newCell.HCost;
										newCell.ParentPos = pos;

										destinationReached = true;
										continue;
									}

									// Ignore the successor cell if it is closed or blocked
									if (!newCell.IsCellClosed &&
										(!testVisibility || (this.gameData.MapVisibility[newPos.X, newPos.Y] & (1 << unit.PlayerID)) != 0))
									{
										double newGCost = cell.GCost + VisibleMovementCost(unit.PlayerID, newPos.X, newPos.Y);
										double newHCost = map.GetDistance(newPos, unit.GoToDestination);
										double newFCost = newGCost + newHCost;

										// Make current cell the parent of the new successor cell
										if (newCell.FCost == double.MaxValue)
										{
											// We have found a new path
											// Update the details of the new successor cell and add it to the open cell list in descending order
											newCell.GCost = newGCost;
											newCell.HCost = newHCost;
											newCell.FCost = newFCost;
											newCell.ParentPos = pos;

											bool bAdded = false;

											for (int k = 0; k < openCells.Count; k++)
											{
												if (openCells[k].FCost.CompareTo(newCell.FCost) <= 0)
												{
													openCells.Insert(k, newCell);
													bAdded = true;
													break;
												}
											}

											if (!bAdded)
											{
												openCells.Add(newCell);
											}
										}
										else if (newCell.FCost > newFCost)
										{
											// We have found a more favorable path
											// First, remove existing cell from open cell list to avoid duplicates
											for (int k = 0; k < openCells.Count; k++)
											{
												if (openCells[k].Position == newPos)
												{
													openCells.RemoveAt(k);
													break;
												}
											}

											// Update the details of the new successor cell and add it to the open cell list in descending order
											newCell.GCost = newGCost;
											newCell.HCost = newHCost;
											newCell.FCost = newFCost;
											newCell.ParentPos = pos;

											bool bAdded = false;

											for (int k = 0; k < openCells.Count; k++)
											{
												if (openCells[k].FCost.CompareTo(newCell.FCost) <= 0)
												{
													openCells.Insert(k, newCell);
													bAdded = true;
													break;
												}
											}

											if (!bAdded)
											{
												openCells.Add(newCell);
											}
										}
									}
								}
							}
						}
					}
				}

				// When the destination cell is not found and the open list is empty
				// We can safely conclude that we failed to reach the destination cell.
				// This may happen when there is no way to destination cell
				if (!destinationReached)
				{
					unit.GoToDestination = OpenCiv1Game.InvalidPosition;
				}
				else
				{
					// We have successfully found a path from Source to Destination position
					GPoint pos = unit.GoToDestination;

					// Exclude out source position
					while ((cell = cells[pos.X, pos.Y]).ParentPos != pos)
					{
						unit.GoToPath.Push(pos); // Store in reverse order
						pos = cell.ParentPos;
					}
				}
			}
		}

		/// <summary>
		/// Movement cost based on currently visible terrain and improvements
		/// </summary>
		private double VisibleMovementCost(int playerID, int x, int y)
		{
			MapManagement map = this.parent.MapManagement;
			TerrainDefinition terrain = this.gameData.Terrains[(int)map.GetTerrainType(x, y)];
			TerrainImprovementFlagsEnum improvements = map.GetVisibleTerrainImprovements(x, y);
			double dValue = terrain.MovementCost;

			if (improvements.HasFlag(TerrainImprovementFlagsEnum.Road)) // road
			{
				dValue = 1.0 / 3.0;
			}

			if (improvements.HasFlag(TerrainImprovementFlagsEnum.RailRoad)) // railroad
			{
				dValue = 0.0;
			}

			// Increase movement cost for nearby enemy units and cities

			if (this.parent.UnitManagement.IsEnemyCityNear(playerID, x, y, 1))
			{
				// this cell is blocked
				dValue = double.MaxValue;
			}
			else
			{
				if (this.parent.UnitManagement.IsEnemyCityNear(playerID, x, y, 2))
				{
					// this cell has enemy city near, increase cost to avoid it if possible
					dValue += 1.0;
				}

				if (this.parent.UnitManagement.IsEnemyUnitNear(playerID, x, y, 2))
				{
					// this cell has enemy unit near, increase cost to avoid it if possible
					dValue += 1.0;
				}
			}

			return dValue;
		}

		private class AStarCell
		{
			public GPoint Position = new GPoint(-1);
			public GPoint ParentPos = new GPoint(-1); // Position of our parent cell
			public double GCost = double.MaxValue;
			public double HCost = double.MaxValue;
			public double FCost = double.MaxValue; // FCost = GCost + HCost
			public bool IsCellClosed = false;

			public AStarCell(int x, int y)
			{
				this.Position = new GPoint(x, y);
			}
		}
		#endregion
	}
}
