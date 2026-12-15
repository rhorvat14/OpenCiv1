using Avalonia.Media;
using System.Diagnostics;

namespace OpenCiv1
{
	public class StartGame
	{
		private OpenCiv1Game parent;

		public StartGame(OpenCiv1Game parent)
		{
			this.parent = parent;
		}

		/// <summary>
		/// Main game entry
		/// </summary>
		public void StartMainGame()
		{
			// this.oCPU.Log.EnterBlock("F0_11a8_0008_Main()");

			// Main menu selection
			this.parent.MainIntro.F2_0000_0000_ShowMainGameIntro();
			
			// Game type, load, etc. menu
			// And then after menu Intro
			ShowLogoAndMainGameMenu();

			// Start Game menu, level, tribe, name
			if (this.parent.Var_6b32_SelectedGameType == 0 || this.parent.Var_6b32_SelectedGameType == 2 || this.parent.Var_6b32_SelectedGameType == 3)
			{
				this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "DIFFS.PIC", true);
				this.parent.StartGameMenu.InitNewGameData();
			}

			this.parent.StartGameMenu.LoadGovernmentImage();

			if (this.parent.Var_6b32_SelectedGameType == 1)
			{
				this.parent.Var_d4cc_MapViewX = this.parent.GameData.Players[this.parent.GameData.HumanPlayerID].XStart - 7;
				this.parent.Var_d75e_MapViewY = 19;

				this.parent.GameEngine.F0_1238_1b44_RedrawMapWithBlankingEffect();
			}

			this.parent.Var_dc48_GameEndType = 0;

			while (this.parent.Var_dc48_GameEndType == 0)
			{
				this.parent.GameEngine.F0_1238_0092_GameTurn();
			}
		
			this.parent.CommonTools.PlayTune(0, 0);
			this.parent.CommonTools.CloseSoundEngine();
			this.parent.CommonTools.StopGameMainTimer();
		}

		/// <summary>
		/// Shows game logo and main game menu
		/// </summary>
		public void ShowLogoAndMainGameMenu()
		{
			//this.oCPU.Log.EnterBlock("F0_11a8_0486_LogoAndMainGameMenu()");

			this.parent.Var_d76a_EarthMap = false;

			while (this.parent.Var_6b32_SelectedGameType == -1)
			{
				this.parent.Var_6b32_SelectedGameType = this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox(
					" Start a New Game\n Load a Saved Game\n EARTH\n Customize World\n View Hall of Fame\n", 100, 140, true, false, true);

				int timerValue = 0;
				do
				{
					timerValue = this.parent.CommonTools.SoundEngineTimer();

					if (timerValue <= 5269) break;

					timerValue -= 5269;
					timerValue %= 288;
				}
				while (timerValue != 0);

				this.parent.CommonTools.PlayTune(1, 0);

				switch (this.parent.Var_6b32_SelectedGameType)
				{
					case 0:
						this.parent.Var_7ef6_PlanetLandMass = 1;
						this.parent.Var_7ef8_PlanetTemperature = 1;
						this.parent.Var_7efa_PlanetClimate = 1;
						this.parent.Var_7efc_PlanetAge = 1;

						// Intro...
						this.parent.MapInitAndIntro.GenerateNewMap();

						this.parent.Var_aa_Screen0_Rectangle.ScreenID = 0;

						this.parent.Graphics.DrawScreenToScreen0WithEffect(0);
						this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SP299.PIC", false);
						this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 160, 50, 160, 150, this.parent.Var_19e8_Screen2_Rectangle, 160, 50);
						break;

					case 1:
						if (this.parent.LoadAndSave.ShowLoadGameDialog() == -1)
						{
							this.parent.Var_6b32_SelectedGameType = -1;
						}
						else
						{
							this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 7);
						}
						break;

					case 2:
						this.parent.Var_d76a_EarthMap = true;

						this.parent.MapInitAndIntro.GenerateNewMap();

						this.parent.Var_aa_Screen0_Rectangle.ScreenID = 0;

						this.parent.Graphics.DrawScreenToScreen0WithEffect(0);
						this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SP299.PIC", false);
						this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 160, 50, 160, 150, this.parent.Var_19e8_Screen2_Rectangle, 160, 50);
						break;

