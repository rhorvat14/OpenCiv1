using Avalonia.Media;
using IRB.VirtualCPU;
using OpenCivOne.Graphics;
using System.Text;

namespace OpenCivOne
{
	public class Replay
	{
		private OpenCivOneGame parent;

		private int[] playerIDs = new int[128];
		private GPoint[] playerPositions = new GPoint[128];
		private StreamWriter? replayWriter = null;
		private bool displayingHailTheConquerorMessage = false;
		private int leaderCount = 0;
		private int[] leaderIDs = new int[14];

		public Replay(OpenCivOneGame parent)
		{
			this.parent = parent;
		}

		/// <summary>
		/// Displays a game replay
		/// </summary>
		public void DisplayGameReplay()
		{
			// this.oCPU.Log.EnterBlock("F9_0000_0000()");

			// function body
			int replyType = 0;
			int[] nationalityIDs = new int[8];

			while (replyType < 3)
			{
				if (!this.displayingHailTheConquerorMessage)
				{
					// Instruction address 0x0000:0x001a, size: 5
					replyType = this.parent.MenuBoxDialog.ShowDialog("See Replay?\n No replay\n Quick Replay\n Complete Replay\n Write Replay to Disk\n", 100, 80);
				}
				else
				{
					replyType = 4;
				}

				if (replyType > 0)
				{
					if (replyType == 3)
					{
						try
						{
							// Instruction address 0x0000:0x004a, size: 5
							this.replayWriter = new StreamWriter("REPLAY.TXT");
						}
						catch (Exception e)
						{
							this.parent.MenuBoxDialog.ShowDialog($"File Error: {e.Message}\n", 100, 80);
							this.replayWriter = null;
						}

						if (this.replayWriter == null)
						{
							continue;
						}
						else
						{
							WriteMapToFile(this.replayWriter);
						}
					}
				}
				else
				{
					break;
				}

				this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, this.parent.Var_19d4_Screen1_Rectangle, 0, 0);

				for (int i = 0; i < 128; i++)
				{
					this.playerIDs[i] = -1;
				}

				for (int i = 1; i < 8; i++)
				{
					nationalityIDs[i] = this.parent.GameData.Players[i].NationalityID;
				}

				for (int i = 1; i < 8; i++)
				{
					if (i != this.parent.GameData.HumanPlayerID)
					{
						if ((this.parent.GameData.PlayerIdentityFlags & (0x1 << i)) != 0)
						{
							this.parent.GameData.Players[i].NationalityID = (short)(i + 8);
						}
						else
						{
							this.parent.GameData.Players[i].NationalityID = (short)i;
						}

						NationDefinition nationDefinition = this.parent.GameData.Nations[this.parent.GameData.Players[i].NationalityID];

						this.parent.GameData.Players[i].Nationality = nationDefinition.Nationality;
						this.parent.GameData.Players[i].Nation = nationDefinition.Nation;
					}
				}

				if (replyType != 4)
				{
					// Instruction address 0x0000:0x0126, size: 5
					this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 0);

					for (int i = 1; i < 49; i++)
					{
						for (int j = 0; j < 80; j++)
						{
							// Instruction address 0x0000:0x016c, size: 5
							if (this.parent.MapManagement.GetTerrainType(j, i) != TerrainTypeEnum.Water)
							{
								// Instruction address 0x0000:0x0155, size: 5
								this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 8);
							}
							else
							{
								// Instruction address 0x0000:0x0155, size: 5
								this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 1);
							}
						}
					}
				}

				// For replay debugging
				/*StreamWriter writer = new("replay.txt");
				int numColumns = 16;

				writer.WriteLine($"Size: {this.parent.GameData.ReplayDataLength}");

				for (int i = 0, j = 0; i < this.parent.GameData.ReplayDataLength; i++)
				{
					if (j != 0)
						writer.Write(", ");

					writer.Write($"0x{this.parent.GameData.ReplayData[i]:x2}");

					j++;

					if (j == numColumns)
					{
						writer.WriteLine();
						j = 0;
					}
				}
				writer.Close();*/

				int replyDataPosition = 0;

				while (replyDataPosition < this.parent.GameData.ReplayDataLength)
				{
					int turnCount = (this.parent.GameData.ReplayData[replyDataPosition] & 0xf) + this.parent.GameData.ReplayData[replyDataPosition + 1];
					int replayType = this.parent.GameData.ReplayData[replyDataPosition] >> 4;
					int currentYear = this.parent.GameEngine.TurnCountToYear(turnCount);

					replyDataPosition += 2;

					switch (replayType)
					{
						case 1:
						case 9:
							{
								int playerID = this.parent.GameData.ReplayData[replyDataPosition++];
								int cityNameID = this.parent.GameData.ReplayData[replyDataPosition++];
								int positionX = this.parent.GameData.ReplayData[replyDataPosition++];
								int positionY = this.parent.GameData.ReplayData[replyDataPosition++];

								if (playerID != -1)
								{
									if (replayType == 1)
									{
										for (int i = 0; i < 128; i++)
										{
											if (this.playerIDs[i] == -1)
											{
												this.playerIDs[i] = playerID;
												this.playerPositions[i] = new(positionX, positionY);
												break;
											}
										}

										WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
											$"{this.parent.GameData.Players[playerID].Nation} found the city of {this.parent.GameData.CityNames[cityNameID]}");
									}
									else
									{
										GPoint pt = new(positionX, positionY);

										for (int i = 0; i < 128; i++)
										{
											if (this.playerPositions[i] == pt)
											{
												this.playerIDs[i] = playerID;
												break;
											}
										}

										WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
											$"{this.parent.GameData.Players[playerID].Nation} capture {this.parent.GameData.CityNames[cityNameID]}");
									}
								}
								else
								{
									WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
										$"{this.parent.GameData.CityNames[cityNameID]} destroyed");

									GPoint pt = new(positionX, positionY);

									for (int i = 0; i < 128; i++)
									{
										if (this.playerPositions[i] == pt)
										{
											this.playerIDs[i] = -1;
											break;
										}
									}
								}

								DrawReplayMapCell(positionX, positionY, replyType);

								if (replyType == 1)
								{
									// Instruction address 0x0000:0x03a3, size: 5
									this.parent.CommonTools.WaitTimer(30);
								}
							}
							break;

						case 2:
							{
								int playerID1 = this.parent.GameData.ReplayData[replyDataPosition] >> 4;
								int playerID2 = this.parent.GameData.ReplayData[replyDataPosition++] & 0xf;

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID1].Nation} declare war on {this.parent.GameData.Players[playerID2].Nation}");
							}
							break;

						case 3:
							{
								int playerID1 = this.parent.GameData.ReplayData[replyDataPosition] >> 4;
								int playerID2 = this.parent.GameData.ReplayData[replyDataPosition++] & 0xf;

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID1].Nation} make peace with {this.parent.GameData.Players[playerID2].Nation}");
							}
							break;

						case 5:
							{
								int playerID = this.parent.GameData.ReplayData[replyDataPosition++];
								int technologyType = this.parent.GameData.ReplayData[replyDataPosition++];

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID].Nation} discover {this.parent.GameData.TechnologyAdvances[technologyType].Name}");
							}
							break;

						case 6:
							{
								int playerID = this.parent.GameData.ReplayData[replyDataPosition++];
								int unitType = this.parent.GameData.ReplayData[replyDataPosition++];

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID].Nation} produce first {this.parent.GameData.Units[unitType].Name}");
							}
							break;

						case 8:
							{
								int playerID = this.parent.GameData.ReplayData[replyDataPosition++];
								int governmentType = this.parent.GameData.ReplayData[replyDataPosition++];

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID].Nation} form {this.parent.Array_1966_GovernmentNames[governmentType]}");
							}
							break;

						case 10:
							{
								int playerID = this.parent.GameData.ReplayData[replyDataPosition++];
								int wonderType = this.parent.GameData.ReplayData[replyDataPosition++];

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID].Nation} build {((wonderType < 8) ? "the " : "")}{this.parent.GameData.Wonders[wonderType].Name}");
							}
							break;

						case 11:
							{
								int playerID = this.parent.GameData.HumanPlayerID;
								int cityCount = this.parent.GameData.ReplayData[replyDataPosition++];
								int populationCount1 = this.parent.GameData.ReplayData[replyDataPosition++];
								int populationCount2 = this.parent.GameData.ReplayData[replyDataPosition++];

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation}: {cityCount} cities; " +
									$"{this.parent.GameEngine.PopulationValueToString(populationCount1 + populationCount2)} population");
							}
							break;

						case 12:
							{
								if (replyType == 3)
								{
									StringBuilder replayText = new();
									replayText.Append($"{this.parent.GameEngine.YearToString(currentYear)}: ");

									// Instruction address 0x0000:0x0664, size: 5
									replayText.Append("*** ");

									for (int i = 0; i < 4; i++)
									{
										if ((this.parent.GameData.ReplayData[replyDataPosition] & 0xf0) != 0)
										{
											// Instruction address 0x0000:0x069c, size: 5
											replayText.Append($"{(i * 2) + 1}:{this.parent.GameData.Players[this.parent.GameData.ReplayData[replyDataPosition] >> 4].Nation} ");
										}

										if ((this.parent.GameData.ReplayData[replyDataPosition] & 0xf) != 0)
										{
											// Instruction address 0x0000:0x0714, size: 5
											replayText.Append($"{(i * 2) + 2}:{this.parent.GameData.Players[this.parent.GameData.ReplayData[replyDataPosition] & 0xf].Nation} ");
										}

										replyDataPosition++;
									}

									WriteReplayText(replyType, replayText.ToString());
								}
							}
							break;

						case 13:
							{
								int playerID1 = this.parent.GameData.ReplayData[replyDataPosition++];
								int playerID2 = this.parent.GameData.ReplayData[replyDataPosition++];

								if (replyType == 4 && playerID2 == this.parent.GameData.HumanPlayerID)
								{
									ShowDestroyPlayerWithLeaderAnimation(playerID1, currentYear);
								}

								this.parent.GameData.Players[playerID1].NationalityID ^= 8;

								NationDefinition nationDefinition = this.parent.GameData.Nations[this.parent.GameData.Players[playerID1].NationalityID];

								this.parent.GameData.Players[playerID1].Nationality = nationDefinition.Nationality;
								this.parent.GameData.Players[playerID1].Nation = nationDefinition.Nation;

								WriteReplayText(replyType, $"{this.parent.GameEngine.YearToString(currentYear)}: " +
									$"{this.parent.GameData.Players[playerID1].Nationality} civilization destroyed by {this.parent.GameData.Players[playerID2].Nation}");
							}
							break;
					}

					// !!! To do: Implement cancel button!
					if (replyType == 2 && this.parent.CAPI.getch() == 0x1b)
						break;
				}

				for (int i = 1; i < 8; i++)
				{
					this.parent.GameData.Players[i].NationalityID = (short)nationalityIDs[i];

					if (i != this.parent.GameData.HumanPlayerID)
					{
						NationDefinition nationDefinition = this.parent.GameData.Nations[this.parent.GameData.Players[i].NationalityID];

						this.parent.GameData.Players[i].Nationality = nationDefinition.Nationality;
						this.parent.GameData.Players[i].Nation = nationDefinition.Nation;
					}
				}

				this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);

				if (replyType == 3 && this.replayWriter != null)
				{
					try
					{
						// Instruction address 0x0000:0x088c, size: 5
						this.replayWriter.Close();
					}
					catch { }
				}
			}
		}

		/// <summary>
		/// Writes replay text to screen as well as file (if enabled)
		/// </summary>
		private void WriteReplayText(int replyType, string text)
		{
			//this.CPU.Log.EnterBlock("F9_0000_08a3()");

			// function body
			if (replyType != 4)
			{			
				// Instruction address 0x0000:0x0959, size: 5
				this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 8, 15);

				// Instruction address 0x0000:0x0970, size: 5
				this.parent.DrawTools.DrawStringToScreen0(this.parent.LanguageTools.F0_2f4d_04f7_TrimStringToWidth(text, 312), 4, 1, 0);

				if (replyType == 3 && this.replayWriter != null)
				{
					this.replayWriter.WriteLine(text);
				}
			}
		}

		/// <summary>
		/// Gets nearest player position from playerPositions array
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		/// <returns></returns>
		private int GetNearestPlayerPositionIndex(int x, int y, ref int distance)
		{
			//this.CPU.Log.EnterBlock($"F9_0000_0a64({x}, {y})");

			// function body
			distance = 999;
			int playerPositionIndex = -1;

			for (int i = 0; i < 128; i++)
			{
				if (this.playerIDs[i] != -1)
				{
					// Instruction address 0x0000:0x0a97, size: 5
					int newDistance = this.parent.MapManagement.GetDistance(x, y, this.playerPositions[i]);

					if (newDistance < distance)
					{
						distance = newDistance;
						playerPositionIndex = i;
					}
				}
			}

			return playerPositionIndex;
		}

		/// <summary>
		/// Draws a current replay map cell
		/// </summary>
		/// <param name="x"></param>
		/// <param name="y"></param>
		private void DrawReplayMapCell(int x, int y, int replyType)
		{
			//this.CPU.Log.EnterBlock($"F9_0000_0ac8({x}, {y})");

			// function body
			if (replyType != 4)
			{
				int xMin = this.parent.CommonTools.CheckValueRange(x - 5, 0, 80);
				int xMax = this.parent.CommonTools.CheckValueRange(x + 5, 0, 80);

				int yMin = this.parent.CommonTools.CheckValueRange(y - 5, 2, 46);
				int yMax = this.parent.CommonTools.CheckValueRange(y + 5, 2, 46);

				for (int i = yMin; i < yMax; i++)
				{
					for (int j = xMin; j < xMax; j++)
					{
						if (this.parent.MapManagement.GetTerrainType(j, i) != TerrainTypeEnum.Water)
						{
							int distance = 999;
							int playerPositionIndex = GetNearestPlayerPositionIndex(j, i, ref distance);

							if (distance >= 6 || this.parent.MapManagement.F0_2aea_1942_GetGroupID(j, i) != 
								this.parent.MapManagement.F0_2aea_1942_GetGroupID(this.playerPositions[playerPositionIndex]))
							{
								// Instruction address 0x0000:0x0b84, size: 5
								this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 8);
							}
							else
							{
								if (distance != 0)
								{
									// Instruction address 0x0000:0x0b84, size: 5
									this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 
										this.parent.Array_1946_PlayerColours[this.playerIDs[playerPositionIndex]]);
								}
								else
								{
									if (this.playerIDs[playerPositionIndex] != 1)
									{
										// Instruction address 0x0000:0x0b84, size: 5
										this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 15);
									}
									else
									{
										// Instruction address 0x0000:0x0b84, size: 5
										this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, j * 4, (i * 4) + 4, 4, 4, 7);
									}
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Writes map to replay file in text form
		/// </summary>
		private void WriteMapToFile(StreamWriter writer)
		{
			//this.CPU.Log.EnterBlock("F9_0000_0c30()");

			// function body
			for (int i = 0; i < 50; i++)
			{
				char[] mapLine = new char[80];

				for (int j = 0; j < 80; j++)
				{
					if (this.parent.MapManagement.GetTerrainType(j, i) != TerrainTypeEnum.Water)
					{
						bool cityFound = false;

						for (int k = 0; k < 256; k++)
						{
							City city = this.parent.GameData.Cities[k];

							if (city.PlayerID != -1 && city.Position.X == j && city.Position.Y == i)
							{
								cityFound = true;
								break;
							}
						}
						if (cityFound)
						{
							mapLine[j] = '*';
						}
						else
						{
							mapLine[j] = '.';
						}
					}
					else
					{
						mapLine[j] = ' ';
					}
				}

				// Instruction address 0x0000:0x0d30, size: 5
				writer.WriteLine(new string(mapLine));
			}
		}

		/// <summary>
		/// Displays "The entire world hails ... the CONQUEROR!" message
		/// </summary>
		public void DisplayHailTheConquerorMessage()
		{
			//this.CPU.Log.EnterBlock("F9_0000_0dde()");

			// function body
			this.displayingHailTheConquerorMessage = true;

			// Instruction address 0x0000:0x0dea, size: 5
			this.parent.CommonTools.StopPaletteCycleSlots();

			this.leaderCount = 0;

			for (int i = 0; i < 14; i++)
			{
				this.leaderIDs[i] = -1;
			}

			// Instruction address 0x0000:0x0e27, size: 5
			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 0);

			this.parent.Var_aa_Screen0_Rectangle.FontID = 6;

			DisplayGameReplay();

			// Instruction address 0x0000:0x0e53, size: 5
			this.parent.CommonTools.PlayTune(
				this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].LongTune, 3);

			// Instruction address 0x0000:0x0e7f, size: 5
			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 18, 150, 284, 32, 34);

			// Instruction address 0x0000:0x0ea7, size: 5
			this.parent.DrawTools.DrawCenteredStringWithShadowToScreen0("The entire world hails", 160, 152, 23, 20);
			
			// Instruction address 0x0000:0x0f09, size: 5
			this.parent.DrawTools.DrawCenteredStringWithShadowToScreen0($"{this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Name} the CONQUEROR!", 160, 168, 23, 20);

			// Instruction address 0x0000:0x0f35, size: 5
			this.parent.CommonTools.ClearKeyboardAndMouseEvents();

			// Instruction address 0x0000:0x0f3a, size: 5
			this.parent.Segment_2459.F0_2459_0918_WaitForKeyPressOrMouseClick();

			// Instruction address 0x0000:0x0f43, size: 5
			this.parent.CommonTools.PlayTune(1, 0);

			this.parent.Var_aa_Screen0_Rectangle.FontID = 1;

			// Instruction address 0x0000:0x0f6a, size: 5
			this.parent.GameEngine.F0_1238_1b44_RedrawMapWithBlankingEffect();

			this.displayingHailTheConquerorMessage = false;
		}

		/// <summary>
		/// Shows the leader animation dialog with destroy civilization text
		/// </summary>
		/// <param name="playerID"></param>
		/// <param name="currentYear"></param>
		private void ShowDestroyPlayerWithLeaderAnimation(int playerID, int currentYear)
		{
			//this.CPU.Log.EnterBlock($"F9_0000_0f79({playerID}, {currentYear})");

			// function body
			int leaderID = this.parent.Array_3938_NationalityIDToLeaderID[this.parent.GameData.Players[playerID].NationalityID];
			
			// Instruction address 0x0000:0x0ff5, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, $"KING{leaderID:00}.PIC", 0);

			// Instruction address 0x0000:0x1011, size: 5
			int leaderBitmap = this.parent.Graphics.F0_VGA_0b85_ScreenToBitmap(1, 181, 67, 139, 133);

			// Instruction address 0x0000:0x102d, size: 5
			int leaderFace1 = this.parent.Graphics.F0_VGA_0b85_ScreenToBitmap(1, 1, 51, 59, 49);

			// Instruction address 0x0000:0x1049, size: 5
			int leaderFace2 = this.parent.Graphics.F0_VGA_0b85_ScreenToBitmap(1, 1, 151, 59, 49);

			// Instruction address 0x0000:0x1061, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SLAM1.PIC", 0);

			// Instruction address 0x0000:0x1079, size: 5
			this.parent.CommonTools.TransformPaletteToColor(5, Color.FromRgb(0, 0, 0));

			// Instruction address 0x0000:0x1099, size: 5
			this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);

			// Instruction address 0x0000:0x10ce, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 133, "SLAM2.PIC", 0);

			for (int i = 0; i < 14; i++)
			{
				if (this.leaderIDs[i] != -1)
				{
					int leaderID1 = this.leaderIDs[i];

					// Instruction address 0x0000:0x114d, size: 5
					this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 1 + ((leaderID1 % 7) * 28), 133 + ((leaderID1 / 7) * 34), 27, 33,
						this.parent.Var_aa_Screen0_Rectangle, 8 + ((i % 7) * 46), 49 - ((i / 7) * 42));
				}
			}

			// Instruction address 0x0000:0x11b3, size: 5
			this.parent.Graphics.F0_VGA_0c3e_DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, 90, 0, leaderBitmap);

			int faceX = this.parent.Array_36fa_10_KingFace[leaderID].X - 90 - this.parent.Array_36fa_12_KingFace[leaderID].X;
			int faceY = this.parent.Array_36fa_10_KingFace[leaderID].Y - 64 - this.parent.Array_36fa_12_KingFace[leaderID].Y;
			
			// Instruction address 0x0000:0x11cb, size: 5
			this.parent.Graphics.F0_VGA_0c3e_DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, faceX, faceY - 2, leaderFace1);

			// Instruction address 0x0000:0x11e9, size: 5
			this.parent.CommonTools.PlayTune(this.parent.GameData.Nations[this.parent.GameData.Players[playerID].NationalityID].LongTune, 3);

			byte[] palette; // 0xc1d6
			byte[] palette1; // 0xbdee

			// Instruction address 0x0000:0x1210, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(-1, 0, 0, $"KING{leaderID:00}.PAL", out palette);

			// Instruction address 0x0000:0x1220, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(-1, 0, 0, "SLAM1.PAL", out palette1);

			for (int i = 192; i < 432; i++) // 192 / 3 = 64; 432 / 3 = 144; 144 - 64 = 80; 432 - 192 = 240 / 3 = 80
			{
				//this.oCPU.WriteUInt8(this.oCPU.DS.UInt16, (ushort)(0xbdf4 + i), this.oCPU.ReadUInt8(this.oCPU.DS.UInt16, (ushort)(0xc1dc + i)));

				palette1[i + 6] = palette[i + 6];
			}

			// Instruction address 0x0000:0x124c, size: 5
			this.parent.CommonTools.TransformPalette(8, palette1);

			int leaderIDIndex = ((this.leaderCount / 7) & 0xff00) >> 8;

			if ((leaderIDIndex & 0x1) != 0)
			{
				leaderIDIndex = 6 - (leaderIDIndex >> 1);
			}
			else
			{
				leaderIDIndex >>= 1;
			}

			if (this.leaderCount >= 7)
			{
				leaderIDIndex += 7;
			}

			this.leaderCount++;
			this.leaderIDs[leaderIDIndex] = leaderID;

			// Instruction address 0x0000:0x129e, size: 5
			this.parent.CommonTools.ResetWaitTimer();

			// Instruction address 0x0000:0x12ab, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SLAM1.PIC", 0);

			// Instruction address 0x0000:0x12c5, size: 5
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 133, "SLAM2.PIC", 0);

			for (int i = 0; i < 14; i++)
			{
				if (this.leaderIDs[i] != -1)
				{
					int leaderID1 = this.leaderIDs[i];

					// Instruction address 0x0000:0x1344, size: 5
					this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 1 + ((leaderID1 % 7) * 28), 133 + ((leaderID1 / 7) * 34), 27, 33,
						this.parent.Var_19d4_Screen1_Rectangle, 8 + ((i % 7) * 46), 49 - ((i / 7) * 42));
				}
			}

			while (this.parent.CommonTools.GetTimerValue() < 240)
			{ }

			// Instruction address 0x0000:0x13f3, size: 5
			this.parent.DrawTools.DrawCenteredStringWithShadowToScreen0($"{this.parent.GameEngine.YearToString(currentYear)}: " +
				$"{this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].Nation} destroy", 160, 152, 23, 20);
			
			// Instruction address 0x0000:0x1464, size: 5
			this.parent.DrawTools.DrawCenteredStringWithShadowToScreen0($"the {this.parent.GameData.Players[playerID].Nationality} civilization!", 160, 168, 23, 20);

			// Instruction address 0x0000:0x14ae, size: 5
			this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_aa_Screen0_Rectangle, 0, 133, 320, 67, this.parent.Var_19d4_Screen1_Rectangle, 0, 133);

			// Instruction address 0x0000:0x14c6, size: 5
			this.parent.Graphics.F0_VGA_0c3e_DrawBitmapToScreen(this.parent.Var_aa_Screen0_Rectangle, faceX, faceY - 2, leaderFace2);

			// Instruction address 0x0000:0x14d1, size: 5
			this.parent.Graphics.FreeResource(leaderBitmap, "");
			this.parent.Graphics.FreeResource(leaderFace1, "");
			this.parent.Graphics.FreeResource(leaderFace2, "");

			// Instruction address 0x0000:0x14dd, size: 5
			this.parent.CommonTools.PlayTune(1, 0);

			// Instruction address 0x0000:0x14e9, size: 5
			this.parent.CommonTools.WaitTimer(60);

			// Instruction address 0x0000:0x1508, size: 5
			this.parent.CommonTools.PlayTune(this.parent.GameData.Nations[this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].NationalityID].LongTune, 3);

			// Instruction address 0x0000:0x1518, size: 5
			this.parent.Graphics.F0_VGA_06b7_DrawScreenToScreen0WithEffect(1);

			// Instruction address 0x0000:0x1538, size: 5
			this.parent.Graphics.F0_VGA_07d8_DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);

			// Instruction address 0x0000:0x1543, size: 5
			this.parent.Graphics.F0_VGA_06b7_DrawScreenToScreen0WithEffect(0);

			// Instruction address 0x0000:0x154f, size: 5
			this.parent.CommonTools.PlayTune(1, 0);
		}

		/// <summary>
		/// Adds replay data with 1 parameter
		/// </summary>
		/// <param name="replayID"></param>
		/// <param name="data1"></param>
		public void AddReplayData(ushort replayID, byte data1)
		{
			//this.oCPU.Log.EnterBlock($"F0_1866_250e_AddReplayData({replayID}, {data1})");

			// function body
			if (this.parent.GameData.ReplayDataLength + 3 < 0x1000)
			{
				ushort usTemp = (ushort)((replayID << 12) | ((ushort)this.parent.GameData.TurnCount & 0xfff));

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)((usTemp & 0xff00) >> 8);
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)(usTemp & 0xff);

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data1;
			}
		}

		/// <summary>
		/// Adds replay data with 2 parameters
		/// </summary>
		/// <param name="replayID"></param>
		/// <param name="data1"></param>
		/// <param name="data2"></param>
		public void AddReplayData(ushort replayID, byte data1, byte data2)
		{
			//this.oCPU.Log.EnterBlock($"F0_1866_250e_AddReplayData({replayID}, {data1}, {data2})");

			// function body
			if (this.parent.GameData.ReplayDataLength + 4 < 0x1000)
			{
				ushort usTemp = (ushort)((replayID << 12) | ((ushort)this.parent.GameData.TurnCount & 0xfff));

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)((usTemp & 0xff00) >> 8);
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)(usTemp & 0xff);

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data1;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data2;
			}
		}

		/// <summary>
		/// Adds replay data with 3 parameters
		/// </summary>
		/// <param name="replayID"></param>
		/// <param name="data1"></param>
		/// <param name="data2"></param>
		/// <param name="data3"></param>
		public void AddReplayData(ushort replayID, byte data1, byte data2, byte data3)
		{
			//this.oCPU.Log.EnterBlock($"F0_1866_250e_AddReplayData({replayID}, {data1}, {data2}, {data3})");

			// function body
			if (this.parent.GameData.ReplayDataLength + 5 < 0x1000)
			{
				ushort usTemp = (ushort)((replayID << 12) | ((ushort)this.parent.GameData.TurnCount & 0xfff));

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)((usTemp & 0xff00) >> 8);
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)(usTemp & 0xff);

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data1;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data2;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data3;
			}
		}

		/// <summary>
		/// Adds replay data with 4 parameters
		/// </summary>
		/// <param name="replayID"></param>
		/// <param name="data1"></param>
		/// <param name="data2"></param>
		/// <param name="data3"></param>
		/// <param name="data4"></param>
		public void AddReplayData(ushort replayID, byte data1, byte data2, byte data3, byte data4)
		{
			//this.oCPU.Log.EnterBlock($"F0_1866_250e_AddReplayData({replayID}, {data1}, {data2}, {data3}, {data4})");

			// function body
			if (this.parent.GameData.ReplayDataLength + 6 < 0x1000)
			{
				ushort usTemp = (ushort)((replayID << 12) | ((ushort)this.parent.GameData.TurnCount & 0xfff));

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)((usTemp & 0xff00) >> 8);
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = (byte)(usTemp & 0xff);

				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data1;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data2;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data3;
				this.parent.GameData.ReplayData[this.parent.GameData.ReplayDataLength++] = data4;
			}
		}
	}
}
