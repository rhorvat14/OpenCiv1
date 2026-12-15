using Avalonia.Controls;
using Avalonia.Media;
using IRB.RNG;
using OpenCiv1.Graphics;
using OpenCiv1.UI;
using SkiaSharp;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace OpenCiv1
{
	public partial class OpenCiv1Game
	{
		public static readonly GPoint InvalidPosition = new GPoint(-1);

		//private static bool enableLog = false;

		private Window mainWindow;

		#region Game object definitions
		private StartGame startGame;
		private Animations animations;
		private CommonTools commonTools;
		private GameEngine gameEngine;
		private MenuBoxDialog menuBoxDialog;
		private PlayerTurn playerTurn;
		private DrawTools drawTools;
		private ImageTools imageTools;
		private LanguageTools languageTools;
		private MapManagement mapManagement;
		private UnitManagement unitManagement;
		private UnitGoTo unitGoTo;
		private Actions actions;
		private AIEngine aiEngine;
		private CityWorker cityWorker;
		private AttackActions attackActions;
		private Diplomacy diplomacy;
		private Menus menus;
		private MainIntro mainIntro;
		private LeaderInteraction leaderInteraction;
		private MapInitAndIntro mapInitAndIntro;
		private Help help;
		private LoadAndSave loadAndSave;
		private HallOfFame hallOfFame;
		private StartGameMenu startGameMenu;
		private TextBoxDialogues textBoxDialogues;
		private Encyclopedia encyclopedia;
		private News news;
		private CityView cityView;
		private Spaceship spaceship;
		private DiplomatActions diplomatActions;
		private Replay replay;
		private Reports reports;
		private Palace palace;
		private ShowDebugDetails showDebugDetails;
		private Secession secession;
		private GDriver graphics;
		private NSound sound;
		#endregion

		private static string gameResourcePath = "";
		private static string gameMainPath = "";
		private static string gameSavePath = "";

		private GlobalPreferences globalPreferences;
		private GameData gameData;
		private bool applicationExit = false;

		private MT19937 gameRNG = new MT19937();

		// Graphics
		public static readonly object GraphicsLock = new();

		// Keyboard
		public static readonly object KeyboardAndMouseLock = new();
		private Queue<int> keys = new Queue<int>();

		// Mouse
		private List<MouseEvent> mouseEvents = new List<MouseEvent>();
		private MouseEvent lastMouseEvent = new MouseEvent(new GPoint(160, 100), MouseButtonsEnum.None);

		static OpenCiv1Game()
		{
			char separator = Path.DirectorySeparatorChar;
			string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

#if DEBUG
			if (Environment.OSVersion.Platform == PlatformID.Win32NT)
			{
				gameResourcePath = $"C:{separator}Dos{separator}Civ1{separator}";
			}
			else
			{
				gameResourcePath = $"{userProfilePath}{separator}Dos{separator}Civ1{separator}";
			}
#else
			gameResourcePath = $"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}{separator}";
#endif

			gameMainPath = $"{userProfilePath}{separator}Games{separator}OpenCiv1";
			gameSavePath = $"{gameMainPath}{separator}Saves";

		}

		public OpenCiv1Game(Window mainWindow)
		{
			this.mainWindow = mainWindow;
			/*this.oLog = new LogWrapper($"{VCPU.AssemblyPath}Log.txt", enableLog);
			this.oInterruptLog = new LogWrapper($"{VCPU.AssemblyPath}InterruptLog.txt", enableLog);
			this.oGoToLog = new LogWrapper($"{VCPU.AssemblyPath}GoToLog.txt", enableLog);*/

			this.gameData = new GameData();

			try
			{
				if (!Path.Exists(OpenCiv1Game.MainPath))
				{
					Directory.CreateDirectory(OpenCiv1Game.MainPath);
				}

				if (!Path.Exists(OpenCiv1Game.SavePath))
				{
					Directory.CreateDirectory(OpenCiv1Game.SavePath);
				}
			}
			catch (Exception e)
			{
				throw new Exception($"Could not create necessary game paths. The error is '{e.Message}'");
			}

			this.globalPreferences = GlobalPreferences.DeSerializeFromJSON(this, OpenCiv1Game.MainPath);

			#region Initialize game objects
			this.graphics = new GDriver(this);
			this.sound = new NSound(this);

			this.startGame = new StartGame(this);
			this.animations = new Animations(this);
			this.commonTools = new CommonTools(this);
			this.gameEngine = new GameEngine(this);
			this.menuBoxDialog = new MenuBoxDialog(this);
			this.playerTurn = new PlayerTurn(this);
			this.drawTools = new DrawTools(this);
			this.imageTools = new ImageTools(this);
			this.languageTools = new LanguageTools(this);
			this.mapManagement = new MapManagement(this);
			this.unitManagement = new UnitManagement(this);
			this.unitGoTo = new UnitGoTo(this);
			this.actions = new Actions(this);
			this.aiEngine = new AIEngine(this);
			this.cityWorker = new CityWorker(this);
			this.attackActions = new AttackActions(this);
			this.diplomacy = new Diplomacy(this);
			this.menus = new Menus(this);
			this.mainIntro = new MainIntro(this);
			this.leaderInteraction = new LeaderInteraction(this);
			this.mapInitAndIntro = new MapInitAndIntro(this);
			this.help = new Help(this);
			this.loadAndSave = new LoadAndSave(this);
			this.hallOfFame = new HallOfFame(this);
			this.startGameMenu = new StartGameMenu(this);
			this.textBoxDialogues = new TextBoxDialogues(this);
			this.encyclopedia = new Encyclopedia(this);
			this.news = new News(this);
			this.cityView = new CityView(this);
			this.spaceship = new Spaceship(this);
			this.diplomatActions = new DiplomatActions(this);
			this.replay = new Replay(this);
			this.reports = new Reports(this);
			this.palace = new Palace(this);
			this.showDebugDetails = new ShowDebugDetails(this);
			this.secession = new Secession(this);
			#endregion

			/*string[] aFiles = Directory.GetFiles(this.oParent.ResourcePath, "*.pic");

			for (int i = 0; i < aFiles.Length; i++)
			{
				WriteImage(aFiles[i], @"Z:\Civilization\Images\" + Path.GetFileNameWithoutExtension(aFiles[i]) + ".png");
			}*/

			/*byte[] palette;
			var colors = GBitmap.ReadPaletteFromPICFile(@"Z:\Games\Civilization\Civ I\Dos\Installed\CIV1.5\sp256.pal", out palette);

			StreamWriter writer = new StreamWriter("palette.txt");

			for (int i = 0; i < colors.Count; i++)
			{
				Color colour = colors[i].Value;

				writer.WriteLine($"new Color(0, {colour.R}, {colour.G}, {colour.B}),");
			}

			writer.Close();*/
		}

		private void WriteImage(string fileIn, string fileOut)
		{
			byte[] palette;
			GBitmap? originalBitmap = GBitmap.FromPICFile(fileIn, out palette, true);

			if (originalBitmap != null)
			{
				int width = originalBitmap.Width;
				int height = originalBitmap.Height;
				SKBitmap skBitmap = new SKBitmap(width, height, SKColorType.Rgba8888, SKAlphaType.Unpremul);

				for (int y = 0; y < height; y++)
				{
					for (int x = 0; x < width; x++)
					{
						Color color = originalBitmap.Palette[originalBitmap.GetPixel(x, y)];

						skBitmap.SetPixel(x, y, new SKColor(color.R, color.G, color.B));
					}
				}

				FileStream output = new FileStream(fileOut, FileMode.Create);
				skBitmap.Encode(output, SKEncodedImageFormat.Png, 80);
				output.Close();
			}
		}

		public void Start()
		{
			#region Check if all game resources are present
			// Check for Default directory and individual Resource files
			if (!string.IsNullOrEmpty(OpenCiv1Game.ResourcePath) && !Directory.Exists(OpenCiv1Game.ResourcePath))
			{
				throw new ResourceMissingException($"Resource path not found at '{OpenCiv1Game.ResourcePath}'.");
			}

			string[] resourceFiles = new string[] {
				"adscreen.pic", "arch.pic", "back0a.pic", "back0m.pic", "back1a.pic", "back1m.pic", "back2a.pic", "back2m.pic",
				"back3a.pic", "birth0.pic", "birth1.pic", "birth2.pic", "birth3.pic", "birth4.pic", "birth5.pic", "birth6.pic",
				"birth7.pic", "birth8.pic", "castle0.pic", "castle1.pic", "castle2.pic", "castle3.pic", "castle4.pic", "cback.pic",
				"cbacks1.pic", "cbacks2.pic", "cbacks3.pic", "cbrush0.pic", "cbrush1.pic", "cbrush2.pic", "cbrush3.pic",
				"cbrush4.pic", "cbrush5.pic", "civ.exe", "citypix1.pic", "citypix2.pic", "citypix3.pic", "custom.pic", "diffs.pic",
				"discovr1.pic", "discovr2.pic", "docker.pic", "govt0a.pic", "govt0m.pic", "govt1a.pic", "govt1m.pic", "govt2a.pic",
				"govt2m.pic", "govt3a.pic", "hill.pic", "iconpg1.pic", "iconpg2.pic", "iconpg3.pic", "iconpg4.pic", "iconpg5.pic",
				"iconpg6.pic", "iconpg7.pic", "iconpg8.pic", "iconpga.pic", "iconpgb.pic", "iconpgc.pic", "iconpgd.pic",
				"iconpge.pic", "iconpgt1.pic", "iconpgt2.pic", "invader2.pic", "invader3.pic", "invaders.pic", "king00.pic",
				"king01.pic", "king02.pic", "king03.pic", "king04.pic", "king05.pic", "king06.pic", "king07.pic", "king08.pic",
				"king09.pic", "king10.pic", "king11.pic", "king12.pic", "king13.pic", "kink00.pic", "kink03.pic", "logo.pic",
				"love1.pic", "love2.pic", "map.pic", "nuke1.pic", "planet1.pic", "planet2.pic", "pop.pic", "riot.pic", "riot2.pic",
				"sad.pic", "settlers.pic", "slag2.pic", "slam1.pic", "slam2.pic", "sp257.pic", "sp299.pic", "spacest.pic",
				"sprites.pic", "ter257.pic", "torch.pic", "wonders.pic", "wonders2.pic", "back0a.pal", "back0m.pal", "back1a.pal",
				"back1m.pal", "back2a.pal", "back2m.pal", "back3a.pal", "birth0.pal", "birth1.pal", "birth2.pal", "birth3.pal",
				"birth4.pal", "birth5.pal", "birth6.pal", "birth7.pal", "birth8.pal", "discovr1.pal", "discovr2.pal", "hill.pal",
				"iconpg1.pal", "iconpga.pal", "king00.pal", "king01.pal", "king02.pal", "king03.pal", "king04.pal", "king05.pal",
				"king06.pal", "king07.pal", "king08.pal", "king09.pal", "king10.pal", "king11.pal", "king12.pal", "king13.pal",
				"slam1.pal", "sp256.pal", "sp257.pal", "blurb0.txt", "blurb1.txt", "blurb2.txt", "blurb3.txt", "blurb4.txt",
				"credits.txt", "error.txt", "help.txt", "intro.txt", "intro3.txt", "king.txt", "produce.txt", "story.txt"
			};

			for (int i = 0; i < resourceFiles.Length; i++)
			{
				string sFilePath = $"{OpenCiv1Game.ResourcePath}{resourceFiles[i].ToUpper()}";

				if (!File.Exists(sFilePath))
				{
					throw new ResourceMissingException($"Missing resource file '{sFilePath}'. Please ensure that the file exists at specified path.");
				}
			}
			#endregion

			/*
			// Old Random number generator test. The old RNG generates numbers in the range of [0...maxvalue)
			// Meaning for maxvalue of 2 the results are [0, 1]
			srand((short)(System.Environment.TickCount & 0x7fff));

			for (int i = 0; i < 100000; i++)
			{
				short value = rand1(10);

				if (value == 10)
				{
					Console.WriteLine($"Found number {value}");
				}
			}//*/

			// Call our StartGame function
			this.StartGame.StartMainGame();

			this.Exit(0);
		}

		/*private uint rndseed = 0;

		public void srand(short seed)
		{
			rndseed = (uint)seed;
		}

		public short rand()
		{
			uint temp = (rndseed * 0x343FD) + 0x269EC3;
			rndseed = temp;

			return (short)((temp >> 16) & 0x7fff);
		}

		// Seg16.Fn2()
		public short rand1(short maxvalue)
		{
			uint temp = (uint)rand() * (uint)maxvalue;

			return (short)((temp >> 15) & 0x7fff);
		}//*/

		public void Exit(int code)
		{
			//this.oParent.Log.WriteLine($"Exiting program with code {code}");

			throw new ApplicationExitException();
			//Environment.Exit(code);
		}

		public void OnApplicationExit()
		{
			this.applicationExit = true;
		}

		/// <summary>
		/// Normalizes DOS file names and removes leading drive letter if present
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static string GetDOSFileName(string path)
		{
			string filename = path;

			if (filename.IndexOf(':') == 1)
			{
				filename = filename.Substring(2);
			}

			if (filename.IndexOf('\\') > 0)
			{
				filename = filename.Substring(filename.LastIndexOf('\\') + 1);
			}

			return filename.ToUpper();
		}

		/// <summary>
		/// Tests if a key press is available to consume
		/// </summary>
		/// <returns></returns>
		public int kbhit()
		{
			if (this.applicationExit)
			{
				throw new ApplicationExitException();
			}

			return (this.keys.Count > 0) ? -1 : 0;
		}

		/// <summary>
		/// Gets the key press from buffer
		/// </summary>
		/// <returns></returns>
		public int getch()
		{
			if (this.applicationExit)
			{
				throw new ApplicationExitException();
			}

			while (this.keys.Count == 0)
			{
				if (this.applicationExit)
				{
					throw new ApplicationExitException();
				}

				Thread.Sleep(100);
			}

			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				return this.keys.Dequeue();
			}
		}

		public MouseEvent PeekMouseEvent()
		{
			if (this.applicationExit)
			{
				throw new ApplicationExitException();
			}

			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				if (this.mouseEvents.Count > 0)
				{
					MouseEvent mouseEvent = this.mouseEvents[0];

					// We can safely remove mouse movement event
					if (mouseEvent.Buttons == MouseButtonsEnum.None)
					{
						this.mouseEvents.RemoveAt(0);
						this.lastMouseEvent = mouseEvent;
					}
					
					return mouseEvent;
				}

				return this.lastMouseEvent;
			}
		}

		public bool HasNewMouseEvent()
		{
			if (this.applicationExit)
			{
				throw new ApplicationExitException();
			}

			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				if (this.mouseEvents.Count > 0)
				{
					return true;
				}

				return false;
			}
		}

		public MouseEvent GetMouseEvent()
		{
			if (this.applicationExit)
			{
				throw new ApplicationExitException();
			}

			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				if (this.mouseEvents.Count > 0)
				{
					MouseEvent mouseEvent = this.mouseEvents[0];
					this.mouseEvents.RemoveAt(0);
					this.lastMouseEvent = mouseEvent;

					return mouseEvent;
				}

				return this.lastMouseEvent;
			}
		}

		/// <summary>
		/// Clears the mouse buffer and ensures no mouse button is pressed
		/// </summary>
		public void ClearMouseEventsAndEnsureNoMouseButtonIsPressed()
		{
			lock (OpenCiv1Game.KeyboardAndMouseLock)
			{
				if (this.mouseEvents.Count > 0)
				{
					this.lastMouseEvent = this.mouseEvents[this.mouseEvents.Count - 1];
				}

				this.mouseEvents.Clear();
			}

			while (this.GetMouseEvent().Buttons != MouseButtonsEnum.None) { Thread.Sleep(1); }
		}

		public static string ResourcePath { get => gameResourcePath; }

		public static string MainPath { get => gameMainPath; }

		public static string SavePath { get => gameSavePath; }

		public Window MainWindow { get => this.mainWindow; }

		public GlobalPreferences GlobalPreferences { get => this.globalPreferences; }

		public GameData GameData { get => this.gameData; }

		public bool ApplicationExit { get => this.applicationExit; }

		public Queue<int> Keys { get => this.keys; }

		public List<MouseEvent> MouseEvents { get => this.mouseEvents; }

		public MT19937 GameRNG { get => this.gameRNG; set => this.gameRNG = value; }

		#region Logs
		/*public LogWrapper Log
		{
			get { return this.oLog; }
		}

		public LogWrapper InterruptLog
		{
			get { return this.oInterruptLog; }
		}

		public LogWrapper GoToLog
		{
			get { return this.oGoToLog; }
		}

		public static void LogUnit(OpenCiv1Game game, LogWrapper log, int playerID, int unitID, int humanPlayerID)
		{
			if (playerID >= game.GameData.Players.Length || unitID >= game.GameData.Players[playerID].Units.Length)
			{
				log.WriteLine($"// Illegal indexes, PlayerID: {playerID}{((playerID == humanPlayerID) ? " (Human player)" : "")}, UnitID: {unitID}");
			}
			else
			{
				Unit unit = game.GameData.Players[playerID].Units[unitID];

				log.WriteLine($"// Player[{playerID}{((playerID == humanPlayerID) ? " (Human player)" : "")}].Unit[{unitID}] = {{TypeID: {unit.UnitType}, Status: {unit.Status}, Position: {unit.Position}, GoTo: {unit.GoToDestination}}}");
			}
		}*/
		#endregion

		#region Game objects
		public StartGame StartGame { get => this.startGame; }

		public CommonTools CommonTools { get => this.commonTools; }

		public Animations Animations { get => this.animations; }

		public GameEngine GameEngine { get => this.gameEngine; }

		public MenuBoxDialog MenuBoxDialog { get => this.menuBoxDialog; }

		public PlayerTurn PlayerTurn { get => this.playerTurn; }

		public DrawTools DrawTools { get => this.drawTools; }

		public ImageTools ImageTools { get => this.imageTools; }

		public LanguageTools LanguageTools { get => this.languageTools; }

		public MapManagement MapManagement { get => this.mapManagement; }

		public UnitManagement UnitManagement { get => this.unitManagement; }

		public UnitGoTo UnitGoTo { get => this.unitGoTo; }

		public Actions Actions { get => this.actions; }

		public AIEngine AIEngine { get => this.aiEngine; }

		public CityWorker CityWorker { get => this.cityWorker; }

		public AttackActions AttackActions { get => this.attackActions; }

		public Diplomacy Diplomacy { get => this.diplomacy; }

		public Menus Menus { get => this.menus; }

		public MainIntro MainIntro { get => this.mainIntro; }

		public LeaderInteraction LeaderInteraction { get => this.leaderInteraction; }

		public MapInitAndIntro MapInitAndIntro { get => this.mapInitAndIntro; }

		public Help Help { get => this.help; }

		public LoadAndSave LoadAndSave { get => this.loadAndSave; }

		public HallOfFame HallOfFame { get => this.hallOfFame; }

		public StartGameMenu StartGameMenu { get => this.startGameMenu; }

		public TextBoxDialogues TextBoxDialogues { get => this.textBoxDialogues; }

		public Encyclopedia Encyclopedia { get => this.encyclopedia; }

		public News News { get => this.news; }

		public CityView CityView { get => this.cityView; }

		public Spaceship Spaceship { get => this.spaceship; }

		public DiplomatActions DiplomatActions { get => this.diplomatActions; }

		public Replay Replay { get => this.replay; }

		public Reports Reports { get => this.reports; }

		public Palace Palace { get => this.palace; }

		public ShowDebugDetails ShowDebugDetails { get => this.showDebugDetails; }

		public Secession Secession { get => this.secession; }

		public GDriver Graphics { get => this.graphics; }

		public NSound Sound { get => this.sound; }
		#endregion
	}
}
