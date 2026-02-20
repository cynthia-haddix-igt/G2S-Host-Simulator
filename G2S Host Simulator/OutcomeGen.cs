using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.IO;
using System.Xml.Linq;
using System.Diagnostics;

namespace G2S_Host_Simulator
{
    public class OutcomeGen
    {
        private const int INIT_BUFFER_SIZE = 1024;

        #region Inner Classes
        /// <summary>
        /// represent a unique game configuration on a unique egm
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct StandardOGInput
        {
            public StandardOGInput(int id)
            {
                genConfigId = id;
                denom = 0;
                wagerAmount = 0;
                currentBalance = 0;
            }

            public readonly int genConfigId;
            public uint denom;
            public uint wagerAmount;
            public uint currentBalance;
        };

        [StructLayout(LayoutKind.Sequential)]
        public struct StandardOGOutput
        {
            public readonly int maxAward;
            public readonly uint balanceAfter;
            public readonly uint denom;
            public readonly uint totalWon;
            public readonly long txnId;
            public readonly uint wager;
        };
        
        public class GameInstance
        {

            public int genConfigId;
            public IntPtr gameInstanceState, newGameInstanceState, gameState, newGameState;
            public int gameInstanceLength = INIT_BUFFER_SIZE, newGameInstanceLength = INIT_BUFFER_SIZE, gameStateLength = INIT_BUFFER_SIZE, newGameStateLength = INIT_BUFFER_SIZE;

            public GameInstance(int genConfigId)
            {
                this.genConfigId = genConfigId;
                this.gameInstanceState = Marshal.AllocHGlobal(INIT_BUFFER_SIZE);
                this.newGameInstanceState = Marshal.AllocHGlobal(INIT_BUFFER_SIZE);
                this.gameState = Marshal.AllocHGlobal(INIT_BUFFER_SIZE);
                this.newGameState = Marshal.AllocHGlobal(INIT_BUFFER_SIZE);
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// paytableId to OutcomeGen instance
        /// </summary>
        static public SortedDictionary<string, OutcomeGen> outcomeGenerators = new SortedDictionary<string, OutcomeGen>();

        /// <summary>
        /// egmId+paytableId to gameInstance object
        /// </summary>
        static public SortedDictionary<Tuple<string, string>, GameInstance> gameInstances = new SortedDictionary<Tuple<string, string>, GameInstance>();

        static private int genConfigIdCounter = 1;

        private IntPtr ogHandle;
        private string themeId, payoutId, denomId;
        static object _lock = new object();

        #endregion

        #region PInvoke Methods
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string libname);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", EntryPoint = "RtlFillMemory", SetLastError = false)]
        static extern void FillMemory(IntPtr destination, uint length, byte fill);

        #endregion

        #region Outcome Generator API
        [StructLayout(LayoutKind.Sequential)]
        public struct StandardInput
        {
            public int genConfigId;
            public uint denom;
            public uint wagerAmount;
            public uint currentBalance;
        };

        [StructLayout(LayoutKind.Sequential)]
        public struct StandardOutput
        {
            public int maxAward;
            public uint balanceAfter;
            public uint denom;
            public uint totalWon;
            public long txnId;
            public uint wager;
        };

        [StructLayout(LayoutKind.Sequential)]
        public class RNGSeeds
        {
            public double seed1;
            public double seed2;
            public double seed3;
            public double seed4;
            public double seed5;
            public double seed6;
        };

        //public delegate int initOutcomeGenerator(int genConfigId, [MarshalAs(UnmanagedType.LPStr)] string themeId, [MarshalAs(UnmanagedType.LPStr)] string payoutId, IntPtr gameInstanceState, int gameInstanceStateLength);
        //private initOutcomeGenerator _initOutcomeGenerator;

        public delegate IntPtr getVersion();
        private getVersion _getVersion;

