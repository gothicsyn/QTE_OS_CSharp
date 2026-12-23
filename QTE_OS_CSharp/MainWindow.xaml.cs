
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using QTE_OS.Core;
using QTE_OS.QuantumEngine;

namespace QTE_OS
{
    public partial class MainWindow : Window
    {
        private readonly string accountFile =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "QTE_OS",
                "operator.dat");

        private int jennaQuestion = 0;
        private bool systemReady = false;

        public MainWindow()
        {
            InitializeComponent();

            SystemLog.Initialize();
            SystemLog.Write("SYSTEM", "QTE/OS APPLICATION STARTED.");

            CheckRegistration();
        }

        // CHECK WHETHER AN OPERATOR ACCOUNT EXISTS

        private void CheckRegistration()
        {
            if (File.Exists(accountFile))
            {
                RegistrationPanel.Visibility = Visibility.Collapsed;
                LoginPanel.Visibility = Visibility.Visible;
                StatusText.Text = "OPERATOR ACCOUNT DETECTED";
            }
            else
            {
                RegistrationPanel.Visibility = Visibility.Visible;
                LoginPanel.Visibility = Visibility.Collapsed;
                StatusText.Text = "FIRST-TIME CONFIGURATION REQUIRED";
            }
        }

        // FIRST-TIME OPERATOR REGISTRATION

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = RegisterUsername.Text.Trim();
            string password = RegisterPassword.Password;
            string confirmation = ConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                StatusText.Text = "ERROR: ALL FIELDS REQUIRED";
                return;
            }

            if (password != confirmation)
            {
                StatusText.Text = "ERROR: ACCESS KEYS DO NOT MATCH";
                return;
            }

            if (password.Length < 8)
            {
                StatusText.Text = "ERROR: ACCESS KEY MUST BE AT LEAST 8 CHARACTERS";
                return;
            }

            try
            {
                byte[] salt = RandomNumberGenerator.GetBytes(16);

                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32);

                string data =
                    Convert.ToBase64String(salt) + Environment.NewLine +
                    Convert.ToBase64String(hash) + Environment.NewLine +
                    username;

                Directory.CreateDirectory(
                    Path.GetDirectoryName(accountFile)!);

                File.WriteAllText(accountFile, data);

                SystemLog.Write("SECURITY",
                    "OPERATOR ACCOUNT CREATED: " + username);

                RegistrationPanel.Visibility = Visibility.Collapsed;
                LoginPanel.Visibility = Visibility.Visible;

                StatusText.Text = "ACCOUNT CREATED. REGISTRATION LOCKED.";

                RegisterPassword.Clear();
                ConfirmPassword.Clear();
            }
            catch
            {
                StatusText.Text = "ERROR: ACCOUNT INITIALISATION FAILED";
                SystemLog.Write("ERROR", "ACCOUNT INITIALISATION FAILED.");
            }
        }

        // OPERATOR AUTHENTICATION

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(accountFile))
            {
                StatusText.Text = "ERROR: NO OPERATOR ACCOUNT FOUND";
                CheckRegistration();
                return;
            }

            try
            {
                string[] data = File.ReadAllLines(accountFile);

                if (data.Length < 3)
                {
                    StatusText.Text = "ERROR: ACCOUNT DATA CORRUPTED";
                    SystemLog.Write("SECURITY", "ACCOUNT DATA CORRUPTED.");
                    return;
                }

                byte[] salt = Convert.FromBase64String(data[0]);
                byte[] storedHash = Convert.FromBase64String(data[1]);

                string enteredUsername = UsernameBox.Text.Trim();
                string enteredPassword = PasswordBox.Password;

                byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                    enteredPassword,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32);

                bool usernameMatches =
                    string.Equals(
                        enteredUsername,
                        data[2],
                        StringComparison.OrdinalIgnoreCase);

                bool passwordMatches =
                    CryptographicOperations.FixedTimeEquals(
                        enteredHash,
                        storedHash);

                if (usernameMatches && passwordMatches)
                {
                    SystemLog.Write("SECURITY",
                        "OPERATOR AUTHENTICATION ACCEPTED.");

                    StatusText.Text = "AUTHENTICATION ACCEPTED";
                    LoginPanel.Visibility = Visibility.Collapsed;

                    await StartBootSequence();
                }
                else
                {
                    SystemLog.Write("SECURITY",
                        "OPERATOR AUTHENTICATION REJECTED.");

                    StatusText.Text = "ACCESS DENIED: INVALID CREDENTIALS";
                    PasswordBox.Clear();
                }
            }
            catch (Exception ex)
            {
                SystemLog.Write("ERROR", ex.Message);
                StatusText.Text = "ERROR: " + ex.Message;

                MessageBox.Show(ex.ToString(), "QTE/OS ERROR");
            }
        }

        // QTE/OS STARTUP SEQUENCE

        private async Task StartBootSequence()
        {
            SystemLog.Write("BOOT", "SYSTEM STARTUP INITIATED.");

            RegistrationPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Collapsed;

            TerminalPanel.Visibility = Visibility.Visible;
            TerminalOutput.Text = "";

            PromptPanel.Visibility = Visibility.Collapsed;
            TerminalInput.Clear();

            systemReady = false;

            StatusText.Text = "SYSTEM INITIALISING";

            await PrintLine("QTE/OS VERSION 1.0.0");
            await PrintLine("----------------------------------------");
            await PrintLine("");
            await PrintLine("POWER ON SELF TEST");
            await PrintLine("");

            await RunDiagnostic("BIOS INITIALISATION");
            await RunDiagnostic("QUANTUM CORE");
            await RunDiagnostic("THREAD GOVERNOR");
            await RunDiagnostic("TEMPORAL ANCHOR");
            await RunDiagnostic("RECEIVER INTERFACE");

            await PrintLine("");
            await PrintLine("SYSTEM CHECK: 100%");
            await PrintLine("");
            await PrintLine("HARDWARE DIAGNOSTICS COMPLETE.");
            await PrintLine("");

            SystemLog.Write("BOOT", "ALL STARTUP DIAGNOSTICS PASSED.");

            await JennaAuthorisation();
        }

        // PRINT A LINE TO THE TERMINAL

        private async Task PrintLine(string message)
        {
            TerminalOutput.Text += message + Environment.NewLine;

            TerminalScroll.ScrollToEnd();

            await Task.Delay(350);
        }

        // RUN AN INDIVIDUAL HARDWARE DIAGNOSTIC

        private async Task RunDiagnostic(string component)
        {
            string line = component.PadRight(30) + " ";

            TerminalOutput.Text += line;

            int progressStart = TerminalOutput.Text.Length;

            TerminalOutput.Text += "000%";

            TerminalScroll.ScrollToEnd();

            await SystemDiagnostics.RunTestAsync(
                component,
                progress =>
                {
                    TerminalOutput.Text =
                        TerminalOutput.Text.Substring(0, progressStart) +
                        progress.ToString("000") + "%";

                    TerminalScroll.ScrollToEnd();
                });

            TerminalOutput.Text += " PASSED" + Environment.NewLine;

            TerminalScroll.ScrollToEnd();

            await Task.Delay(350);
        }

        // JENNA'S AUTHORISATION PATCH
        // Original developer apparently thought asking permission was optional.
        // This has been corrected.
        // - Jenna

        private async Task JennaAuthorisation()
        {
            jennaQuestion = 1;

            SystemLog.Write("SECURITY",
                "JENNA AUTHORISATION REQUESTED.");

            await PrintLine("HAVE YOU CHECKED WITH JENNA? (Y/N)");
            await PrintLine("");

            TerminalPrompt.Text = "> ";
            TerminalInput.Clear();

            PromptPanel.Visibility = Visibility.Visible;
            TerminalInput.Focus();

            StatusText.Text = "AWAITING AUTHORISATION";
        }

        // HANDLE KEYBOARD INPUT

        private async void TerminalInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;

            e.Handled = true;

            string answer = TerminalInput.Text.Trim().ToUpper();
            TerminalInput.Clear();

            if (!systemReady)
            {
                await HandleJennaAnswer(answer);
            }
            else
            {
                await ProcessCommand(answer);
            }
        }

        // JENNA'S TWO-STAGE SECURITY CHECK

        private async Task HandleJennaAnswer(string answer)
        {
            if (answer != "Y" && answer != "N")
            {
                await PrintLine("INVALID RESPONSE. ENTER Y OR N.");
                TerminalInput.Focus();
                return;
            }

            await PrintLine("> " + answer);
            await PrintLine("");

            PromptPanel.Visibility = Visibility.Collapsed;

            if (jennaQuestion == 1)
            {
                if (answer == "N")
                {
                    SystemLog.Write("SECURITY",
                        "JENNA AUTHORISATION DECLINED.");

                    await AbortStartup();
                    return;
                }

                jennaQuestion = 2;

                await PrintLine("DID YOU REALLY CHECK WITH JENNA? (Y/N)");
                await PrintLine("");

                TerminalPrompt.Text = "> ";
                PromptPanel.Visibility = Visibility.Visible;
                TerminalInput.Focus();

                return;
            }

            if (jennaQuestion == 2)
            {
                if (answer == "N")
                {
                    SystemLog.Write("SECURITY",
                        "JENNA AUTHORISATION DECLINED.");

                    await AbortStartup();
                    return;
                }

                await PrintLine("AUTHORISATION ACCEPTED.");
                await PrintLine("");
                await PrintLine("JENNA'S APPROVAL ASSUMED.");
                await PrintLine("");
                await PrintLine("JENNA HAS BEEN NOTIFIED.");
                await PrintLine("");
                await PrintLine("PROCEEDING WITH CAUTION...");
                await PrintLine("");

                SystemLog.Write("SECURITY",
                    "JENNA AUTHORISATION ASSUMED.");

                await StartCommandInterface();
            }
        }

        // ABORT STARTUP

        private async Task AbortStartup()
        {
            PromptPanel.Visibility = Visibility.Collapsed;

            await PrintLine("SYSTEM START ABORTED.");
            await PrintLine("");
            await PrintLine("JENNA HAS BEEN INFORMED.");

            SystemLog.Write("BOOT", "SYSTEM STARTUP ABORTED.");

            StatusText.Text = "STARTUP ABORTED";
        }

        // MAIN COMMAND INTERFACE

        private async Task StartCommandInterface()
        {
            await PrintLine("");
            await PrintLine("QTE/OS SYSTEM READY");
            await PrintLine("");
            await PrintLine("OPERATOR: ALEX HARGREAVES");
            await PrintLine("CLEARANCE: AUTHORISED");
            await PrintLine("");
            await PrintLine("AVAILABLE COMMANDS:");
            await PrintLine("");
            await PrintLine("HELP       DISPLAY COMMAND LIST");
            await PrintLine("STATUS     SYSTEM STATUS");
            await PrintLine("ABOUT      SYSTEM INFORMATION");
            await PrintLine("DIAGNOSTIC RUN SYSTEM DIAGNOSTICS");
            await PrintLine("GENERATE   GENERATE A NEW UNIVERSE");
            await PrintLine("LIST       LIST STORED UNIVERSES");
            await PrintLine("INSPECT    INSPECT A UNIVERSE RECORD");
            await PrintLine("SHUTDOWN   TERMINATE SYSTEM");
            await PrintLine("");

            systemReady = true;

            SystemLog.Write("BOOT", "QTE/OS SYSTEM READY.");

            StatusText.Text = "QTE/OS ONLINE";

            TerminalPrompt.Text = "QTE/OS> ";
            TerminalInput.Clear();

            PromptPanel.Visibility = Visibility.Visible;
            TerminalInput.Focus();
        }

        // PROCESS TERMINAL COMMANDS

        private async Task ProcessCommand(string command)
        {
            command = command.Trim().ToUpperInvariant();

            SystemLog.Write("COMMAND",
                "OPERATOR ENTERED: " + command);

            await PrintLine("QTE/OS> " + command);
            await PrintLine("");

            if (command.StartsWith("INSPECT ", StringComparison.Ordinal))
            {
                string universeID = command.Substring(8).Trim();

                await InspectUniverse(universeID);

                await PrintLine("");
                TerminalInput.Clear();
                TerminalInput.Focus();
                return;
            }

            switch (command)
            {
                case "HELP":
                    await PrintLine("AVAILABLE COMMANDS:");
                    await PrintLine("");
                    await PrintLine("HELP       DISPLAY COMMAND LIST");
                    await PrintLine("STATUS     SYSTEM STATUS");
                    await PrintLine("ABOUT      SYSTEM INFORMATION");
                    await PrintLine("DIAGNOSTIC RUN SYSTEM DIAGNOSTICS");
                    await PrintLine("GENERATE   GENERATE A NEW UNIVERSE");
                    await PrintLine("LIST       LIST STORED UNIVERSES");
                    await PrintLine("INSPECT    INSPECT A UNIVERSE RECORD");
                    await PrintLine("SHUTDOWN   TERMINATE SYSTEM");
                    break;

                case "STATUS":
                    await PrintLine("SYSTEM STATUS: ONLINE");
                    await PrintLine("VERSION: 1.0.0");
                    await PrintLine("OPERATOR: ALEX HARGREAVES");
                    await PrintLine("CLEARANCE: AUTHORISED");
                    await PrintLine("POST: PASSED");
                    await PrintLine("JENNA AUTHORISATION: ASSUMED");
                    await PrintLine(
                        "UNIVERSES STORED: " +
                        UniverseManager.GetUniverseCount());
                    break;

                case "ABOUT":
                    await ShowAbout();
                    break;

                case "DIAGNOSTIC":
                    await PrintLine("INITIATING SYSTEM DIAGNOSTICS...");
                    await PrintLine("");

                    await RunDiagnostic("BIOS INITIALISATION");
                    await RunDiagnostic("QUANTUM CORE");
                    await RunDiagnostic("THREAD GOVERNOR");
                    await RunDiagnostic("TEMPORAL ANCHOR");
                    await RunDiagnostic("RECEIVER INTERFACE");

                    await PrintLine("");
                    await PrintLine("DIAGNOSTIC COMPLETE.");
                    break;

                case "GENERATE":
                    await GenerateUniverse();
                    break;

                case "LIST":
                    await ListUniverses();
                    break;

                case "SHUTDOWN":
                    PromptPanel.Visibility = Visibility.Collapsed;

                    await PrintLine("SYSTEM SHUTDOWN INITIATED.");
                    await PrintLine("");
                    await PrintLine("CLOSING QTE/OS...");

                    SystemLog.Write("SYSTEM",
                        "OPERATOR INITIATED SHUTDOWN.");

                    await Task.Delay(1000);

                    Application.Current.Shutdown();
                    return;

                case "":
                    break;

                default:
                    await PrintLine("UNKNOWN COMMAND.");
                    await PrintLine("ENTER HELP FOR AVAILABLE COMMANDS.");

                    SystemLog.Write("COMMAND",
                        "UNKNOWN COMMAND RECEIVED: " + command);
                    break;
            }

            await PrintLine("");

            TerminalInput.Clear();
            TerminalInput.Focus();
        }

        // DISPLAY ALL STORED UNIVERSES

        private async Task ListUniverses()
        {
            var universes = UniverseManager.GetUniverses();

            await PrintLine("QUANTUM UNIVERSE DATABASE");
            await PrintLine("=========================");
            await PrintLine("");

            if (universes.Count == 0)
            {
                await PrintLine("NO UNIVERSE RECORDS FOUND.");
                return;
            }

            await PrintLine("TOTAL RECORDS: " + universes.Count);
            await PrintLine("");

            await PrintLine("UNIVERSE ID   INTEGRITY   BRANCH");
            await PrintLine("--------------------------------");

            foreach (var universe in universes)
            {
                await PrintLine(
                    universe.UniverseID.PadRight(14) +
                    (universe.Integrity + "%").PadRight(12) +
                    universe.BranchNumber.ToString("D5"));
            }

            SystemLog.Write("QUANTUM",
                "UNIVERSE DATABASE LISTED.");
        }

        // INSPECT AN INDIVIDUAL UNIVERSE

        private async Task InspectUniverse(string universeID)
        {
            if (universeID.Length != 8 ||
                !uint.TryParse(universeID, out _))
            {
                await PrintLine("INVALID UNIVERSE ID.");
                await PrintLine("EXPECTED FORMAT: 00000000");
                return;
            }

            UniverseData universe =
                UniverseManager.FindUniverse(universeID);

            if (universe == null)
            {
                await PrintLine("UNIVERSE NOT FOUND.");
                return;
            }

            await PrintLine("UNIVERSE INSPECTION");
            await PrintLine("===================");
            await PrintLine("");

            await PrintLine("UNIVERSE ID: " + universe.UniverseID);
            await PrintLine("INTEGRITY:   " + universe.Integrity + "%");
            await PrintLine("POPULATION:  " +
                universe.Population.ToString("N0"));
            await PrintLine("BRANCH:      " +
                universe.BranchNumber.ToString("D5"));
            await PrintLine("CREATED:     " +
                universe.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"));
            await PrintLine("CONNECTION:  " +
                (universe.IsConnected ? "CONNECTED" : "OFFLINE"));
            await PrintLine("STATUS:      " + universe.Status);

            SystemLog.Write("QUANTUM",
                "UNIVERSE INSPECTED: " + universeID);
        }

        // GENERATE AND STORE A NEW UNIVERSE

        private async Task GenerateUniverse()
        {
            await PrintLine("INITIALISING UNIVERSE GENERATOR...");
            await PrintLine("");

            SystemLog.Write("QUANTUM",
                "UNIVERSE GENERATION REQUESTED.");

            await PrintLine("GENERATING UNIVERSE...");

            UniverseData universe =
                UniverseManager.CreateUniverse();

            if (universe == null)
            {
                await PrintLine("");
                await PrintLine("GENERATION FAILED.");
                await PrintLine("UNIVERSE RECORD COULD NOT BE STORED.");

                SystemLog.Write("ERROR",
                    "UNIVERSE GENERATION OR STORAGE FAILED.");

                return;
            }

            await PrintLine("UNIVERSE CREATED.");
            await PrintLine("RECORD STORED.");
            await PrintLine("");

            await PrintLine("UNIVERSE ID: " + universe.UniverseID);
            await PrintLine("INTEGRITY:   " + universe.Integrity + "%");
            await PrintLine("POPULATION:  " +
                universe.Population.ToString("N0"));
            await PrintLine("BRANCH:      " +
                universe.BranchNumber.ToString("D5"));
            await PrintLine("CREATED:     " +
                universe.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"));
            await PrintLine("CONNECTION:  OFFLINE");
            await PrintLine("STATUS:      " + universe.Status);

            SystemLog.Write("QUANTUM",
                "UNIVERSE CREATED: " + universe.UniverseID);

            SystemLog.Write("QUANTUM",
                "UNIVERSE INTEGRITY: " + universe.Integrity + "%");
        }

        // SYSTEM INFORMATION

        private async Task ShowAbout()
        {
            await PrintLine("========================================");
            await PrintLine("       QTE/OS SYSTEM INFORMATION");
            await PrintLine("========================================");
            await PrintLine("");
            await PrintLine("SYSTEM:");
            await PrintLine("QUANTUM THREAD ENGINE OPERATING SYSTEM");
            await PrintLine("");
            await PrintLine("VERSION: 1.0.0");
            await PrintLine("");
            await PrintLine("OS DEVELOPED BY:");
            await PrintLine("ALEX HARGREAVES");
            await PrintLine("");
            await PrintLine("OS FIXED BY:");
            await PrintLine("JENNA FITZGIBBON");
            await PrintLine("");
            await PrintLine("ENGINEERING:");
            await PrintLine("NOAH AKINDE");
            await PrintLine("");
            await PrintLine("MEDICAL SYSTEMS:");
            await PrintLine("PRIYA PATEL");
            await PrintLine("");
            await PrintLine("========================================");
            await PrintLine("ALL RIGHTS RESERVED.");
            await PrintLine("========================================");
        }
    }
}
