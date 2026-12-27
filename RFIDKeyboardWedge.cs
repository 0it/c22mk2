using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
// TODO: Add Reference to the Panasonic UHF RFID .NET DLL from your ToughbookSDK install folder
// using Panasonic.Toughbook.UhfRfid; 

namespace ToughbookRfidWedge
{
    public class HotkeyRfidForm : Form
    {
        // Windows API to register a global system-wide hotkey
        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 9000;
        private const uint MOD_NONE = 0x0000; // No modifier (Ctrl/Alt/Shift)
        private const uint VK_F9 = 0x78;      // Trigger key: F9 (0x78)

        // TODO: Instantiate the Panasonic UHF RFID Reader object from the SDK
        // private UhfRfidReader _rfidReader;

        public HotkeyRfidForm()
        {
            // Keep the form hidden in the background
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;

            InitializeRfidHardware();

            // Register F9 globally so pressing it anywhere triggers a scan
            // Tip: Map a physical Toughbook button (A1/A2) to send "F9" in Panasonic PC Settings
            RegisterHotKey(this.Handle, HOTKEY_ID, MOD_NONE, VK_F9);
        }

        private void InitializeRfidHardware()
        {
            try
            {
                // TODO: Replace with exact initialization calls from Toughbook SDK UHF RFID manual
                // _rfidReader = new UhfRfidReader();
                // _rfidReader.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to initialize Toughbook UHF RFID: " + ex.Message);
            }
        }

        // Intercept Windows hotkey messages
        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                TriggerScanAndTypeTag();
            }
            base.WndProc(ref m);
        }

        private void TriggerScanAndTypeTag()
        {
            try
            {
                // TODO: Replace with the SDK's synchronous or event-based tag inventory/read call
                // string tagEpc = _rfidReader.ReadSingleTag();
                string tagEpc = "E2000017221101441890ABCD"; // Placeholder simulated tag

                if (!string.IsNullOrEmpty(tagEpc))
                {
                    // Type the scanned tag ID into whatever window currently has focus, followed by Enter
                    SendKeys.SendWait(tagEpc + "{ENTER}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("RFID Read Error: " + ex.Message);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UnregisterHotKey(this.Handle, HOTKEY_ID);
            // TODO: Close/Dispose _rfidReader here
            // _rfidReader?.Close();
            base.OnFormClosed(e);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new HotkeyRfidForm());
        }
    }
}
