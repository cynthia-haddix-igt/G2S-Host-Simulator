using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace G2S_Host_Simulator
{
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

    public class OutcomeGenerator
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string libname);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        private static int GAME_INSTANCE_PTR_SIZE = 1024;

        private IntPtr og_handle;
        private IntPtr game_instance;
        private int game_instance_size = GAME_INSTANCE_PTR_SIZE;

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

        public OutcomeGenerator(int gen_config_id, string og_name, string theme, string paytable)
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
    }
}