					case 3:
						this.parent.CommonTools.TransformPaletteToColor(5, Color.FromRgb(0, 0, 0));
						this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 0);
						this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "CUSTOM.PIC", true);
						this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 0, 0, 320, 200, this.parent.Var_aa_Screen0_Rectangle, 0, 0);

						this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = 1;
						this.parent.Var_7ef6_PlanetLandMass = -1;

						while (this.parent.Var_7ef6_PlanetLandMass == -1)
						{
							this.parent.Var_7ef6_PlanetLandMass = this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox("LAND MASS:\n Small\n Normal\n Large\n", 200, 1, false, true, true);

							if (this.parent.Var_7ef6_PlanetLandMass != -1 && this.parent.Var_2f9c_MenuBoxHelpRequested)
							{
								this.parent.Help.F4_0000_0000_DisplayHelpContent("Land");

								this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = this.parent.Var_7ef6_PlanetLandMass;
								this.parent.Var_7ef6_PlanetLandMass = -1;
							}
						}

						this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = 1;
						this.parent.Var_7ef8_PlanetTemperature = -1;

						while (this.parent.Var_7ef8_PlanetTemperature == -1)
						{
							this.parent.Var_7ef8_PlanetTemperature = this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox("TEMPERATURE:\n Cool\n Temperate\n Warm\n", 200, 51, false, true, true);

							if (this.parent.Var_7ef8_PlanetTemperature != -1 && this.parent.Var_2f9c_MenuBoxHelpRequested)
							{
								this.parent.Help.F4_0000_0000_DisplayHelpContent("Temperature");

								this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = this.parent.Var_7ef8_PlanetTemperature;
								this.parent.Var_7ef8_PlanetTemperature = -1;
							}
						}

						this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = 1;
						this.parent.Var_7efa_PlanetClimate = -1;

						while (this.parent.Var_7efa_PlanetClimate == -1)
						{
							this.parent.Var_7efa_PlanetClimate = this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox("CLIMATE:\n Arid\n Normal\n Wet\n", 200, 101, false, true, true);

							if (this.parent.Var_7efa_PlanetClimate != -1 && this.parent.Var_2f9c_MenuBoxHelpRequested)
							{
								this.parent.Help.F4_0000_0000_DisplayHelpContent("Climate");

								this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = this.parent.Var_7efa_PlanetClimate;
								this.parent.Var_7efa_PlanetClimate = -1;
							}
						}

						this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = 1;
						this.parent.Var_7efc_PlanetAge = -1;

						while (this.parent.Var_7efc_PlanetAge == -1)
						{
							this.parent.Var_7efc_PlanetAge = this.parent.MenuBoxDialog.F0_2d05_0031_ShowMenuBox("AGE:\n 3 billion years\n 4 billion years\n 5 billion years\n", 200, 151, false, true, true);

							if (this.parent.Var_7efc_PlanetAge != -1 && this.parent.Var_2f9c_MenuBoxHelpRequested)
							{
								this.parent.Help.F4_0000_0000_DisplayHelpContent("Age");

								this.parent.Var_2f9a_MenuBoxDefaultOptionIndex = this.parent.Var_7efc_PlanetAge;
								this.parent.Var_7efc_PlanetAge = -1;
							}
						}

						// Intro...
						this.parent.MapInitAndIntro.GenerateNewMap();

						this.parent.Var_aa_Screen0_Rectangle.ScreenID = 0;

						this.parent.Graphics.DrawScreenToScreen0WithEffect(0);
						this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(1, 0, 0, "SP299.PIC", false);
						this.parent.Graphics.DrawImage(this.parent.Var_19d4_Screen1_Rectangle, 160, 50, 160, 150, this.parent.Var_19e8_Screen2_Rectangle, 160, 50);
						break;

					case 4:
						this.parent.HallOfFame.F3_0000_002b_ReadHallOfFameFromFile();
						this.parent.HallOfFame.F3_0000_00d7_ShowHallOfFameWindow(-1);

						this.parent.Var_6b32_SelectedGameType = -1;
						break;

					default:
						this.parent.Var_6b32_SelectedGameType = -1;
						break;
				}
			}

			this.parent.StartGameMenu.LoadGameBitmaps();

			this.parent.Var_2f98_PatternAvailable = true;

			if (this.parent.Var_6b32_SelectedGameType == 0 || this.parent.Var_6b32_SelectedGameType == 2 || this.parent.Var_6b32_SelectedGameType == 3)
			{
				this.parent.CommonTools.TransformPaletteToColor(5, Color.FromRgb(0, 0, 0));
			}

			this.parent.DrawTools.FillRectangle(this.parent.Var_aa_Screen0_Rectangle, 0, 0, 320, 200, 0);
			this.parent.ImageTools.F0_2fa1_01a2_LoadBitmapOrPalette(-1, 0, 0, "SP257.PIC", true);
			this.parent.CommonTools.AddDefaultPaletteCycleSlots();
		}
	}
}
