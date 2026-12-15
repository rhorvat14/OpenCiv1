using OpenCiv1.UI;
using System.Text;

namespace OpenCiv1
{
	public class StartGameMenu
	{
		private OpenCiv1Game parent;

		public StartGameMenu(OpenCiv1Game parent)
		{
			this.parent = parent;
		}

		/// <summary>
		/// Init the new game data and ask for game parameters
		/// </summary>
		public void InitNewGameData()
		{
			//this.oCPU.Log.EnterBlock("F5_0000_0000()");

			this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);

			this.parent.Var_aa_Screen0_Rectangle.FontID = 7;

			this.parent.GameData.DifficultyLevel = (short)this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox(
				"Difficulty Level...\n Chieftain (easiest)\n Warlord\n Prince\n King\n Emperor (toughest)\n", 160, 35, false, false, true);

			if (this.parent.Var_2fa2_DialogMousePressed)
			{
				MouseEvent mouseEvent = this.parent.GetMouseEvent();

				if (mouseEvent.Position.X < 135)
				{
					this.parent.GameData.DifficultyLevel = (short)this.parent.CommonTools.CheckValueRange((mouseEvent.Position.Y - 12) / 35, 0, 4);
				}
			}

			if (this.parent.GameData.DifficultyLevel < -1)
			{
				this.parent.GameData.DifficultyLevel = 0;
			}

			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 150, 200, 0);