        //public delegate int getCentralOutcome(long tx_id, ref StandardInput og_input, IntPtr game_data, int game_data_length, IntPtr prevGameInstanceState, int prevGameInstanceStateLength, IntPtr newGameInstanceState, out int newGameInstanceStateLength, IntPtr prevGameState, int prevGameStateLength, IntPtr newGameState, int newGameStateLength, ref StandardOutput og_output, out IntPtr outcome, out int outcome_size);
        //private getCentralOutcome _getCentralOutcome;

        //public delegate int getCentralOutcomeWithText(long tx_id, ref StandardInput og_input, IntPtr game_data, int game_data_length, IntPtr prevGameInstanceState, int prevGameInstanceStateLength,
        //    IntPtr newGameInstanceState, out int newGameInstanceStateLength, IntPtr prevGameState, int prevGameStateLength, IntPtr newGameState, int newGameStateLength, ref StandardOutput og_output,
        //    out IntPtr outcome, out int outcome_size, IntPtr commitRsp, int commitRspLength, int txtFormat, out int text_size, out IntPtr text_buffer);

        public delegate int getRNGSeedsDelegate(int genConfigId, ref RNGSeeds seeds);

        public delegate int reseedRNGDelegate(int genConfigId, ref RNGSeeds seeds);

        public delegate int deInitOutcomeGenerator(int genConfigId, [MarshalAs(UnmanagedType.LPStr)] string themeId);
        private deInitOutcomeGenerator _deInitOutcomeGenerator;

        public delegate int initOutcomeGenerator(int config_id, [MarshalAs(UnmanagedType.LPStr)] string theme_id, [MarshalAs(UnmanagedType.LPStr)] string paytable_id, IntPtr gameInstanceState, int gameInstanceStateLength);
        private initOutcomeGenerator do_initOutcomeGenerator;

        public delegate int getCentralOutcome(long tx_id, ref StandardOGInput og_input, IntPtr game_data, int game_data_length, IntPtr prevGameInstanceState, int prevGameInstanceStateLength,
    IntPtr newGameInstanceState, out int newGameInstanceStateLength, IntPtr prevGameState, int prevGameStateLength, IntPtr newGameState, int newGameStateLength, ref StandardOGOutput og_output,
    out IntPtr outcome, out int outcome_size);
        private getCentralOutcome do_getCentralOutcome;

        public delegate int getCentralOutcomeWithText(long tx_id, ref StandardOGInput og_input, IntPtr game_data, int game_data_length, IntPtr prevGameInstanceState, int prevGameInstanceStateLength,
            IntPtr newGameInstanceState, out int newGameInstanceStateLength, IntPtr prevGameState, int prevGameStateLength, IntPtr newGameState, int newGameStateLength, ref StandardOGOutput og_output,
            out IntPtr outcome, out int outcome_size, IntPtr commitRsp, int commitRspLength, int txtFormat, out int text_size, out IntPtr text_buffer);
        private getCentralOutcomeWithText do_getCentralOutcomeWithText;

        static public SortedDictionary<string, OutcomeGen> outcome_generators = new SortedDictionary<string, OutcomeGen>();
        static public SortedDictionary<string, int> egm_paytable_gen_configs = new SortedDictionary<string, int>();

        #endregion

        #region API wrapper functions

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetVersion()
        {
            IntPtr versionStringPtr = _getVersion();
            return Marshal.PtrToStringAnsi(versionStringPtr);
        }

