using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ServicesTray
{
    public partial class Form1 : Form
    {
        private List<string> Services = new List<string>();
        private readonly List<string> availableServiceNames = new List<string>();

        public NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.Timer updateTimer;
        private ServiceControllerStatus?[] lastStatuses = new ServiceControllerStatus?[0];
        private string[] lastErrors = new string[0];
        private bool actionInProcess = false;
        private bool windowVisible;
        private const string SettingsKeyPath = "SOFTWARE\\ServicesTray";
        private const string AutoStartKeyPath = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string AutoStartValueName = "ServicesTray";
        private const string GithubUrl = "https://github.com/appendixis/services-tray";

        private int updateSeconds = 5;

        private static readonly string Version = "1.1.2";

        private bool toBeClosed = false;

        public Form1(string[] args)
        {
            InitializeComponent();

            try
            {
                using (var programDataKey = Registry.CurrentUser.OpenSubKey(SettingsKeyPath, false))
                {
                    if (programDataKey != null)
                    {
                        var servicesString = programDataKey.GetValue("services") as string;
                        if (servicesString != null)
                        {
                            AddToLog("Загрузили из реестра список служб: " + servicesString);
                            foreach (var serviceName in servicesString.Split(';'))
                            {
                                if (serviceName != "" && !Services.Contains(serviceName))
                                    Services.Add(serviceName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ReportError("Не удалось загрузить список служб", ex);
            }

            Icon = Properties.Resources.icon1;
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;
            Text = Text + " " + Version;

            InitializeNotifyIcon();
            InitializeUpdateTimer();

            if (Services.Count == 0)
            {
                Settings_Open();
                InitializeUpdateTimer(-1);
            }

            foreach (string arg in args) {
                AddToLog("входящий аргумент: " + arg);
                if (arg == "showlog") {
                    Debug_Open();
                }
                else if (arg.StartsWith("start:"))
                {
                    var argValue = arg.Substring(6);
                    if (argValue == "all")
                    {
                        ManageAllService("start");
                    }
                    else
                    {
                        ManageService(argValue, "start");
                    }
                }
                else if (arg.StartsWith("stop:"))
                {
                    var argValue = arg.Substring(5);
                    if (argValue == "all")
                    {
                        ManageAllService("stop");
                    }
                    else
                    {
                        ManageService(argValue, "stop");
                    }
                }
            }
        }

        private void InitializeNotifyIcon()
        {
            contextMenuStrip = new ContextMenuStrip();
            notifyIcon = new NotifyIcon();
            notifyIcon.Text = "Service Monitor";
            notifyIcon.Icon = Properties.Resources.icon1;
            notifyIcon.Visible = true;
            notifyIcon.MouseDoubleClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    MethodInfo mi = typeof(NotifyIcon).GetMethod(
                        "ShowContextMenu",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                    mi.Invoke(notifyIcon, null);
                }
            };
            notifyIcon.ContextMenuStrip = contextMenuStrip;
        }

        private void InitializeUpdateTimer(int period = 0)
        {
            if (updateTimer != null)
            {
                updateTimer.Stop();
                updateTimer.Dispose();
                updateTimer = null;
            }
            if (period < 0) {
                return;
            }
            updateTimer = new System.Windows.Forms.Timer { Interval = period > 0 ? period : updateSeconds * 1000 };
            updateTimer.Tick += (s, e) => CheckServices();
            updateTimer.Start();
            CheckServices();
        }

        private string GetServiceStatusString(ServiceControllerStatus status)
        {
            switch (status)
            {
                case ServiceControllerStatus.Running:
                    return "Запущен";
                case ServiceControllerStatus.Stopped:
                    return "Остановлен";
                case ServiceControllerStatus.StopPending:
                    return "Останавливается";
                case ServiceControllerStatus.StartPending:
                    return "Запускается";
                default:
                    return status.ToString();
            }
        }

        private void CheckServices()
        {
            var statuses = new ServiceControllerStatus?[Services.Count];
            var errors = new string[Services.Count];
            for (int i = 0; i < Services.Count; i++)
            {
                try
                {
                    using (var service = new ServiceController(Services[i]))
                    {
                        statuses[i] = service.Status;
                    }
                }
                catch (Exception ex)
                {
                    errors[i] = ex.Message;
                    if (i >= lastErrors.Length || lastErrors[i] != errors[i])
                        AddToLog("Не удалось проверить службу " + Services[i] + ": " + ex.Message);
                }
            }

            bool actionCompleted = actionInProcess && statuses.All(status => !status.HasValue ||
                status == ServiceControllerStatus.Stopped || status == ServiceControllerStatus.Running);
            if (actionCompleted)
            {
                actionInProcess = false;
                updateTimer.Interval = updateSeconds * 1000;
            }

            if (!actionCompleted && contextMenuStrip.Items.Count > 0 && lastStatuses.SequenceEqual(statuses) && lastErrors.SequenceEqual(errors))
            {
                return;
            }

            lastStatuses = statuses;
            lastErrors = errors;
            UpdateState();
        }

        private void UpdateState()
        {
            bool anyRunning = lastStatuses.Any(status => status == ServiceControllerStatus.Running);
            bool anyStopped = lastStatuses.Any(status => status == ServiceControllerStatus.Stopped);

            if (Services.Count == 0) {
                notifyIcon.Icon = Properties.Resources.icon1;
            }
            else if (lastStatuses.Any(status => !status.HasValue))
            {
                notifyIcon.Icon = Properties.Resources.iconred;
            }
            else if (lastStatuses.All(status => status == ServiceControllerStatus.Stopped))
            {
                notifyIcon.Icon = Properties.Resources.icongray;
            }
            else if (lastStatuses.All(status => status == ServiceControllerStatus.Running))
            {
                notifyIcon.Icon = Properties.Resources.icongreen;
            }
            else if (lastStatuses.Any(status => status == ServiceControllerStatus.StartPending || status == ServiceControllerStatus.StopPending))
            {
                notifyIcon.Icon = Properties.Resources.iconyellow;
            }
            else if (anyStopped)
            {
                notifyIcon.Icon = Properties.Resources.iconred;
            }
            else
            {
                notifyIcon.Icon = Properties.Resources.icon1;
            }

            string info = "";

            while (contextMenuStrip.Items.Count > 0)
                contextMenuStrip.Items[0].Dispose();

            var menuItemAutoStart = new ToolStripMenuItem { Text = "Автозагрузка" };
            contextMenuStrip.Items.Add(menuItemAutoStart);
            menuItemAutoStart.Checked = CheckAutoStartStatus();
            menuItemAutoStart.Click += CheckBoxAutoStart_CheckedChanged;

            var menuItemStartAll = new ToolStripMenuItem { Text = "Запустить все", Enabled = anyStopped };
            menuItemStartAll.Click += (s, e) => ManageAllService("start");
            var menuItemStopAll = new ToolStripMenuItem { Text = "Остановить все", Enabled = anyRunning };
            menuItemStopAll.Click += (s, e) => ManageAllService("stop");

            contextMenuStrip.Items.Add(new ToolStripSeparator());

            contextMenuStrip.Items.Add(menuItemStartAll);
            contextMenuStrip.Items.Add(menuItemStopAll);

            contextMenuStrip.Items.Add(new ToolStripSeparator());

            for (int i = 0; i < Services.Count; i++)
            {
                    var serviceName = Services[i];
                    var status = lastStatuses[i];
                    bool active = status == ServiceControllerStatus.Running || status == ServiceControllerStatus.Stopped;
                    string action = status == ServiceControllerStatus.Running ? "stop" : "start";
                    string actionText = active ? (status == ServiceControllerStatus.Running ? "Остановить " : "Запустить ") : "";
                    string statusText = status.HasValue ? GetServiceStatusString(status.Value) : "Недоступна";

                    var menuItem = new ToolStripMenuItem { Text = $"{actionText}{serviceName}{(active ? "" : ": " + statusText)}", Enabled = active };
                    if (!status.HasValue) menuItem.ToolTipText = lastErrors[i];
                    if (active)
                    {
                        menuItem.Click += (s, e) => ManageService(serviceName, action);
                    }
                    contextMenuStrip.Items.Add(menuItem);

                    info += (info != "" ? "\n" : "") + serviceName + ": " + statusText;
            }

            contextMenuStrip.Items.Add(new ToolStripSeparator());

            var menuItemSettings = new ToolStripMenuItem { Text = "Настройки" };
            menuItemSettings.Click += (s, e) => Settings_Open();
            contextMenuStrip.Items.Add(menuItemSettings);

            var menuItemExit = new ToolStripMenuItem { Text = "Выход" };
            var menuItemLog = new ToolStripMenuItem { Text = "Открыть лог" };
            menuItemLog.Click += (s, e) => Debug_Open();
            contextMenuStrip.Items.Add(menuItemLog);
            menuItemExit.Click += (s, e) => OnStopped();
            contextMenuStrip.Items.Add(menuItemExit);

            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Text = info.Length > 63 ? info.Substring(0, 63) : (info.Length == 0 ? "Service Monitor" : info);
        }
        private void ManageAllService(string action)
        {
            AddToLog("ManageAllService action: " + action);
            foreach (var serviceName in Services)
            {
                ManageService(serviceName, action, true);
                if (toBeClosed) return;
            }

            SetActionDoProcess();
        }

        private void ManageService(string serviceName, string action, bool all = false)
        {
            AddToLog("ManageService action: " + action + " " + serviceName);
            try
            {
                using (var service = new ServiceController(serviceName))
                {
                    if (action == "start" && service.Status == ServiceControllerStatus.Stopped)
                    {
                        service.Start();
                    }
                    else if (action == "stop" && service.Status == ServiceControllerStatus.Running)
                    {
                        service.Stop();
                    }
                }

                if (!all)
                {
                    SetActionDoProcess();
                }
            } catch (Exception ex) {
                var nativeError = ex as Win32Exception ?? ex.InnerException as Win32Exception;
                if (nativeError != null && nativeError.NativeErrorCode == 5 && !IsRunAsAdmin())
                {
                    AddToLog("нет прав админа, ндо перезапуститься с правами");

                    ProcessStartInfo proc = new ProcessStartInfo();
                    proc.UseShellExecute = true;
                    proc.WorkingDirectory = Environment.CurrentDirectory;
                    proc.FileName = Application.ExecutablePath;
                    proc.Arguments = $"\"{action}:{(all ? "all" : serviceName)}\"";
                    if (windowVisible && debugTextBox.Visible)
                    {
                        proc.Arguments += " showlog";
                    }
                    proc.Verb = "runas";
                    try
                    {
                        Process.Start(proc);
                        OnStopped();
                    }
                    catch (Exception startError)
                    {
                        ReportError("Не удалось запустить приложение с правами администратора", startError);
                    }
                }
                else ReportError("Не удалось выполнить действие для службы " + serviceName, ex);
            }
        }

        private void OnStopped()
        {
            toBeClosed = true;
            notifyIcon.Visible = false;
            Application.Exit();
        }

        private bool CheckAutoStartStatus()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(AutoStartKeyPath, false))
                {
                    return key != null && (IsOurAutoStartCommand(key.GetValue(AutoStartValueName)) ||
                        IsOurAutoStartCommand(key.GetValue(Application.ExecutablePath)));
                }
            }
            catch (Exception ex) { AddToLog("Не удалось проверить автозагрузку: " + ex.Message); }
            return false;
        }

        private bool IsOurAutoStartCommand(object value)
        {
            return string.Equals((value as string ?? "").Trim().Trim('"'),
                Application.ExecutablePath, StringComparison.OrdinalIgnoreCase);
        }

        private void CheckBoxAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                bool enabled = CheckAutoStartStatus();
                using (var key = Registry.CurrentUser.CreateSubKey(AutoStartKeyPath))
                {
                    if (key == null) throw new InvalidOperationException("Не удалось открыть раздел автозагрузки.");
                    if (enabled) key.DeleteValue(AutoStartValueName, false);
                    else key.SetValue(AutoStartValueName, "\"" + Application.ExecutablePath + "\"");
                    key.DeleteValue(Application.ExecutablePath, false);
                }
                UpdateState();
            }
            catch (Exception ex) { ReportError("Не удалось изменить автозагрузку", ex); }
        }

        static internal bool IsRunAsAdmin()
        {
            WindowsIdentity id = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(id);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        private void SetActionDoProcess()
        {
            actionInProcess = true;
            notifyIcon.Icon = Properties.Resources.iconyellow;
            InitializeUpdateTimer(500);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!toBeClosed && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            toBeClosed = true;
            if (updateTimer != null) updateTimer.Stop();
            notifyIcon.Visible = false;
        }

        protected override void SetVisibleCore(bool value)
        {
            base.SetVisibleCore(value && windowVisible);
        }

        private void HideToTray()
        {
            windowVisible = false;
            Hide();
            ShowInTaskbar = false;
        }

        private void ShowWindow()
        {
            windowVisible = true;
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            Show();
            Activate();
        }

        private void Debug_Open()
        {
            debugTextBox.Visible = true;
            debugTextBox.BringToFront();
            ShowWindow();
        }

        private void Settings_Open()
        {
            debugTextBox.Visible = false;

            serviceFilterTextBox.Clear();
            refreshServicesList_Click(null, null);
            ShowWindow();
            serviceFilterTextBox.Focus();
        }

        private void ReportError(string message, Exception ex)
        {
            AddToLog(message + ": " + ex.Message);
            MessageBox.Show(message + ".\r\n" + ex.Message, "ServicesTray",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AddToLog(string message)
        {
            var logMessage = $"[{DateTime.Now.ToString()}] {message}";
            Console.WriteLine(logMessage);
            debugTextBox.Text = logMessage + "\r\n" + debugTextBox.Text;
        }

        private void addServiceBtn_Click(object sender, EventArgs e)
        {
            if (allServicesListbox.SelectedItem == null)
            {
                return;
            }
            if (!servicesListbox.Items.Contains(allServicesListbox.SelectedItem))
            {
                servicesListbox.Items.Add(allServicesListbox.SelectedItem);
            }
        }

        private void deleteServiceBtn_Click(object sender, EventArgs e)
        {
            servicesListbox.Items.Remove(servicesListbox.SelectedItem);
        }

        private void saveServicesBtn_Click(object sender, EventArgs e)
        {
            var selectedServices = servicesListbox.Items.Cast<string>().ToList();
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey(SettingsKeyPath))
                {
                    if (key == null) throw new InvalidOperationException("Не удалось создать раздел настроек.");
                    key.SetValue("services", string.Join(";", selectedServices));
                }
            }
            catch (Exception ex)
            {
                ReportError("Не удалось сохранить список служб", ex);
                return;
            }
            Services = selectedServices;
            foreach (var serviceName in Services) AddToLog(": " + serviceName);
            lastStatuses = new ServiceControllerStatus?[0];
            lastErrors = new string[0];
            actionInProcess = false;
            InitializeUpdateTimer(Services.Count > 0 ? 0 : -1);
            CheckServices();
            UpdateState();
            HideToTray();
        }

        private void refreshServicesList_Click(object sender, EventArgs e)
        {
            ServiceController[] availableServices;
            try { availableServices = ServiceController.GetServices(); }
            catch (Exception ex)
            {
                ReportError("Не удалось получить список служб", ex);
                return;
            }
            availableServiceNames.Clear();
            servicesListbox.Items.Clear();
            foreach (var serviceName in Services) servicesListbox.Items.Add(serviceName);
            try
            {
                foreach (var service in availableServices)
                {
                    availableServiceNames.Add(service.ServiceName);
                }
            }
            finally { foreach (var service in availableServices) service.Dispose(); }
            ApplyServiceFilter();
        }

        private void serviceFilterTextBox_TextChanged(object sender, EventArgs e)
        {
            ApplyServiceFilter();
        }

        private void githubLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            githubLinkLabel.LinkVisited = true;
            try
            {
                Process.Start(new ProcessStartInfo(GithubUrl) { UseShellExecute = true });
            }
            catch (Exception ex) { ReportError("Не удалось открыть ссылку", ex); }
        }

        private void ApplyServiceFilter()
        {
            var selectedService = allServicesListbox.SelectedItem as string;
            var filter = serviceFilterTextBox.Text.Trim();
            allServicesListbox.BeginUpdate();
            try
            {
                allServicesListbox.Items.Clear();
                foreach (var name in availableServiceNames)
                {
                    if (name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                        allServicesListbox.Items.Add(name);
                }
                if (selectedService != null && allServicesListbox.Items.Contains(selectedService))
                    allServicesListbox.SelectedItem = selectedService;
            }
            finally { allServicesListbox.EndUpdate(); }
        }
    }
}