			if ((this.parent.GameData.DifficultyLevel & 0x1) != 0)
			{
				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
					80, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, 20, 100);
			}
			else
			{
				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
					21, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, 20, 100);
			}

			this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 150, 0, 160, 200, this.parent.Var_aa_Screen0_Rectangle, 150, 0);

			StringBuilder competitionList = new();
			competitionList.Append("Level of Competition...\n ");

			for (int i = 7; i > 2; i--)
			{
				competitionList.Append($"{i} Civilizations\n ");
			}

			do
			{
				this.parent.GameData.AIOpponentCount = (short)this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox(competitionList.ToString(), 160, 35, false, false, true);
			}
			while (this.parent.GameData.AIOpponentCount == -1);

			this.parent.GameData.AIOpponentCount = (short)this.parent.CommonTools.CheckValueRange(6 - this.parent.GameData.AIOpponentCount, 2, 6);
			this.parent.GameData.ActiveCivilizations = (short)(0xff >> (6 - this.parent.GameData.AIOpponentCount));

			for (int i = this.parent.GameData.AIOpponentCount; i >= 0; i--)
			{
				if ((this.parent.GameData.DifficultyLevel & 0x1) != 0)
				{
					this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
						80, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, (i * 2) + 20, (i * 3) + 100);
				}
				else
				{
					this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
						21, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, (i * 2) + 20, (i * 3) + 100);
				}
			}

			this.parent.GameData.Year = -4000;
			this.parent.GameData.RuleDebugFlags = RuleDebugFlagEnum.DefaultValue;

			for (int i = 0; i < 128; i++)
			{
				this.parent.GameData.Cities[i].NameID = 0xff;
				this.parent.GameData.Cities[i].Status = CityStatusEnum.Invalid;
			}

			for (int i = 0; i < 256; i++)
			{
				this.parent.GameData.CityPositions[i] = OpenCiv1Game.InvalidPosition;
			}

			for (int i = 0; i < 72; i++)
			{
				this.parent.GameData.TechnologyFirstDiscoveredBy[i] = 0;
			}

			for (int i = 0; i < 22; i++)
			{
				this.parent.GameData.WonderCityID[i] = -1;
			}

			for (int i = 0; i < 8; i++)
			{
				this.parent.GameData.Players[i].NationalityID = -1;

				InitSpaceshipData(i);
			}

			for (int i = 0; i < 80; i++)
			{
				for (int j = 0; j < 50; j++)
				{
					this.parent.GameData.MapVisibility[i, j] = 0;
				}
			}

			this.parent.GameData.GameSettingFlags.InstantAdvice = false;
			this.parent.GameData.GameSettingFlags.AutoSave = true;
			this.parent.GameData.GameSettingFlags.EndOfTurn = false;
			this.parent.GameData.GameSettingFlags.Animations = true;
			this.parent.GameData.GameSettingFlags.Sound = true;
			this.parent.GameData.GameSettingFlags.EnemyMoves = true;
			this.parent.GameData.GameSettingFlags.EncyclopediaText = true;
			this.parent.GameData.GameSettingFlags.BuildPalace = true;
			this.parent.GameData.GameSettingFlags.Sound = false;

			StringBuilder tribeList = new();

			tribeList.Append("Pick your tribe...\n ");

			for (int i = 1; i < this.parent.GameData.AIOpponentCount + 2; i++)
			{
				tribeList.Append($"{this.parent.GameData.Nations[i].Nationality}\n ");
			}

			for (int i = 1; i < this.parent.GameData.AIOpponentCount + 2; i++)
			{
				tribeList.Append($"{this.parent.GameData.Nations[8 + i].Nationality}\n ");
			}

			this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 150, 0, 160, 200, this.parent.Var_aa_Screen0_Rectangle, 150, 0);

			this.parent.GameData.HumanPlayerID = (short)this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox(tribeList.ToString(), 160, 35, false, false, true);

			if (this.parent.GameData.HumanPlayerID <= this.parent.GameData.AIOpponentCount)
			{
				this.parent.GameData.HumanPlayerID++;
			}
			else
			{
				this.parent.GameData.HumanPlayerID = (short)((this.parent.GameData.HumanPlayerID - this.parent.GameData.AIOpponentCount) + 8);
			}

			if (this.parent.GameData.DifficultyLevel == 0)
			{
				this.parent.GameData.GameSettingFlags.InstantAdvice = true;
			}

			// Another indexing error. Value this.oParent.GameState.HumanPlayerID is equal
			// to nationality selected and not actual ID, but later in code it is forced to 0-7 by value & 7,
			// so we will use this value instead
			this.parent.GameData.Players[this.parent.GameData.HumanPlayerID & 7].ResearchTechnologyID = -1;
			this.parent.GameData.NextPlayerHistoryRankingTurn += (short)this.parent.GameRNG.Next(50);

			for (int i = 0; i < 12; i++)
			{
				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID & 7].PalaceLevels[i] = (short)(((i > 2 && i < 6) || i > 8) ? 0 : -1);
				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID & 7].PalaceTypes[i] = 0;
			}

			this.parent.GameData.Players[this.parent.GameData.HumanPlayerID & 7].Nationality = "";

			if (this.parent.GameData.HumanPlayerID != 0)
			{
				int upperID = (this.parent.GameData.HumanPlayerID > 7) ? 1 : 0;
				this.parent.GameData.HumanPlayerID &= 7;

				if (upperID != 0)
				{
					this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID = (short)(this.parent.GameData.HumanPlayerID + 8);
				}
				else
				{
					this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID = this.parent.GameData.HumanPlayerID;
				}

				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Name =
					this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].Leader;

				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nationality =
					this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].Nationality;

				if (string.IsNullOrEmpty(this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].Nation))
				{
					this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation = this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nationality + "s";
				}
				else
				{
					this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation = 
						this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].Nation;
				}
			}
			else
			{
				this.parent.GameData.HumanPlayerID = (short)(this.parent.GameRNG.Next(this.parent.GameData.AIOpponentCount) + 1);

				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Name = this.parent.GameData.Nations[this.parent.GameData.HumanPlayerID].Leader;

				// For example 'Zulus', 'Americans', etc.
				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation = this.parent.GameData.Nations[this.parent.GameData.HumanPlayerID].Nation;

				// For example 'Zulu', 'American', etc.
				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nationality = this.parent.GameData.Nations[this.parent.GameData.HumanPlayerID].Nationality;

				this.parent.TextBoxDialogues.F23_0000_0173_TribeNameDialog();

				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID = this.parent.GameData.HumanPlayerID;
			}

			this.parent.DrawTools.DrawCenteredStringToScreen0(this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation, 46, 92, 15);

			for (int i = 0; i < 8; i++)
			{
				InitPlayerData(i);
			}

			this.parent.GameData.PlayerFlags = (short)(0x1 << this.parent.GameData.HumanPlayerID);

			this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].TaxRate = 5;
			this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].ScienceTaxRate = 5;

			if (this.parent.GameData.DifficultyLevel == 0)
			{
				this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Coins = 50;
			}

			this.parent.GameData.PlayerIdentityFlags = 0;

			for (int i = 0; i < 8; i++)
			{
				if (this.parent.GameData.Players[i].NationalityID >= 8)
				{
					this.parent.GameData.PlayerIdentityFlags |= (short)(0x1 << i);
				}
			}

			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 150, 0, 170, 200, 0);
			this.parent.TextBoxDialogues.F23_0000_00d6_PlayerNameDialog();

			this.parent.Var_aa_Screen0_Rectangle.FontID = 1;

			this.parent.Array_30b8[0] = this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation;
			this.parent.Array_30b8[3] = this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Name;

			StringBuilder startText = new();
			
			startText.Append(this.parent.LanguageTools.F0_2f4d_044f_GetTextFromKingSection("*INIT"));

			for (int i = 0; i < 72; i++)
			{
				if (this.parent.GameEngine.F0_1ade_22b5_PlayerHasTechnology(this.parent.GameData.HumanPlayerID, (TechnologyAdvanceEnum)i))
				{
					startText.Append($"{this.parent.GameData.TechnologyAdvances[i].Name}, ");
				}
			}

			startText.Append("and Roads.\n");

			this.parent.CommonTools.PlayTune(this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].LongTune, 3);
			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 15);
			this.parent.UnitManagement.F0_1866_260e_DrawRandomFoodIcons();

			if ((this.parent.GameData.DifficultyLevel & 0x1) != 0)
			{
				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
					80, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, 134, 20);
			}
			else
			{
				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle,
					21, (35 * this.parent.GameData.DifficultyLevel) + 6, 53, 47, this.parent.Var_aa_Screen0_Rectangle, 134, 20);
			}

			// Init text fix, we don't want to cut lines here
			this.parent.DrawTools.DrawTextBlock(88, 81, startText.ToString().Replace('^', '\n'), 150, 0);
			this.parent.Actions.F0_2459_0918_WaitForKeyPressOrMouseClick();
		}

		/// <summary>
		/// Init the player data
		/// </summary>
		/// <param name="playerID"></param>
		/// <returns></returns>
		public bool InitPlayerData(int playerID)
		{
			//this.oCPU.Log.EnterBlock($"F5_0000_07c7({playerID})");

			// function body
			int[] cityCount = new int[16];

			if (playerID != this.parent.GameData.HumanPlayerID || this.parent.GameData.TurnCount == 0)
			{
				this.parent.GameData.Players[playerID].SpaceshipPopulation = 0;
				this.parent.GameData.Players[playerID].HistoryRankingScore = 0;
				this.parent.GameData.Players[playerID].DiscoveredTechnologyCount = 0;
				this.parent.GameData.Players[playerID].ResearchProgress = 0;
				this.parent.GameData.Players[playerID].Coins = 0;
				this.parent.GameData.Players[playerID].GovernmentType = GovernmentTypeEnum.Despotism;
				this.parent.GameData.Players[playerID].TaxRate = 4;
				this.parent.GameData.Players[playerID].ScienceTaxRate = 4;

				for (int i = 0; i < 16; i++)
				{
					this.parent.GameData.Players[playerID].Continents[i].Strategy = 0;
					cityCount[i] = 0;

					for (int j = 1; j < 8; j++)
					{
						cityCount[i] += this.parent.GameData.Players[j].Continents[i].CityCount;
					}
				}

				this.parent.GameData.Players[playerID].CityCount = 0;
				this.parent.GameData.Players[playerID].UnitCount = 0;
				this.parent.GameData.Players[playerID].MapCellCount = 1;
				this.parent.GameData.Players[playerID].SettlerCount = 1;
				this.parent.GameData.Players[playerID].ContactPlayerCount = -1;

				for (int i = 0; i < this.parent.GameData.Players[playerID].TechnologyAcquiredFrom.Length; i++)
				{
					this.parent.GameData.Players[playerID].TechnologyAcquiredFrom[i] = -1;
				}

				for (int i = 0; i < 128; i++)
				{
					this.parent.GameData.Players[playerID].Units[i].UnitType = UnitTypeEnum.None;
					this.parent.GameData.Players[playerID].Units[i].Status = 0;
				}

				this.parent.GameData.Players[playerID].Score = 0;

				if (playerID == this.parent.GameData.HumanPlayerID)
				{
					this.parent.DrawTools.FillRectangle(this.parent.Var_19e8_Screen2_Rectangle, 240, 0, 80, 50, 0);
				}

				this.parent.AIEngine.ClearPlayerContinentPolicies(playerID);

				for (int i = 0; i < 8; i++)
				{
					this.parent.GameData.Players[playerID].Diplomacy[i] = DiplomacyFlagsEnum.None;
					this.parent.GameData.Players[i].Diplomacy[playerID] = DiplomacyFlagsEnum.None;
				}

				for (int i = 0; i < 8; i++)
				{
					this.parent.GameData.Players[playerID].UnitsDestroyed[i] = 0;
				}

				for (int i = 0; i < 5; i++)
				{
					this.parent.GameData.Players[playerID].DiscoveredTechnologyFlags[i] = 0;
				}

				if (this.parent.GameData.TurnCount != 0)
				{
					for (int i = 0; i < 72; i++)
					{
						if (this.parent.GameEngine.F0_1ade_22b5_PlayerHasTechnology(this.parent.GameData.HumanPlayerID, (TechnologyAdvanceEnum)i) &&
							(this.parent.GameData.TechnologyFirstDiscoveredBy[i] & 0x7) != 0 &&
							(this.parent.GameData.TechnologyFirstDiscoveredBy[i] & 0x7) != this.parent.GameData.HumanPlayerID &&
							this.parent.GameRNG.Next(2) == 0)
						{
							this.parent.GameEngine.F0_1ade_1d2e_ResearchFinished(playerID, playerID, (TechnologyAdvanceEnum)i);
						}
					}
				}

				if (playerID != 0)
				{
					if ((this.parent.GameData.ActiveCivilizations & (0x1 << playerID)) != 0)
					{
						// Find available NationalityID for an AI player
						if (playerID != this.parent.GameData.HumanPlayerID)
						{
							if (this.parent.GameData.TurnCount == 0)
							{
								bool flag = false;

								while (!flag)
								{
									this.parent.GameData.Players[playerID].NationalityID = (short)this.parent.GameRNG.Next(16);
									flag = true;

									if ((this.parent.GameData.Players[playerID].NationalityID & 7) != playerID)
									{
										flag = false;
									}

									for (int i = 0; i < 8; i++)
									{
										if (i != playerID && this.parent.GameData.Players[i].NationalityID == this.parent.GameData.Players[playerID].NationalityID)
										{
											flag = false;
										}
									}
								}
							}
							else
							{
								// Don't know if this is correct, respawned AI NationalityID should be checked!
								this.parent.GameData.Players[playerID].NationalityID ^= 8;
							}
						}

						// Find up a suitable starting position for a first unit
						int xStart;
						int yStart;
						int buildScore;
						int tryCount = 0;

					L0a5e:
						xStart = this.parent.GameRNG.Next(64) + 8;
						yStart = this.parent.GameRNG.Next(34) + 8;

						if (this.parent.MapManagement.GetTerrainType(xStart, yStart) == TerrainTypeEnum.Water ||
							this.parent.MapManagement.F0_2aea_1894_CellHasMinorTribeHut(xStart, yStart, this.parent.MapManagement.GetTerrainType(xStart, yStart))) goto L0a5e;

					int distance;
					int cityID = this.parent.MapManagement.FindNearestCity(xStart, yStart);

						if (cityID == -1)
						{
							distance = 30;
						}
						else
						{
							distance = this.parent.MapManagement.GetDistance(xStart, yStart, this.parent.GameData.Cities[cityID].Position);
						}

						if (this.parent.GameData.TurnCount == 0)
						{
							for (int j = 1; j < playerID; j++)
							{
								int newDistance = this.parent.MapManagement.GetDistance(xStart, yStart, this.parent.GameData.Players[j].Units[0].Position);

								if (newDistance < distance)
								{
									distance = newDistance;
								}
							}
						}

						buildScore = this.parent.MapManagement.GetBuildLocationScore(xStart, yStart);

						tryCount++;

						if (tryCount <= 2000 || (playerID == this.parent.GameData.HumanPlayerID && this.parent.GameData.TurnCount == 0))
						{
							if ((12 - (tryCount / 32)) > buildScore || distance < (10 - (tryCount / 64)) ||
								this.parent.GameData.Continents[this.parent.MapManagement.F0_2aea_1942_GetGroupID(xStart, yStart)].BuildSiteCount < (32 - (this.parent.GameData.TurnCount / 32) + (tryCount / 64)) ||
								(this.parent.GameData.Year > 0 && cityCount[this.parent.MapManagement.F0_2aea_1942_GetGroupID(xStart, yStart)] != 0)) goto L0a5e;
						}

						if (this.parent.GameData.TurnCount == 0 && this.parent.Var_d76a_EarthMap)
						{
							xStart = this.parent.Array_35da[this.parent.GameData.Players[playerID].NationalityID].X;
							yStart = this.parent.Array_35da[this.parent.GameData.Players[playerID].NationalityID].Y;
							tryCount = 0;
						}

						if (this.parent.GameData.TurnCount != 0 &&
							((this.parent.GameData.Players[playerID].NationalityID > 7 && (this.parent.GameData.PlayerIdentityFlags & (0x1 << playerID)) != 0) ||
								(this.parent.GameData.Players[playerID].NationalityID < 8 && (this.parent.GameData.PlayerIdentityFlags & (0x1 << playerID)) == 0)))
						{
							tryCount = 2000;
						}

						if (playerID != this.parent.GameData.HumanPlayerID)
						{
							this.parent.GameData.Players[playerID].ScienceTaxRate = (short)(this.parent.GameData.Nations[this.parent.GameData.Players[playerID].NationalityID].Ideology + 3);
							this.parent.GameData.Players[playerID].TaxRate = (short)(9 - this.parent.GameData.Players[playerID].ScienceTaxRate);
						}

						if ((-((50 * this.parent.GameData.DifficultyLevel) - 350) < this.parent.GameData.TurnCount || tryCount >= 2000) &&
							playerID != this.parent.GameData.HumanPlayerID)
						{
							this.parent.GameData.Players[playerID].NationalityID ^= 8;
							this.parent.GameData.ActiveCivilizations &= (short)(~(0x1 << playerID));

							if (((0x1 << this.parent.GameData.HumanPlayerID) | 0x1) == this.parent.GameData.ActiveCivilizations)
							{
								this.parent.Var_dc48_GameEndType = 1;
								this.parent.Var_b884 = 1;
							}

							return false;
						}

						// Initialize player Name, Nationality and Nation
						this.parent.GameData.Players[playerID].Name = this.parent.GameData.Nations[this.parent.GameData.Players[playerID].NationalityID].Leader;

						if (playerID != this.parent.GameData.HumanPlayerID || string.IsNullOrEmpty(this.parent.GameData.Players[playerID].Nationality))
						{
							this.parent.GameData.Players[playerID].Nationality = this.parent.GameData.Nations[this.parent.GameData.Players[playerID].NationalityID].Nationality;
							this.parent.GameData.Players[playerID].Nation = this.parent.GameData.Nations[this.parent.GameData.Players[playerID].NationalityID].Nation;
						}

						// Create an Initial Settler unit
						this.parent.MapManagement.F0_2aea_138c_SetCityOwner(xStart, yStart, playerID);
						this.parent.UnitManagement.F0_1866_0cf5_CreateUnit(playerID, UnitTypeEnum.Settler, xStart, yStart);

						this.parent.GameData.Players[playerID].XStart = (short)xStart;

						// For AI players created later in game, delete units that are too far from the starting position
						for (int i = 0; i < 128; i++)
						{
							if (this.parent.GameData.Players[0].Units[i].UnitType != UnitTypeEnum.None &&
								this.parent.MapManagement.GetDistance(xStart, yStart, this.parent.GameData.Players[0].Units[i].Position) < 9)
							{
								this.parent.UnitManagement.F0_1866_0f10_DeleteUnit(0, i);
							}
						}

						this.parent.GameData.Players[playerID].DiscoveredTechnologyCount = 1;

						for (int i = 0; i < 28; i++)
						{
							this.parent.GameData.Players[playerID].LostUnits[i] = 0;
							this.parent.GameData.Players[playerID].ActiveUnits[i] = 0;
							this.parent.GameData.Players[playerID].UnitsInProduction[i] = 0;
						}
					}
				}
				else
				{
					// Initialize Barbarians
					// Player 0 is the Barbarian but it is never given a nationality or name.
					// We need to fix that as the game doesn't function properly without this data!
					// NationalityID 0 is the Barbarian entry the nations table already provides.
					this.parent.GameData.Players[playerID].NationalityID = 0;
					this.parent.GameData.Players[playerID].Name = this.parent.GameData.Nations[0].Leader;
					this.parent.GameData.Players[playerID].Nation = this.parent.GameData.Nations[0].Nation;
					this.parent.GameData.Players[playerID].Nationality = this.parent.GameData.Nations[0].Nationality;

					this.parent.GameData.Players[playerID].DiscoveredTechnologyCount = 0;

					for (int i = 0; i < 28; i++)
					{
						this.parent.GameData.Players[playerID].LostUnits[i] = 0;
						this.parent.GameData.Players[playerID].ActiveUnits[i] = 0;
						this.parent.GameData.Players[playerID].UnitsInProduction[i] = 0;
					}
				}

				return true;
			}

			return false;
		}

		/// <summary>
		/// This function tests if a AI player has no more cities. 
		/// If the city count is zero the player is marked as destroyed and all units that belong to the AI player are deleted.
		/// The function doesn't take into account settlers which could create new cities.
		/// </summary>
		/// <param name="playerID">AI player to test</param>
		/// <param name="playerID1">The player that destroyed the last city</param>
		public void TestIfAIPlayerIsDestroyed(int playerID, int playerID1)
		{
			//this.oCPU.Log.EnterBlock($"F5_0000_0e6c({playerID}, {playerID1})");

			if (playerID != 0 && playerID != this.parent.GameData.HumanPlayerID)
			{
				int cityCount = 0;

				for (int i = 0; i < 128; i++)
				{
					if (this.parent.GameData.Cities[i].Status != CityStatusEnum.Invalid && this.parent.GameData.Cities[i].PlayerID == playerID)
					{
						cityCount++;
					}
				}

				if (cityCount == 0)
				{
					if (this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Diplomacy[playerID].HasFlag(DiplomacyFlagsEnum.EmbassyEstablished))
					{
						this.parent.Var_2f9e_MessageBoxStyle = MenuBoxReportTypeEnum.ForeignMinisterReport;
					}
					else
					{
						this.parent.Var_2f9e_MessageBoxStyle = MenuBoxReportTypeEnum.TravelersReport;
					}


					if (playerID1 == this.parent.GameData.HumanPlayerID)
					{
						this.parent.Var_2f9e_MessageBoxStyle = MenuBoxReportTypeEnum.DefenseMinisterReport;
					}

					// A civilization can end in three ways, and the destroying player tells them apart:
					//   -1  no attacker at all, for example its last city built a settler or starved
					//    0  the barbarians took the last city
					//   >0  another civilization conquered it
					this.parent.MenuBoxDialog.ShowDialog((playerID1 >= 0) ?
						$"{this.parent.GameData.Players[playerID].Nationality}\ncivilization\ndestroyed\nby {this.parent.GameData.Players[playerID1].Nation}!\n" :
						$"{this.parent.GameData.Players[playerID].Nationality}\ncivilization\nhas died out!\n", 100, 80);

					// Instruction address 0x0000:0x0f3d, size: 5
					this.parent.Actions.F0_2459_05ee_SpaceshipArrivalFailed(playerID);

					// The replay stream stores the destroyer as a player index byte and the replay
					// reader indexes Players[] with it, so the "no attacker" sentinel must not reach
					// it: (byte)-1 would be 255 and index out of range. Record it as 0, which is what
					// this call has always written for the no-attacker case.
					// !!! This should be later fixed to properly record that the nation died out, or was destroyed by another player.
					this.parent.Replay.AddReplayData(13, (byte)((sbyte)playerID), (byte)((sbyte)playerID1));

					for (int i = 0; i < 128; i++)
					{
						if (this.parent.GameData.Players[playerID].Units[i].UnitType != UnitTypeEnum.None)
						{
							this.parent.UnitManagement.F0_1866_0f10_DeleteUnit(playerID, i);
						}
					}

					ushort visibilityMask = (ushort)(~(0x1 << playerID));

					for (int j = 0; j < 80; j++)
					{
						for (int k = 0; k < 50; k++)
						{
							this.parent.GameData.MapVisibility[j, k] &= visibilityMask;
						}
					}

					InitPlayerData(playerID);
				}
			}
		}

		/// <summary>
		/// This function loads all game bitmaps
		/// </summary>
		public void LoadGameBitmaps()
		{
			//this.oCPU.Log.EnterBlock("F5_0000_1455()");

			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SP299.PIC", false);
			this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 160, 50, 160, 150, this.parent.Var_19e8_Screen2_Rectangle, 160, 50);

			for (int i = 0; i < 3; i++)
			{
				this.parent.Array_df62[i] = this.parent.Graphics.ScreenToBitmap(1, (42 * i) + 160, 142, 41, 58);
			}

			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "TER257.PIC", false);

			for (int i = 0; i < 10; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					if (i >= 6 && j != 0)
					{
						this.parent.Array_b886[i, j] = this.parent.Array_b886[i, j - 1];
					}
					else
					{
						this.parent.Array_b886[i, j] = this.parent.Graphics.ScreenToBitmap(1, j * 16, i * 16, 16, 16);
					}
				}
			}

			for (int i = 0; i < 8; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					if (j < 2)
					{
						this.parent.Array_d294[i, j] = this.parent.Graphics.ScreenToBitmap(1, (i * 16) + ((j & 1) * 8), 176, 8, 8);
					}
					else
					{
						this.parent.Array_d294[i, j] = this.parent.Graphics.ScreenToBitmap(1, (i * 16) - ((j & 1) * 8) + 8, 184, 8, 8);
					}
				}
			}

			for (int i = 0; i < 4; i++)
			{
				this.parent.Array_d2d4[i] = this.parent.Graphics.ScreenToBitmap(1, (i * 16) + 128, 176, 16, 16);
			}

			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SP257.PIC", false);

			byte[] palette;

			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(-1, 0, 0, "SP256.PAL", out palette); // 0xbdee

			if (palette.Length > 53)
			{
				for (int i = 0; i < 48; i++)
				{
					this.parent.Var_6b34[i] = palette[i + 6]; // 0xbdf4 (0xbdee + 6)
				}
			}

			for (int i = 0; i < 8; i++)
			{
				this.parent.Array_b27a[i] = this.parent.Graphics.ScreenToBitmap(1, i * 16, 48, 16, 16);
				this.parent.Array_b29a[i] = this.parent.Graphics.ScreenToBitmap(1, i * 16 + 128, 96, 16, 16);
			}

			this.parent.Var_b2ba = this.parent.Graphics.ScreenToBitmap(1, 48, 32, 16, 16);

			for (int i = 1; i < 16; i++)
			{
				this.parent.Array_6e00[i - 1] = this.parent.Graphics.ScreenToBitmap(1, i * 16, 64, 16, 16);
				this.parent.Array_6e00[i + 15] = this.parent.Graphics.ScreenToBitmap(1, i * 16, 80, 16, 16);
			}

			for (int i = 0; i < 20; i++)
			{
				this.parent.Array_d21c[0, i] = this.parent.Graphics.ScreenToBitmap(1, 7 * i + 160, 0, 7, 15); // 0xd21c
				this.parent.Array_d21c[1, i] = this.parent.Graphics.ScreenToBitmap(1, 7 * i + 160, 16, 7, 15); // 0xd244
				this.parent.Array_d21c[2,i] = this.parent.Graphics.ScreenToBitmap(1, 7 * i + 160, 32, 7, 15); // 0xd26c
			}

			for (int i = 0; i < 4; i++)
			{
				this.parent.Array_7eec[i] = this.parent.Graphics.ScreenToBitmap(1, i * 16 + 80, 128, 16, 16);
			}

			for (int i = 0; i < 7; i++)
			{
				this.parent.Array_d4ce[i] = this.parent.Graphics.ScreenToBitmap(1, i * 16, 32, 16, 16);
			}

			this.parent.Array_d4ce[7] = -1;

			for (int i = 0; i < 8; i++)
			{
				this.parent.Array_d4ce[8 + i] = this.parent.Graphics.ScreenToBitmap(1, (i & 3) * 8 + 129, (i & 4) * 2 + 33, 7, 7);
			}

			for (int i = 0; i < 9; i++)
			{
				this.parent.Array_6e96[i] = this.parent.Graphics.ScreenToBitmap(1, i * 8, 128, 8, 16);
			}

			for (int i = 0; i < 16; i++)
			{
				this.parent.Array_d4ce[16 + i] = this.parent.Graphics.ScreenToBitmap(1, (i * 16) + 1, 113, 15, 15);
			}

			for (int i = 0; i < 8; i++)
			{
				this.parent.Array_d4ce[32 + i] = this.parent.Graphics.ScreenToBitmap(1, (i * 16) + 1, 97, 15, 15);
			}

			this.parent.Var_b880 = this.parent.Graphics.ScreenToBitmap(1, 153, 41, 7, 7);			
			this.parent.Var_df0c = this.parent.Graphics.ScreenToBitmap(1, 176, 128, 20, 9);

			for (int i = 0; i < 8; i++)
			{
				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 160, 320, 32, this.parent.Var_19d4_Screen1_Rectangle, 0, 128);

				if (this.parent.Array_1946_PlayerColours[i] == 15)
				{
					this.parent.Graphics.ReplaceColor(this.parent.Var_19d4_Screen1_Rectangle, 0, 128, 320, 32, 15, 11);
				}

				if (this.parent.Array_1946_PlayerColours[i] == 7)
				{
					this.parent.Graphics.ReplaceColor(this.parent.Var_19d4_Screen1_Rectangle, 0, 128, 320, 32, 7, 3);
				}

				this.parent.Graphics.ReplaceColor(this.parent.Var_19d4_Screen1_Rectangle, 0, 128, 320, 32, 10, this.parent.Array_1946_PlayerColours[i]);
				this.parent.Graphics.ReplaceColor(this.parent.Var_19d4_Screen1_Rectangle, 0, 128, 320, 32, 2, this.parent.Array_1956[i]);

				for (int j = 0; j < 28; j++)
				{
					this.parent.Array_d4ce[64 + (i * 32 + j)] = this.parent.Graphics.ScreenToBitmap(1, (j % 20) * 16 + 1, ((j / 20) * 16) + 129, 15, 15);
				}
			}
		}

		/// <summary>
		/// Loads government image
		/// </summary>
		public void LoadGovernmentImage()
		{
			//this.oCPU.Log.EnterBlock("F5_0000_1af6()");

			int governmentFileID = (int)this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].GovernmentType / 2;
			bool ancientGovernment = true;

			if (this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].GovernmentType == GovernmentTypeEnum.Communist)
			{
				governmentFileID = 3;
			}
			else
			{
				if (this.parent.GameEngine.F0_1ade_22b5_PlayerHasTechnology(parent.GameData.HumanPlayerID, TechnologyAdvanceEnum.Invention))
				{
					ancientGovernment = false;
				}
			}

			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, $"GOVT{governmentFileID}{(ancientGovernment ? 'A' : 'M')}.PIC", false);
			this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 160, 60, this.parent.Var_19e8_Screen2_Rectangle, 160, 140);
		}

		/// <summary>
		/// Change current government
		/// </summary>
		public void ChangeGovernment()
		{
			//this.oCPU.Log.EnterBlock("F5_0000_1ba2()");

			if (this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].GovernmentType != GovernmentTypeEnum.Anarchy)
			{
				this.parent.Graphics.DrawImage(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, this.parent.Var_19d4_Screen1_Rectangle, 0, 0);

				this.parent.News.F21_0000_0000_ShowNews(-2,
					$"{this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nationality} government\nchanged to " +
					$"{this.parent.Array_1966_GovernmentNames[(int)this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].GovernmentType]}!\n");

				this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 100, 320, 100, 15);

				this.parent.Var_aa_Screen0_Rectangle.FontID = 6;

				this.parent.DrawTools.DrawCenteredStringToScreen0("New Cabinet:", 160, 102, 0);

				this.parent.Var_aa_Screen0_Rectangle.FontID = 2;

				for (int i = 0; i < 4; i++)
				{
					this.parent.Graphics.DrawImage(this.parent.Var_19e8_Screen2_Rectangle, (40 * i) + 160, 140, 40, 60,
						this.parent.Var_aa_Screen0_Rectangle, (80 * i) + 20, 118);

					this.parent.DrawTools.DrawCenteredStringToScreen0(this.parent.Array_2fac[i].Substring(0, this.parent.Array_2fac[i].Length - 1), 
						(80 * i) + 40, ((i & 1) != 0) ? 186 : 180, 0);
				}

				this.parent.Var_aa_Screen0_Rectangle.FontID = 1;

				this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);
				this.parent.Actions.F0_2459_0918_WaitForKeyPressOrMouseClick();
			}
		}

		/// <summary>
		/// Init spaceship data
		/// </summary>
		/// <param name="playerID"></param>
		public void InitSpaceshipData(int playerID)
		{
			//this.oCPU.Log.EnterBlock($"F5_0000_1d1a_InitSpaceshipData({playerID})");

			this.parent.GameData.Players[playerID].SpaceshipETAYear = -1;

			for (int i = 0; i < 15; i++)
			{
				for (int j = 0; j < 12; j++)
				{
					this.parent.GameData.Players[playerID].SpaceshipData[i, j] = -1;
				}
			}
		}
	}
}