        static public void InitOGs()
        {
            // Each EGM will have it's own outcome configuration... Hence each will have it's own OutcomeGenerator
            // Sample test for GTK_ABCDEF egm id
            int gen_config_id = 1;

            // For Each EGM, and each of their games (G2S can tell you wich games)            
            egm_paytable_gen_configs.Add("GTK_ABCDEF@GTK_Brilliant_Wilds_v2_11312A", gen_config_id);
            outcome_generators.Add("GTK_Brilliant_Wilds_v2_11312A", new OutcomeGen(gen_config_id, "BrilliantWildsOutcomeGen_v2.dll", "GTK_Brilliant_Wilds_v2", "GTK_Brilliant_Wilds_v2_11312A"));

            // Increment the gen_config_id for each loading outcome gerenator... this could be done during the G2S sync state when host discovers the available games on the EGM
            // Or a more dynamic approach is to wait till the game is activated on the EGM...
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gi"></param>
        /// <returns></returns>
        public int InitializeOutcomeGenerator(GameInstance gi) {
            //try {
            //    IntPtr p = gi.gameInstanceState;
            //   int rv = _initOutcomeGenerator(gi.genConfigId, this.themeId, this.payoutId, gi.gameInstanceState, INIT_BUFFER_SIZE);

            //    char[] arr = new char[INIT_BUFFER_SIZE];
            //    Marshal.Copy(gi.gameInstanceState, arr, 0, INIT_BUFFER_SIZE);
            //    return rv;
            //} catch (Exception e) {
            //    Debug.WriteLine(e.ToString());
                return -1;
            //}
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="txnId"></param>
        /// <param name="input"></param>
        /// <param name="gamePlayInfo"></param>
        /// <param name="gamePlayInfoLength"></param>
        /// <param name="output"></param>
        /// <param name="outcome"></param>
        /// <param name="outcomeLength"></param>
        /// <returns></returns>
        //public byte[] GetCentralOutcome(string egmId, long txnId, StandardInput input, ref byte[] gamePlayInfo, ref StandardOutput output) {
        //    IntPtr egmData = Marshal.AllocHGlobal(gamePlayInfo.Length);
        //    Marshal.Copy(gamePlayInfo, 0, egmData, gamePlayInfo.Length);
        //    IntPtr outcomePtr = IntPtr.Zero;
        //    int outcomeLength = 0;

        //    var egmPayTable = new Tuple<string, string>(egmId, this.payoutId);

        //    GameInstance gi = gameInstances[egmPayTable];

        //    // call get central outcome
        //    int rc = 1;
        //    try {
        //        rc = _getCentralOutcome(txnId, ref input, egmData, gamePlayInfo.Length, gi.gameInstanceState, gi.gameInstanceLength, gi.newGameInstanceState, out gi.newGameInstanceLength, IntPtr.Zero, 0, IntPtr.Zero, 0, ref output, out outcomePtr, out outcomeLength);
        //    } catch (Exception e) {
        //        System.Windows.Forms.MessageBox.Show(e.ToString());
        //    }
            

        //    if (rc != 0) {
        //        System.Console.WriteLine("Failed to retrieve an outcome ({0})", rc);

        //        throw new System.ArgumentException();
        //    }

        //    byte[] returnArr = new byte[outcomeLength];
        //    Marshal.Copy(outcomePtr, returnArr, 0, outcomeLength);

        //    return returnArr;
        //}
        #endregion

        private static int GAME_INSTANCE_PTR_SIZE = 1024;
        private IntPtr og_handle;
        private IntPtr game_instance;
        private int game_instance_size = GAME_INSTANCE_PTR_SIZE;
        public OutcomeGen(int gen_config_id, string og_name, string theme, string paytable)
        {
            og_handle = LoadLibrary(og_name);
            IntPtr adres = GetProcAddress(og_handle, "initOutcomeGenerator");
            do_initOutcomeGenerator = (initOutcomeGenerator)Marshal.GetDelegateForFunctionPointer(adres, typeof(initOutcomeGenerator));

            adres = GetProcAddress(og_handle, "getCentralOutcome");
            do_getCentralOutcome = (getCentralOutcome)Marshal.GetDelegateForFunctionPointer(adres, typeof(getCentralOutcome));

            adres = GetProcAddress(og_handle, "getCentralOutcomeWithText");
            do_getCentralOutcomeWithText = (getCentralOutcomeWithText)Marshal.GetDelegateForFunctionPointer(adres, typeof(getCentralOutcomeWithText));

            game_instance = Marshal.AllocHGlobal(GAME_INSTANCE_PTR_SIZE);
            try
            {
                //OutcomeGen testOG = new OutcomeGen(gen_config_id, "BrilliantWildsOutcomeGen_v2.dll", "GTK_Brilliant_Wilds_v2", "GTK_Brilliant_Wilds_v2_11312A");
                do_initOutcomeGenerator(gen_config_id, theme, paytable, game_instance, GAME_INSTANCE_PTR_SIZE);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        public Byte[] GetCentralOutcome(long tx_id, StandardOGInput og_input, ref StandardOGOutput og_output, ref Byte[] egm_data)
        {
            IntPtr c_egm_data = Marshal.AllocHGlobal(egm_data.Length);
            Marshal.Copy(egm_data, 0, c_egm_data, egm_data.Length);

            IntPtr new_game_inst_state = Marshal.AllocHGlobal(GAME_INSTANCE_PTR_SIZE);
            int new_instance_size_used = GAME_INSTANCE_PTR_SIZE;

            IntPtr c_outcome = IntPtr.Zero;
            int outcome_size = 0;

            int res = do_getCentralOutcome(tx_id, ref og_input, c_egm_data, egm_data.Length, game_instance, game_instance_size, new_game_inst_state, out new_instance_size_used, IntPtr.Zero, 0, IntPtr.Zero, 0,
                ref og_output, out c_outcome, out outcome_size);

            // save the new instance, for the next outcome request call.
            // TODO: I'm sure there some meory clean up involved to get rid of the old game state instance? But I'm not digging deeper ;P
            game_instance = new_game_inst_state;
            game_instance_size = new_instance_size_used;

            Byte[] outcome = null;

            if (res == 0)
            {
                outcome = new byte[outcome_size];
                Marshal.Copy(c_outcome, outcome, 0, outcome_size);
            }
            else
                System.Console.WriteLine("Failed to retrieve an outcome ({0})", res);

            return outcome;
        }

        public Byte[] GetCentralOutcomeWithText(long tx_id, StandardOGInput og_input, ref StandardOGOutput og_output, ref Byte[] egm_data, ref String outcome_txt)
        {
            IntPtr c_egm_data = Marshal.AllocHGlobal(egm_data.Length);
            Marshal.Copy(egm_data, 0, c_egm_data, egm_data.Length);

            IntPtr new_game_inst_state = Marshal.AllocHGlobal(GAME_INSTANCE_PTR_SIZE);
            int new_instance_size_used = GAME_INSTANCE_PTR_SIZE;

            IntPtr c_outcome = IntPtr.Zero;
            int outcome_size = 0;

            IntPtr c_outcome_txt = IntPtr.Zero;
            int outcome_txt_size = 0;

            int res = do_getCentralOutcomeWithText(tx_id, ref og_input, c_egm_data, egm_data.Length, game_instance, 0, new_game_inst_state, out new_instance_size_used, IntPtr.Zero, 0, IntPtr.Zero, 0,
                ref og_output, out c_outcome, out outcome_size, IntPtr.Zero, 0, 0/*XML*/, out outcome_txt_size, out c_outcome_txt);

            // save the new instance, for the next outcome request call.
            // TODO: I'm sure there some meory clean up involved to get rid of the old game state instance? But I'm not digging deeper ;P
            game_instance = new_game_inst_state;
            game_instance_size = new_instance_size_used;

            Byte[] outcome = null;

            if (res == 0)
            {
                outcome = new byte[outcome_size];
                Marshal.Copy(c_outcome, outcome, 0, outcome_size);

                outcome_txt = Marshal.PtrToStringAnsi(c_outcome_txt, outcome_txt_size);
            }
            else
                System.Console.WriteLine("Failed to retrieve an outcome ({0})", res);

            return outcome;
        }
    
    /// <summary>
    /// Constructor 
    /// </summary>
    /// <param name="themeId"></param>
    /// <param name="payoutId"></param>
    /// <param name="denomId"></param>
    public OutcomeGen(string themeId, string payoutId, string denomId)
        {
            //this.themeId = themeId;
            //this.payoutId = payoutId;
            //this.denomId = denomId;

            //// find dll name from gtk-generators.xml
            //XElement root = XElement.Load("gtk-generators.xml");
            //IEnumerable<XElement> generators =
            //from el in root.Elements("generator")
            //where (string)el.Attribute("themeId") == themeId
            //    && (string)el.Attribute("payTableId") == payoutId
            //    && (string)el.Attribute("denomId") == denomId
            //select el;

            //// check gtk-generators.xml for outcome generator
            //if (!generators.Any()) {
            //    throw new System.IO.FileNotFoundException("No corresponding outcome generator found for " + themeId + " " + payoutId + " " + denomId + " in gtk-generators.xml");
            //}

            //string generatorFileName = generators.First().Attribute("dllFileName").Value + ".dll";

            //// check file system for .dll
            //if (!File.Exists(generatorFileName)) {
            //    throw new System.IO.FileNotFoundException("Outcome generator file " + generatorFileName + " not found.");
            //}
            //// load outcome generator file
            //ogHandle = LoadLibrary(generatorFileName);
            //if (ogHandle == IntPtr.Zero) {
            //    string err = Marshal.GetLastWin32Error().ToString();
            //    throw new FileLoadException("Outcome Generator File loading failed: " + err);
            //}

            //// load methods
            //IntPtr procAddress = new IntPtr();
            //procAddress = GetProcAddress(ogHandle, "getVersion");
            //_getVersion = (getVersion)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(getVersion));

            //procAddress = GetProcAddress(ogHandle, "initOutcomeGenerator");
            //_initOutcomeGenerator = (initOutcomeGenerator)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(initOutcomeGenerator));

            //procAddress = GetProcAddress(ogHandle, "getCentralOutcome");
            //_getCentralOutcome = (getCentralOutcome)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(getCentralOutcome));

            //procAddress = GetProcAddress(ogHandle, "deInitOutcomeGenerator");
            //_deInitOutcomeGenerator = (deInitOutcomeGenerator)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(deInitOutcomeGenerator));

            //string version = GetVersion();
        }

        /// <summary>
        /// Gets the genConfidId corresponding to the game instance with the provided EGM ID and paytable ID.
        /// </summary>
        /// <param name="egmId"></param>
        /// <param name="paytableId"></param>
        /// <returns>The genConfigID used by outcome generator, if egmId and paytableId combination has not been initialized returns -1</returns>
        public static int GetGenConfigId(string egmId, string paytableId)
        {
            Tuple<string, string> egmPayTable = new Tuple<string, string>(egmId, paytableId);
            GameInstance gi;
            if (gameInstances.TryGetValue(egmPayTable, out gi))
            {
                return gi.genConfigId;
            }

            return -1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="egmId"></param>
        /// <param name="themeId"></param>
        /// <param name="payTableId"></param>
        /// <param name="denomid"></param>
        /// <returns></returns>
        public static OutcomeGen GetOutcomeGenerator(string egmId, string themeId, string payTableId, string denomid) {
            var egmPayTable = new Tuple<string, string>(egmId, payTableId);
            lock (_lock) {
                // Load outcome generator if not loaded
                if (!outcomeGenerators.ContainsKey(payTableId)) {
                    outcomeGenerators.Add(payTableId, new OutcomeGen(themeId, payTableId, denomid));
                }

                // Initialize outcome generator if egm and game combination not initialized
                if (!gameInstances.ContainsKey(egmPayTable)) {
                    GameInstance gi = new GameInstance(genConfigIdCounter++);
                    gameInstances.Add(egmPayTable, gi);
                }
            }

            OutcomeGen og = outcomeGenerators[payTableId];

            og.InitializeOutcomeGenerator(gameInstances[egmPayTable]);

            return og;

        }
    }
}
