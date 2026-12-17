using OpenCiv1.Graphics;
using OpenCiv1.UI;

namespace OpenCiv1
{
	public class MapManagement
	{
		// The Map is currently kept as a bitmap, the layer number, description and position table following:
		// Layer 1: Terrain data (TerrainTypeEnum), 0:0
		// Layer 2: Player land ownership, 80:0
		//
		// Layer 3: Terrain groups, the land and water cells have separate group arrays, 0:50
		// Layer 4: Terrain-based land appeal for the computer to build cities, 80:50
		//
		// Layer 5: Same as layer 6, but only what's visible to the player, 0:100
		// Layer 6: Terrain improvements (irrigation, mining, roads), 80:100
		//
		// Layer 7: Same as layer 8, but only what's visible to the player, 0:150
		// Layer 8: Terrain improvements (railroads, roads, rivers, fortresses), 80:150
		//
		// Layer 9: Per-Civ land exploration and active units, 160:0
		// Layer 10: Mini-map render, 240:0

		private OpenCiv1Game parent;
		private GameData gameData;

		// Local variables used exclusively inside this section
		public static GSize MapSize = new GSize(80, 50);
		public static int XMedian = 80 / 2;

		/// <summary>Number of cities currently visible on the screen</summary>
		private List<CityInfo> visibleCities = new List<CityInfo>();

		public MapManagement(OpenCiv1Game parent)
		{
			this.parent = parent;
			this.gameData = parent.GameData;
			this.gameData.Map.Visible = false;
		}

		#region Map management functions

		/// <summary>
		/// Creates a new map with loaded Earth landscape
		/// </summary>
		public void LoadEarthMap()
		{
			GBitmap? earthMap = GBitmap.FromPICFile(OpenCiv1Game.ResourcePath + "MAP.PIC", true);

			if (earthMap == null)
			{
				throw new Exception("Can't find Earth 'MAP.PIC' image file");
			}
			else
			{
				bool visible = this.gameData.Map.Visible;

				this.gameData.Map = new GBitmap(320, 200);
				this.gameData.Map.Visible = visible;
				this.gameData.Map.DrawBitmap(0, 0, earthMap, false);

				// Add this Map to a screen collection so we can inspect it later
				// this.gameData.Map.Visible = true;
				if (this.parent.Graphics.Screens.ContainsKey(3))
				{
					this.parent.Graphics.Screens.RemoveByKey(3);
				}

				this.parent.Graphics.Screens.Add(3, this.gameData.Map);
			}
		}

		/// <summary>
		/// Creates a new empty map that needs to be populated
		/// </summary>
		public void CreateNewEmptyMap()
		{
			bool visible = this.gameData.Map.Visible;

			this.gameData.Map = new GBitmap(320, 200);
			this.gameData.Map.Visible = visible;
			this.gameData.Map.FillRectangle(new GRectangle(0, 0, 80, 50), 1, PixelWriteModeEnum.Normal);

			// Add this Map screen to a screen collection so we can inspect it later
			// this.gameData.Map.Visible = true;
			if (this.parent.Graphics.Screens.ContainsKey(3))
			{
				this.parent.Graphics.Screens.RemoveByKey(3);
			}

			this.parent.Graphics.Screens.Add(3, this.gameData.Map);
		}
		#endregion

		#region Map drawing functions
		/// <summary>
		/// Center map according to given position
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void CenterMap(int playerID, int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_1866_16a9({playerID}, {x}, {y})");

			bool flag = false;

			if (x < 16 && this.parent.Var_d4cc_MapViewX > 64)
			{
				x += 80;
			}

			if (x < this.parent.Var_d4cc_MapViewX + 2 || x > this.parent.Var_d4cc_MapViewX + 13 ||
				y < this.parent.Var_d75e_MapViewY + 2 || y > this.parent.Var_d75e_MapViewY + 9)
			{
				flag = true;
			}

			if (flag)
			{
				DrawVisibleMap(playerID, AdjustXPosition(x - 8), y - 6);
			}
		}

		/// <summary>
		/// Draws visible Map to screen
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void DrawVisibleMap(int playerID, int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_0008({playerID}, {x}, {y})");

			this.parent.Menus.F0_1238_0fea_DrawMainMenu();
			this.parent.GameEngine.F0_1238_107e_ReportHumanTaxAndPopulation();

			this.parent.Var_d4cc_MapViewX = AdjustXPosition(x);
			this.parent.Var_d75e_MapViewY = this.parent.CommonTools.CheckValueRange(y, 0, 38);

			// Another error, the code modified first parameter (playerID) to a
			// Visibility Mask and that conflicts with other code which expects playerID.
			int mapPlayerVisibilityMask = (0x1 << playerID);

			this.visibleCities.Clear();

			// Draw Visible Map on screen

			/*int cellDrawOrder = this.parent.GameRNG.Next(256);

			for (int i = 0; i < 256; i++)
			{
				int cellXPos = (cellDrawOrder & 0xf);
				int cellYPos = (cellDrawOrder & 0xf0) >> 4;

				if (cellXPos < 15 && cellYPos < 12)
				{
					if (this.parent.GlobalPreferences.Debug.DebugMode ||
						(this.parent.GameData.MapVisibility[AdjustXPosition(this.parent.Var_d4cc_MapViewX + cellXPos),
							this.parent.Var_d75e_MapViewY + cellYPos] & mapPlayerVisibilityMask) != 0)
					{
						F0_2aea_11d4_DrawCellWithUnit(AdjustXPosition(this.parent.Var_d4cc_MapViewX + cellXPos), this.parent.Var_d75e_MapViewY + cellYPos);
					}
					else
					{
						this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 80 + (cellXPos * 16), 8 + (cellYPos * 16), 16, 16, 0);
					}
				}

				cellDrawOrder = (5 * cellDrawOrder) + 1;

				// A bit of delay should be introduced in the future so that appearing map cells effect can be seen
				//this.oParent.Segment_1000.F0_1182_0134_WaitTimer(1);
				//Thread.Sleep(2);
			}//*/

			for (int i = 0; i < 15; i++)
			{
				for (int j = 0; j < 12; j++)
				{
					int mapX = AdjustXPosition(this.parent.Var_d4cc_MapViewX + i);
					int mapY = this.parent.Var_d75e_MapViewY + j;

					if (this.parent.GlobalPreferences.Debug.DebugMode || (this.parent.GameData.MapVisibility[mapX, mapY] & mapPlayerVisibilityMask) != 0)
					{
						DrawCellWithUnit(mapX, mapY);
					}
					else
					{
						this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 80 + (i * 16), 8 + (j * 16), 16, 16, 0);
					}
				}
			}

			// Draw city names
			for (int i = 0; i < this.visibleCities.Count; i++)
			{
				CityInfo cityInfo = this.visibleCities[i];

				if (cityInfo.ScreenPos.Y >= 184)
				{
					continue;
				}

				this.parent.DrawTools.DrawStringWithShadow(
					this.parent.LanguageTools.F0_2f4d_04f7_TrimStringToWidth(this.parent.Actions.F0_2459_08c6_GetCityName(cityInfo.CityID), 327 - cityInfo.ScreenPos.X),
					this.parent.CommonTools.CheckValueRange(cityInfo.ScreenPos.X - 8, 80, 999), cityInfo.ScreenPos.Y + 16, 11);
			}

			int xMap = x - 32;
			int yMap = y - 19;
			int mapXSrc;
			int mapYSrc;
			int mapXDst;
			int mapYDst;
			int mapYOffset;

			if (this.parent.GameEngine.F0_1ade_22b5_PlayerHasTechnology(playerID, TechnologyAdvanceEnum.Navigation))
			{
				yMap = 0;
			}

			if (xMap >= 0)
			{
				mapXSrc = xMap;
			}
			else
			{
				mapXSrc = xMap + 80;
			}

			mapXDst = 80;

			if (mapXSrc > 0)
			{
				mapXDst -= mapXSrc;
			}

			mapYSrc = (yMap >= 0) ? yMap : 0;
			mapYOffset = mapYSrc - yMap;
			mapYDst = 50 - mapYOffset;

			if (yMap > 0)
			{
				mapYDst -= yMap;
			}

			this.parent.Var_6ed6_MiniMapX = xMap;
			this.parent.Var_70ea_MiniMapY = yMap;

			// Draw Mini Map
			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 8, 80, 50, 0);

			if (this.parent.GlobalPreferences.Debug.DebugMode)
			{
				this.parent.Graphics.DrawBitmapToScreen(this.gameData.Map, mapXSrc, mapYSrc, mapXDst, mapYDst,
					this.parent.Var_aa_Screen0_Rectangle, 0, mapYOffset + 8);

				if (mapXDst < 80)
				{
					this.parent.Graphics.DrawBitmapToScreen(this.gameData.Map, 0, mapYSrc, 80 - mapXDst, mapYDst,
						this.parent.Var_aa_Screen0_Rectangle, mapXDst, mapYOffset + 8);
				}
			}
			else
			{
				this.parent.Graphics.DrawBitmapToScreen(this.gameData.Map, mapXSrc + 240, mapYSrc, mapXDst, mapYDst,
					this.parent.Var_aa_Screen0_Rectangle, 0, mapYOffset + 8);

				if (mapXDst < 80)
				{
					this.parent.Graphics.DrawBitmapToScreen(this.gameData.Map, 240, mapYSrc, 80 - mapXDst, mapYDst,
						this.parent.Var_aa_Screen0_Rectangle, mapXDst, mapYOffset + 8);
				}
			}

			for (int i = 0; i < 128; i++)
			{
				City city = this.parent.GameData.Cities[i];

				if (city.Status != CityStatusEnum.Invalid && (city.VisibleSize != 0 || city.PlayerID == this.parent.GameData.HumanPlayerID))
				{
					int cellXPos = AdjustXPosition(city.Position.X - mapXSrc);
					int cellYPos = city.Position.Y - mapYSrc + mapYOffset;

					if (cellYPos >= 0 && cellYPos < 50)
					{
						this.parent.Graphics.SetPixel(this.parent.Var_aa_Screen0_Rectangle.ScreenID, cellXPos, cellYPos + 8,
							this.parent.Array_1946_PlayerColours[city.PlayerID]);
					}
				}
			}

			this.parent.DrawTools.DrawShadowRectangle(0, 8, 79, 49, 15, 8);
			this.parent.DrawTools.DrawRectangle(x - xMap - 1, y - yMap + 7, 17, 10, 15);
		}

		/// <summary>
		/// Draws map cell with its terrain features, improvements, fog of war, Minor tribe hut and city if present
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public bool DrawCell(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_03ba({x}, {y})");

			// Tile position in screen coordinates
			int scrX = AdjustXPosition(x - this.parent.Var_d4cc_MapViewX) * 16 + 80;
			int scrY = (y - this.parent.Var_d75e_MapViewY) * 16 + 8;

			if (scrX < 80 || scrX >= 320 || scrY < 8 || scrY > 192)
			{
				// if cells screen coordinates are outside of actual screen
				return false;
			}
			else
			{
				TerrainTypeEnum terrainType = GetTerrainType(x, y);
				TerrainImprovementFlagsEnum terrainImprovements = GetTerrainImprovements(x, y);

				if (this.parent.GlobalPreferences.Debug.DebugMode)
				{
					terrainImprovements = GetVisibleTerrainImprovements(x, y);
				}

				if (terrainType == TerrainTypeEnum.Water)
				{
					// Draw ocean, coastal cells and river deltas
					int mask = 0;

					for (int i = 1; i < 9; i++)
					{
						mask >>= 1;

						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY) && GetTerrainType(newX, newY) != TerrainTypeEnum.Water)
						{
							mask |= 0x80;
						}
					}

					int bitmapMask = (mask >> 6) & 0x3;
					bitmapMask += (mask << 2);

					for (int i = 0; i < 4; i++)
					{
						if (i < 2)
						{
							this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX + ((i & 0x1) * 8), scrY,
								this.parent.Array_d294[(bitmapMask >> (i * 2)) & 0x7, i]);
						}
						else
						{
							this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX - ((i & 0x1) * 8) + 8, scrY + 8,
								this.parent.Array_d294[(bitmapMask >> (i * 2)) & 0x7, i]);
						}
					}

					switch (mask)
					{
						case 0x1c:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 224, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;

						case 0xc1:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 240, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;

						case 0x7:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 256, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;

						case 0x70:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 272, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;

						case 0x8f:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 288, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;

						case 0xf8:
							this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 304, 100, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
							break;
					}

					// Draw river deltas on top of coastal cells
					for (int i = 1; i < 9; i += 2)
					{
						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY) && GetTerrainType(newX, newY) == TerrainTypeEnum.River)
						{
							this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d2d4[(i - 1) / 2]);
						}
					}
				}

				if (terrainType != TerrainTypeEnum.Water)
				{
					// Draw grassland background for land cells
					this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, 256, 120, 16, 16, this.parent.Var_aa_Screen0_Rectangle, scrX, scrY);
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Irrigation) && terrainType != TerrainTypeEnum.Water &&
					this.parent.Var_dcfc == 0 && !terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.City))
				{
					// Draw irrigation
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[4]);
				}

				if (terrainType == TerrainTypeEnum.River)
				{
					// Draw rivers
					int mask = 0;

					for (int i = 1; i < 9; i += 2)
					{
						mask >>= 1;

						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY))
						{
							TerrainTypeEnum terrainType1 = GetTerrainType(newX, newY);

							if (terrainType1 == TerrainTypeEnum.Water || terrainType1 == TerrainTypeEnum.River)
							{
								mask |= 0x8;
							}
						}
					}

					if (this.GetVisibleTerrainImprovements(x, y).HasFlag(TerrainImprovementFlagsEnum.Flag80))
					{
						mask += 0x10;
					}

					if (mask > 0)
					{
						this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_6e00[mask - 1]);
					}
				}

				if (terrainType != TerrainTypeEnum.Water && terrainType != TerrainTypeEnum.River)
				{
					// Blend seas between cells with the same terrain types
					int mask = 0;

					for (int i = 1; i < 9; i += 2)
					{
						mask >>= 1;

						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY) && GetTerrainType(newX, newY) == terrainType)
						{
							mask |= 0x8;
						}
					}

					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_b886[(int)terrainType, mask]);

					if (terrainType == TerrainTypeEnum.Grassland && (((7 * x) + (11 * y)) & 0x2) == 0)
					{
						// Draw grassland tiles with production bonus
						this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX + 4, scrY + 4, this.parent.Var_b880);
					}
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Pollution))
				{
					// Draw pollution
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[6]);
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Road))
				{
					// Draw roads and railroads
					int roadIcon = (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.RailRoad)) ? 0 : 6;

					for (int i = 1; i < 9; i++)
					{
						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY))
						{
							TerrainImprovementFlagsEnum terrainImprovements1 = GetTerrainImprovements(newX, newY);

							if (terrainImprovements1.HasFlag(TerrainImprovementFlagsEnum.Road))
							{
								roadIcon = -1;

								TerrainImprovementFlagsEnum railRoadOrCity = TerrainImprovementFlagsEnum.RailRoad | TerrainImprovementFlagsEnum.City;

								if ((terrainImprovements & railRoadOrCity) == 0 || (terrainImprovements1 & railRoadOrCity) == 0)
								{
									this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_b27a[i - 1]);
								}
								else
								{
									this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_b29a[i - 1]);
								}
							}
						}
					}

					if (roadIcon != -1)
					{
						// Draw single cell road or railroad
						this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, scrX + 7, scrY + 7, 2, 2, (ushort)roadIcon);
					}
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Mines) && this.parent.Var_dcfc == 0)
				{
					// Draw mines
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[5]);
				}

				if (CellHasSpecialResource(x, y))
				{
					// Draw special resources
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[(int)terrainType + 16]);
				}

				if (CellHasMinorTribeHut(x, y, terrainType))
				{
					// Draw Minot tribe hut
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[31]);
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Fortress))
				{
					// Draw fortresses
					this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_d4ce[30]);
				}

				if (!this.parent.GlobalPreferences.Debug.DebugMode)
				{
					// Draw fog of war borders

					for (int i = 1; i < 9; i += 2)
					{
						GPoint direction = this.parent.MoveDirections[i];

						int newX = AdjustXPosition(x + direction.X);
						int newY = y + direction.Y;

						if (ValidateMapCoordinates(newX, newY))
						{
							if ((this.parent.GameData.MapVisibility[newX, newY] & (0x1 << this.parent.GameData.HumanPlayerID)) == 0)
							{
								this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX, scrY, this.parent.Array_7eec[(i - 1) / 2]);
							}
						}
					}
				}

				if (terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.City) && this.parent.Var_dcfc == 0)
				{
					// Draw city
					int cityID = this.parent.MapManagement.GetCityByLocation(x, y);

					if (cityID != -1)
					{
						// Draw city white borders at the left and bottom sides
						City city = this.parent.GameData.Cities[cityID];

						if (city.PlayerID == this.parent.GameData.HumanPlayerID || city.VisibleSize > 0 || this.parent.GlobalPreferences.Debug.DebugMode)
						{
							this.parent.DrawTools.DrawRectangle(scrX + 1, scrY + 1, 13, 13, 15);

							// Draw city dark borders at the top and right sides
							this.parent.DrawTools.DrawRectangle(scrX + 2, scrY + 1, 12, 12, this.parent.Array_1956[city.PlayerID]);

							// Draw city main color
							this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, scrX + 2, scrY + 2, 12, 12,
								this.parent.Array_1946_PlayerColours[city.PlayerID]);

							// Draw city 'streets'
							this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX + 1, scrY + 1, this.parent.Array_d4ce[28]);

							// Color city 'streets' according to player nation
							this.parent.Graphics.ReplaceColor(this.parent.Var_aa_Screen0_Rectangle, scrX + 2, scrY + 2, 12, 12, 5,
								this.parent.Array_1956[city.PlayerID]);

							int citySize = (city.PlayerID == this.parent.GameData.HumanPlayerID || this.parent.GlobalPreferences.Debug.DebugMode) ?
								city.ActualSize : city.VisibleSize;

							if ((city.Status & CityStatusEnum.CivilDisorder) != CityStatusEnum.None)
							{
								// Draw city disorder
								this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX + 5, scrY + 2, this.parent.Array_6e96[4]);
							}
							else
							{
								// Draw city size
								this.parent.DrawTools.DrawStringToScreen0($"{citySize}", ((citySize < 10) ? 6 : 3) + scrX, scrY + 5, 0);
							}

							if (GetCellActiveUnitID(x, y) != -1 || city.FirstFortifiedCityUnits[0] != -1)
							{
								// Draw city defenders
								this.parent.DrawTools.DrawRectangle(scrX, scrY, 15, 15, 0);
							}

							if (city.HasImprovement(ImprovementEnum.CityWalls))
							{
								// Draw city walls
								this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, scrX + 1, scrY + 1, this.parent.Array_d4ce[29]);
							}

							this.visibleCities.Add(new CityInfo(scrX, scrY, cityID));
						}
					}
				}
			}

			return true;
		}

		/// <summary>
		/// Draws unit(s) located on the currently visible map
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		/// <returns>true if unit is drawn, otherwise false</returns>
		public bool DrawUnit(int playerID, int unitID)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_0e29({playerID}, {unitID})");

			Unit unit = this.parent.GameData.Players[playerID].Units[unitID];
			int x = AdjustXPosition(unit.Position.X - this.parent.Var_d4cc_MapViewX) * 16 + 80;
			int y = (unit.Position.Y - this.parent.Var_d75e_MapViewY) * 16 + 8;

			if (x >= 80 && x < 320 && y >= 8 && y < 193)
			{
				if ((unit.Status & UnitStatusEnum.Sentry) == UnitStatusEnum.None || GetTerrainType(unit.Position.X, unit.Position.Y) != TerrainTypeEnum.Water ||
					this.parent.GameData.Units[(int)unit.UnitType].MovementType == UnitMovementTypeEnum.Water)
				{
					if (unit.NextUnitID != -1)
					{
						// There are multiple units stacked

						this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, x + 1, y + 1,
							this.parent.Array_d4ce[64 + (playerID * 32) + (int)unit.UnitType]);
					}

					DrawUnitWithStatus(playerID, unitID, x, y);

					return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Draws unit and its statuses (Unit(s) in city production screen are drawn by other function)
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void DrawUnitWithStatus(int playerID, int unitID, int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_0fb3({playerID}, {unitID}, {xPos}, {yPos})");

			Unit unit = this.parent.GameData.Players[playerID].Units[unitID];

			this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, x, y,
				this.parent.Array_d4ce[64 + (playerID * 32) + (int)unit.UnitType]);

			if ((unit.Status & UnitStatusEnum.Fortified) != UnitStatusEnum.None)
			{
				this.parent.Graphics.DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, x, y, this.parent.Array_d4ce[29]);
			}
			else
			{
				if ((unit.Status & UnitStatusEnum.Fortifying) != UnitStatusEnum.None)
				{
					this.parent.DrawTools.DrawStringWithShadowToScreen0("F", x + 4, y + 7, (byte)((playerID == 1) ? 9 : 15));
				}
			}

			if (playerID == this.parent.GameData.HumanPlayerID && unit.GoToDestination.X != -1)
			{
				this.parent.DrawTools.DrawStringWithShadowToScreen0("G", x + 4, y + 7, (byte)((playerID == 1) ? 9 : 15));
			}

			if ((unit.Status & (UnitStatusEnum.SettlerBuildRoadOrRail | UnitStatusEnum.SettlerBuildIrrigation | UnitStatusEnum.SettlerBuildMineOrForest)) != UnitStatusEnum.None &&
				this.parent.GameData.Units[(int)unit.UnitType].MovementType != UnitMovementTypeEnum.Air)
			{
				string status = "R";

				if ((unit.Status & UnitStatusEnum.SettlerBuildIrrigation) != UnitStatusEnum.None)
				{
					status = (unit.UnitType != UnitTypeEnum.Settler) ? "?" : "I";
				}

				if ((unit.Status & UnitStatusEnum.SettlerBuildMineOrForest) != UnitStatusEnum.None)
				{
					status = "M";

					if ((unit.Status & UnitStatusEnum.SettlerBuildIrrigation) != UnitStatusEnum.None)
					{
						status = "F";
					}

					if ((unit.Status & UnitStatusEnum.SettlerBuildRoadOrRail) != UnitStatusEnum.None)
					{
						status = "P";
					}
				}

				this.parent.DrawTools.DrawStringWithShadowToScreen0(status, x + 4, y + 7, (byte)((playerID == 1) ? 9 : 15));
				this.parent.DrawTools.DrawRectangle(x - 1, y - 1, 15, 15, 7);
			}

			if ((unit.Status & UnitStatusEnum.Sentry) != UnitStatusEnum.None)
			{
				this.parent.Graphics.ReplaceColor(this.parent.Var_aa_Screen0_Rectangle, x, y, 16, 16, 5, 7);
				this.parent.Graphics.ReplaceColor(this.parent.Var_aa_Screen0_Rectangle, x, y, 16, 16, 8, 7);
			}
		}

		/// <summary>
		/// Draws map cell with a unit on it if it exists and is visible to the human player
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void DrawCellWithUnit(int x, int y)
		{
			// this.oCPU.Log.EnterBlock($"F0_2aea_11d4({x}, {y})");

			DrawCell(x, y);

			if (this.parent.Var_dcfc == 0)
			{
				int unitID = GetCellActiveUnitID(x, y);

				if (unitID != -1)
				{
					int playerID = GetCellActiveUnitPlayerID(x, y);

					if (this.parent.GlobalPreferences.Debug.DebugMode || playerID == this.parent.GameData.HumanPlayerID ||
						(this.parent.GameData.Players[playerID].Units[unitID].VisibleByPlayer & (0x1 << this.parent.GameData.HumanPlayerID)) != 0)
					{
						if (!GetVisibleTerrainImprovements(x, y).HasFlag(TerrainImprovementFlagsEnum.City))
						{
							DrawWaterUnit((short)playerID, (short)unitID);
						}
					}
				}
			}
		}

		/// <summary>
		/// Draws stack of units or first found water carrier in unit stack on water terrain
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		private void DrawWaterUnit(int playerID, int unitID)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_125b({playerID}, {unitID})");

			Unit unit = this.parent.GameData.Players[playerID].Units[unitID];

			if (unit.NextUnitID != -1 && GetTerrainType(unit.Position.X, unit.Position.Y) == TerrainTypeEnum.Water &&
				this.parent.GameData.Units[(int)unit.UnitType].MovementType != UnitMovementTypeEnum.Water)
			{
				int currentUnitID = unitID;

				do
				{
					currentUnitID = this.parent.GameData.Players[playerID].Units[currentUnitID].NextUnitID;

					if (this.parent.GameData.Units[(int)this.parent.GameData.Players[playerID].Units[currentUnitID].UnitType].MovementType == UnitMovementTypeEnum.Water)
					{
						DrawUnit(playerID, currentUnitID);

						currentUnitID = -1;
					}
				}
				while (currentUnitID != -1 && currentUnitID != unitID);

				if (currentUnitID == unitID)
				{
					DrawUnit(playerID, unitID);
				}
			}
			else
			{
				DrawUnit(playerID, (short)this.parent.UnitManagement.F0_1866_1122_GetBestDefenseUnitInStack(playerID, unitID));
			}
		}
		#endregion

		#region Map functions
		/// <summary>
		/// Adjusts Map X position
		/// </summary>
		/// <param name="x">Map X position to adjust</param>
		/// <returns>Adjusted map X position</returns>
		public int AdjustXPosition(int x)
		{
			while (x < 0)
			{
				x += 80;
			}

			while (x >= 80)
			{
				x -= 80;
			}

			return x;
		}

		/// <summary>
		/// Check if the given coordinates are within map bounds
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>True if given coordinates are within map bounds</returns>
		public bool ValidateMapCoordinates(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1326_CheckMapBounds({xPos}, {yPos})");

			x = AdjustXPosition(x);
			return x >= 0 && x < 80 && y >= 0 && y < 50;
		}

		/// <summary>
		/// Check if the given coordinates are within map bounds
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public bool ValidateMapCoordinates(GPoint pt)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1326_CheckMapBounds({xPos}, {yPos})");

			// function body
			return ValidateMapCoordinates(pt.X, pt.Y);
		}

		/// <summary>
		/// Returns terrain type at specified map coordinates.
		/// Only basic terrain types are returned. Terrain addons presence should be checked separately using F0_2aea_1836().
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>terrain ID</returns>
		public TerrainTypeEnum GetTerrainType(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_134a_GetTerrainID({xPos}, {yPos})");
			// function body
			return this.parent.PixelValuesToTerrainTypes[this.gameData.Map.GetPixel(AdjustXPosition(x), y)];
		}

		/// <summary>
		/// Returns terrain type at specified map coordinates.
		/// Only basic terrain types are returned. Terrain addons presence should be checked separately using F0_2aea_1836().
		/// </summary>
		/// <param name="pt"></param>
		/// <returns>terrain ID</returns>
		public TerrainTypeEnum GetTerrainType(GPoint pt)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_134a_GetTerrainID({xPos}, {yPos})");
			// function body
			return this.parent.PixelValuesToTerrainTypes[this.gameData.Map.GetPixel(AdjustXPosition(pt.X), pt.Y)];
		}

		/// <summary>
		/// Returns terrain type at specified map coordinates.
		/// Only basic terrain types are returned. Terrain addons presence should be checked separately using F0_2aea_1836().
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>terrain ID</returns>
		public void SetTerrainType(int x, int y, TerrainTypeEnum terrainType)
		{
			if (terrainType == TerrainTypeEnum.Invalid)
			{
				throw new Exception($"Trying to set invalid TerrainTypeEnum value at position {x}, {y}");
			}

			this.gameData.Map.SetPixel(AdjustXPosition(x), y, (byte)this.parent.TerrainTypeToPixelValues[(int)terrainType]);
		}

		public int GetPlayerLandOwnership(int x, int y)
		{
			return this.gameData.Map.GetPixel(80 + AdjustXPosition(x), y);
		}

		public void SetPlayerLandOwnership(int x, int y, int playerID)
		{
			this.gameData.Map.SetPixel(80 + AdjustXPosition(x), y, (byte)playerID);
		}

		/// <summary>
		/// Gets the city owner
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>ID of a player that owns the city</returns>
		public int GetCityOwner(int x, int y)
		{
			// function body
			return (this.gameData.Map.GetPixel(160 + AdjustXPosition(x), y) & 0x7);
		}

		/// <summary>
		/// Sets the city owner
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="playerID"></param>
		public void SetCityOwner(int x, int y, int playerID)
		{
			x = AdjustXPosition(x);
			byte oldValue = this.gameData.Map.GetPixel(x + 160, y);

			this.gameData.Map.SetPixel(160 + x, y, (byte)((oldValue & 0x8) | playerID), 0);
		}

		/// <summary>
		/// Sets map cell owner player
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		public void SetCellPlayerID(int x, int y, int playerID, int unitID)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_13cb({playerID}, {unitID}, {xPos}, {yPos})");
			x = AdjustXPosition(x);
			int activeUnitID = GetCellActiveUnitID(x, y);

			if (activeUnitID != -1)
			{
				this.parent.AttackActions.AddUnitToStack(playerID, unitID, activeUnitID);
			}

			this.gameData.Map.SetPixel(160 + x, y, (byte)(playerID | 0x8));
		}

		/// <summary>
		/// Sets map cell active player
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="playerID"></param>
		/// <param name="unitID"></param>
		public void SetCellActivePlayerID(int x, int y, int playerID, int unitID)
		{
			//this.CPU.Log.EnterBlock($"F0_2aea_1412({playerID}, {unitID}, {x}, {y})");

			x = AdjustXPosition(x);

			if (this.parent.GameData.Players[playerID].Units[unitID].NextUnitID != -1)
			{
				this.parent.AttackActions.RemoveUnitFromStack(playerID, unitID);
			}
			else
			{
				this.gameData.Map.SetPixel(x + 160, y, (byte)playerID);
			}
		}

		/// <summary>
		/// Gets the active unit on this map cell
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>Unit ID if the unit is present, otherwise -1</returns>
		public int GetCellActiveUnitID(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1458_GetCellActiveUnitID({x}, {y})");

			x = AdjustXPosition(x);
			int playerID = GetCellActiveUnitPlayerID(x, y);

			if (playerID != -1)
			{
				for (int i = 0; i < 128; i++)
				{
					Unit unit = this.parent.GameData.Players[playerID].Units[i];

					if (unit.UnitType != UnitTypeEnum.None && unit.Position.X == x && unit.Position.Y == y)
					{
						return i;
					}
				}

				// Instruction address 0x2aea:0x14d3, size: 3
				this.gameData.Map.SetPixel(x + 160, y, 0);
			}

			return -1;
		}

		/// <summary>
		/// Gets the PlayerID of the active unit on this map cell
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>Player ID of the active unit present, otherwise -1</returns>
		public int GetCellActiveUnitPlayerID(int x, int y)
		{
			x = AdjustXPosition(x);
			int value = this.gameData.Map.GetPixel(x + 160, y);

			if ((value & 8) != 0)
			{
				value &= 0x7;
			}
			else
			{
				value = -1;
			}

			return value;
		}

		/// <summary>
		/// ?
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void ActiveUnitSetFlag8(int x, int y)
		{
			x = AdjustXPosition(x);
			this.gameData.Map.SetPixel(x + 160, y, (byte)((this.gameData.Map.GetPixel(x + 160, y) & 0x7) | 0x8), 0);
		}

		/// <summary>
		/// Checks if this map cell has road improvement built
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public bool CheckIfCellHasRoad(int x, int y)
		{
			return GetVisibleTerrainImprovements(x, y).HasFlag(TerrainImprovementFlagsEnum.Road);
		}

		/// <summary>
		/// Checks whether map cell can be irrigated
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public bool CanIrrigateCell(int x, int y)
		{
			x = AdjustXPosition(x);

			if (this.parent.MapManagement.GetTerrainType(x, y) == TerrainTypeEnum.River)
				return true;

			for (int i = 1; i < 9; i++)
			{
				GPoint direction = this.parent.MoveDirections[i];

				int newX = AdjustXPosition(x + direction.X);
				int newY = y + direction.Y;

				if (ValidateMapCoordinates(newX, newY))
				{
					TerrainTypeEnum terrainType = GetTerrainType(newX, newY);
					TerrainImprovementFlagsEnum terrainImprovements = GetVisibleTerrainImprovements(newX, newY);

					if (!terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.City) &&
						(terrainType == TerrainTypeEnum.Water || terrainType == TerrainTypeEnum.River || terrainImprovements.HasFlag(TerrainImprovementFlagsEnum.Irrigation)))
					{
						return true;
					}
				}
			}

			return false;
		}

		/// <summary>
		/// Returns terrain improvements at specified map coordinates.
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>Terrain improvements flags</returns>
		public TerrainImprovementFlagsEnum GetVisibleTerrainImprovements(int x, int y)
		{
			x = AdjustXPosition(x);

			return (TerrainImprovementFlagsEnum)(this.gameData.Map.GetPixel(x, y + 100) |
				(this.gameData.Map.GetPixel(x, y + 150) << 4));
		}

		/// <summary>
		/// Gets visible (to the player) terrain improvements at specified map coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public TerrainImprovementFlagsEnum GetTerrainImprovements(int x, int y)
		{
			x = AdjustXPosition(x);

			return (TerrainImprovementFlagsEnum)(this.gameData.Map.GetPixel(x + 80, y + 100) |
				(this.gameData.Map.GetPixel(x + 80, y + 150) << 4));
		}

		/// <summary>
		/// Updates the map cell status for human player
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		public void UpdateVisibleCellStatus(int x, int y)
		{
			x = AdjustXPosition(x);
			this.gameData.Map.SetPixel(x + 80, y + 100, (byte)this.gameData.Map.GetPixel(x, y + 100), 0);
			this.gameData.Map.SetPixel(x + 80, y + 150, (byte)this.gameData.Map.GetPixel(x, y + 150), 0);
		}

		/// <summary>
		/// Sets terrain improvements at specified map coordinates.
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="improvements"></param>
		public void SetTerrainImprovements(int x, int y, TerrainImprovementFlagsEnum improvements)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1653({improvements}, {xPos}, {yPos})");

			x = AdjustXPosition(x);

			if (improvements == TerrainImprovementFlagsEnum.None)
			{
				// Instruction address 0x2aea:0x16b7, size: 3
				this.gameData.Map.SetPixel(x, y + 100, 0);

				// Instruction address 0x2aea:0x16cf, size: 3
				this.gameData.Map.SetPixel(x, y + 150, 0);
			}
			else if (improvements >= TerrainImprovementFlagsEnum.RailRoad)
			{
				// Instruction address 0x2aea:0x1691, size: 5
				ushort current = this.gameData.Map.GetPixel(x, y + 150);

				// Instruction address 0x2aea:0x16cf, size: 3
				this.gameData.Map.SetPixel(x, y + 150, (byte)(((ushort)improvements >> 4) | current));
			}
			else
			{
				// Instruction address 0x2aea:0x1672, size: 5
				ushort current = this.gameData.Map.GetPixel(x, y + 100);

				// Instruction address 0x2aea:0x16cf, size: 3
				this.gameData.Map.SetPixel(x, y + 100, (byte)(current | (ushort)improvements));
			}

			if (this.parent.Var_6b90_CurrentPlayer == this.parent.GameData.HumanPlayerID)
			{
				// Instruction address 0x2aea:0x16e5, size: 3
				UpdateVisibleCellStatus(x, y);
			}
		}

		/// <summary>
		/// Clears the terrain improvements
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="improvements"></param>
		public void ClearTerrainImprovements(int x, int y, TerrainImprovementFlagsEnum improvements)
		{
			x = AdjustXPosition(x);

			if (((int)improvements & 0xf) != 0)
			{
				// Instruction address 0x2aea:0x171c, size: 3
				this.gameData.Map.SetPixel(x, y + 100, (byte)(((~(int)improvements) & this.gameData.Map.GetPixel(x, y + 100)) & 0xff), 0);
			}

			if ((((int)improvements & 0xf0) != 0))
			{
				// Instruction address 0x2aea:0x1751, size: 3
				this.gameData.Map.SetPixel(x, y + 150, (byte)(((~((int)improvements >> 4)) & this.gameData.Map.GetPixel(x, y + 150)) & 0xff), 0);
			}
		}

		public void SetMiniMapCell(int x, int y, int value)
		{
			x = AdjustXPosition(x);

			this.gameData.Map.SetPixel(240 + x, y, (byte)value);
		}

		public int GetMiniMapCell(int x, int y)
		{
			x = AdjustXPosition(x);

			return this.gameData.Map.GetPixel(240 + x, y);
		}

		/// <summary>
		/// Finds the city at given coordinates. If the city doesn't exist print error
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public int FindCityHumanPlayer(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_175a({x}, {y})");

			x = AdjustXPosition(x);

			for (int i = 0; i < 128; i++)
			{
				City city = this.parent.GameData.Cities[i];

				if (city.Status != CityStatusEnum.Invalid && city.Position.X == x && city.Position.Y == y)
				{
					return i;
				}
			}

			// Instruction address 0x2aea:0x17bf, size: 5
			MessageBox.Show("Can't find the city at given coordinates", "Error", MessageBoxIcon.Error, MessageBoxButtons.OK);

			return -1;
		}

		/// <summary>
		/// Checks if this map cell has special resource available at specified coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>true if this cell has special resource</returns>
		public bool CellHasSpecialResource(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1836_CellHasSpecialResource({xPos}, {yPos})");

			x = AdjustXPosition(x);

			if (y > 1 && y < 48 &&
				(((x & 0x3) * 4) + (y & 0x3)) == ((((x / 4) * 13) + ((y / 4) * 11) + this.parent.GameData.RandomSeed) & 0xf))
			{
				return true;
			}

			return false;
		}

		/// <summary>
		/// Checks if this map cell has 'Minor Tribe Hut' available at specified coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <param name="terrainType"></param>
		public bool CellHasMinorTribeHut(int x, int y, TerrainTypeEnum terrainType)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_1894({terrainType}, {x}, {y})");

			x = AdjustXPosition(x);

			// When 'Minor Tribe Hut' is explored the (this.oParent.GameData.MapVisibility[x, y] & 0x1) != 0
			if (y > 1 && y < 48 && terrainType != TerrainTypeEnum.Water &&
				!GetVisibleTerrainImprovements(x, y).HasFlag(TerrainImprovementFlagsEnum.City) &&
				(this.parent.GameData.MapVisibility[x, y] & 0x1) == 0 &&
				(((x & 0x3) * 4) + (y & 0x3)) == ((((x / 4) * 13) + ((y / 4) * 11) + this.parent.GameData.RandomSeed + 8) & 0x1f))
			{
				return true;
			}

			return false;
		}

		/// <summary>
		/// Gets map cell group ID at selected coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public int GetGroupID(GPoint pt)
		{
			return GetGroupID(pt.X, pt.Y);
		}

		/// <summary>
		/// Gets map cell group ID at selected coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public int GetGroupID(int x, int y)
		{
			x = AdjustXPosition(x);

			return this.gameData.Map.GetPixel(x, y + 50);
		}

		/// <summary>
		/// Sets map cell group ID at selected coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public void SetGroupID(int x, int y, int groupID)
		{
			x = AdjustXPosition(x);

			this.gameData.Map.SetPixel(x, y + 50, (byte)groupID);
		}

		/// <summary>
		/// Gets the size of the Map group specified by coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public int GetMapGroupSize(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2aea_195d({x}, {y})");

			if (GetTerrainType(x, y) != TerrainTypeEnum.Water)
			{
				// Land
				return this.parent.GameData.Continents[GetGroupID(x, y)].Size;
			}
			else
			{
				// Oceans
				return this.parent.GameData.Oceans[GetGroupID(x, y)].Size;
			}
		}

		public int GetBuildLocationScore(int x, int y)
		{
			x = AdjustXPosition(x);

			return this.gameData.Map.GetPixel(x + 80, y + 50);
		}

		public void SetBuildLocationScore(int x, int y, int score)
		{
			x = AdjustXPosition(x);

			this.gameData.Map.SetPixel(80 + x, y + 50, (byte)score);
		}

		public TerrainMapGroupTypeEnum GetGroupType(int x, int y)
		{
			switch (GetTerrainType(x, y))
			{
				case TerrainTypeEnum.Desert:
				case TerrainTypeEnum.Plains:
				case TerrainTypeEnum.Grassland:
				case TerrainTypeEnum.Forest:
				case TerrainTypeEnum.Hills:
				case TerrainTypeEnum.Mountains:
				case TerrainTypeEnum.Tundra:
				case TerrainTypeEnum.Arctic:
				case TerrainTypeEnum.Swamp:
				case TerrainTypeEnum.Jungle:
				case TerrainTypeEnum.River:
					return TerrainMapGroupTypeEnum.Land;

				case TerrainTypeEnum.Water:
					return TerrainMapGroupTypeEnum.Water;

				default:
					return TerrainMapGroupTypeEnum.Land;
			}
		}

		public TerrainMapGroupTypeEnum GetGroupType(GPoint pt)
		{
			switch (GetTerrainType(pt))
			{
				case TerrainTypeEnum.Desert:
				case TerrainTypeEnum.Plains:
				case TerrainTypeEnum.Grassland:
				case TerrainTypeEnum.Forest:
				case TerrainTypeEnum.Hills:
				case TerrainTypeEnum.Mountains:
				case TerrainTypeEnum.Tundra:
				case TerrainTypeEnum.Arctic:
				case TerrainTypeEnum.Swamp:
				case TerrainTypeEnum.Jungle:
				case TerrainTypeEnum.River:
					return TerrainMapGroupTypeEnum.Land;

				case TerrainTypeEnum.Water:
					return TerrainMapGroupTypeEnum.Water;

				default:
					return TerrainMapGroupTypeEnum.Land;
			}
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="pt1">The position of the source point</param>
		/// <param name="x1">The position of the destination X coordinate</param>
		/// <param name="y1">The position of the destination Y coordinate</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(GPoint pt1, int x1, int y1)
		{
			return GetDistance(pt1, new GPoint(x1, y1));
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="x">The position of the start X coordinate</param>
		/// <param name="y">The position of the start Y coordinate</param>
		/// <param name="pt2">The position of the destination point</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(int x, int y, GPoint pt2)
		{
			return GetDistance(new GPoint(x, y), pt2);
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="x">The position of the start X coordinate</param>
		/// <param name="y">The position of the start Y coordinate</param>
		/// <param name="x1">The position of the destination X coordinate</param>
		/// <param name="y1">The position of the destination Y coordinate</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(int x, int y, int x1, int y1)
		{
			return GetDistance(new GPoint(x, y), new GPoint(x1, y1));
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="pt1">The position of the start point</param>
		/// <param name="pt2">The position of the destination point</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(GPoint pt1, GPoint pt2)
		{
			return GetDistance(new GSize(GetDistanceOffset(pt1, pt2)));
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="width">The width (number of cells between two points in X coordinate)</param>
		/// <param name="height">The width (number of cells between two points in Y coordinate)</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(int width, int height)
		{
			return GetDistance(new GSize(width, height));
		}

		/// <summary>
		/// Calculate the shortest map distance (number of moves) between two points in a two dimensional space (Chebyshev distance)
		/// Before there was Euclidean distance also used, but we are in chessboard map so this is a better distance function to calculate distance between objects
		/// </summary>
		/// <param name="size">The size (number of cells between two points in 2d space)</param>
		/// <returns>The shortest distance (number of moves in a two dimensional space)</returns>
		public int GetDistance(GSize size)
		{
			size = GSize.Abs(size);

			// Fix the Equator Line if required
			if (size.Width > MapManagement.XMedian)
			{
				size.Width = MapManagement.MapSize.Width - size.Width;
			}

			return Math.Max(size.Width, size.Height);
		}

		public GPoint GetDistanceOffset(GPoint start, GPoint end)
		{
			// Here we assume Y to be in the range 0..MapSize.Height, anything else is illegal
			// Y = start.Y, Y1 = end.Y
			// Y = 10, Y1 = 11 -> Y1 - Y = 11 - 10 = 1, OK
			// Y = 11, Y1 = 10 -> Y1 - Y = 10 - 11 = -1, OK, etc.

			// The X coordinate wraps itself around the Equator Line
			// case where start.X = 0 and destination.X = MapSize.Width - 1,
			// case where start.X = MapSize.Width - 1 and destination.X = 0, etc.
			// XMedian = 40, MapSize.Width = 80
			// X = start.X, X1 = end.X

			// Ensure also that difference is greater than XMedian so we get the smaller distance value
			if (start.X < end.X && (end.X - start.X) > XMedian)
			{
				// Here we normalize the start	
				// X = 0, X1 = 79, (X1 - X) = 79 > 40 -> X1 - (X + 80) = 79 - 80 = -1, OK
				// X = 10, X1 = 70, (X1 - X) = 60 > 40 -> X1 - (X + 80) = 70 - 90 = -20, OK
				// X = 19, X1 = 60, (X1 - X) = 41 > 40 -> X1 - (X + 80) = 60 - 99 = -39, OK
				// X = 9, X1 = 50, (X1 - X) = 41 > 40 -> X1 - (X + 80) = 50 - 89 = -39, OK
				return new GPoint(end.X - (start.X + MapSize.Width), end.Y - start.Y);
			}
			else if (start.X > end.X && (start.X - end.X) > XMedian)
			{
				// Here we normalize the end
				// X = 79, X1 = 0, (X - X1) = 79 > 40 -> (X1 + 80) - X = 80 - 79 = 1, OK
				// X = 70, X1 = 10, (X - X1) = 60 > 40 -> (X1 + 80) - X = 90 - 70 = 20, OK
				// X = 60, X1 = 19, (X - X1) = 41 > 40 -> (X1 + 80) - X = 99 - 60 = 39, OK
				// X = 50, X1 = 9, (X - X1) = 41 > 40 -> (X1 + 80) - X = 89 - 50 = 39, OK
				return new GPoint((end.X + MapSize.Width) - start.X, end.Y - start.Y);
			}

			// Both start and end X positions are in the same median area (difference is smaller than XMedian)
			// X = 10, X1 = 10 -> X1 - X = 10 - 10 = 0, OK
			// X = 10, X1 = 20 -> X1 - X = 20 - 10 = 10, OK
			// X = 20, X1 = 10 -> X1 - X = 10 - 20 = -10, OK
			// X = 10, X1 = 11 -> X1 - X = 11 - 10 = 1, OK
			// X = 11, X1 = 10 -> X1 - X = 10 - 11 = -1, OK
			// X = 40, X1 = 41 -> X1 - X = 41 - 40 = 1, OK
			// X = 41, X1 = 40 -> X1 - X = 40 - 41 = -1, OK
			// X = 20, X1 = 60 -> X1 - X = 60 - 20 = 40, OK
			// X = 60, X1 = 20 -> X1 - X = 20 - 60 = -40, OK
			// X = 70, X1 = 72 -> X1 - X = 72 - 70 = 2, OK
			// X = 72, X1 = 70 -> X1 - X = 70 - 72 = -2, OK
			return new GPoint(end.X - start.X, end.Y - start.Y);
		}

		public int GetMoveDirection(GPoint offset)
		{
			int directionIndex = -1;

			// Adjust for the horizontal map wrap. MoveDirections is expressed in signed offsets,
			// so reduce to the [-XMedian, XMedian> range rather than AdjustXPosition's [0, XSize>;
			// offsets already in range are unchanged.
			offset = new GPoint(AdjustXPosition(offset.X + XMedian) - XMedian, offset.Y);

			GPoint[] moveDirections = this.parent.MoveDirections;

			for (int i = 0; i < moveDirections.Length; i++)
			{
				if (moveDirections[i] == offset)
				{
					directionIndex = i;
					break;
				}
			}

			return directionIndex;
		}

		/// <summary>
		/// Tests if city is present at given coordinates
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns>City ID, otherwise -1</returns>
		public int GetCityByLocation(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2dc4_00ba({x}, {y})");

			x = AdjustXPosition(x);

			for (int i = 0; i < 128; i++)
			{
				City city = this.parent.GameData.Cities[i];

				if (city.Status != CityStatusEnum.Invalid && city.Position.X == x && city.Position.Y == y)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>
		/// Finds a nearest city
		/// </summary>
		/// <param name="pt"></param>
		/// <returns></returns>
		public int FindNearestCity(GPoint pt)
		{
			return FindNearestCity(pt.X, pt.Y);
		}

		/// <summary>
		/// Finds a nearest city
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		public int FindNearestCity(int x, int y)
		{
			//this.oCPU.Log.EnterBlock($"F0_2dc4_0102({xPos}, {yPos})");

			// function body
			int minDistance = 999;
			int cityID = -1;

			for (int i = 0; i < 128; i++)
			{
				City city = this.parent.GameData.Cities[i];

				if (city.Status != CityStatusEnum.Invalid)
				{
					// Instruction address 0x2dc4:0x0142, size: 3
					int distance = this.parent.MapManagement.GetDistance(x, y, city.Position);

					if (distance < minDistance)
					{
						minDistance = distance;
						cityID = i;
					}
				}
			}

			return cityID;
		}
		#endregion

		private struct CityInfo
		{
			public readonly GPoint ScreenPos;
			public readonly int CityID;

			public CityInfo(int x, int y, int cityID)
			{
				this.ScreenPos = new GPoint(x, y);
				this.CityID = cityID;
			}
		}
	}
}
