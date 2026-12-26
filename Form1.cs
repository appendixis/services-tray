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

        public NotifyIcon notifyIcon;
        private ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.Timer updateTimer;
        private ServiceControllerStatus[] lastStatuses;
        private bool actionInProcess = false;
        private RegistryKey programDataKey;

        private int updateSeconds = 5;

        private static readonly string Version = "1.0";

        private bool toBeClosed = false;

        public Form1(string[] args)
        {
            InitializeComponent();

            programDataKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\ServicesTray", true);

            if (programDataKey != null) {
                var servicesString = programDataKey.GetValue("services");
                if (servicesString != null)
                {
                    AddToLog("Загрузили из реестра список служб: " + servicesString.ToString());
                    Services.Clear();
                    foreach (var serviceName in servicesString.ToString().Split(';')) {
                        if (serviceName != "" && !Services.Contains(serviceName))
                        {
                            Services.Add(serviceName);
                        }
                    }
                }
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
            notifyIcon = new NotifyIcon();
            notifyIcon.Text = "Service Monitor";
            notifyIcon.Icon = Properties.Resources.icon1;
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += (s, e) => Debug_Open();
            contextMenuStrip = new ContextMenuStrip();
            notifyIcon.ContextMenuStrip = contextMenuStrip;
        }

        private void InitializeUpdateTimer(int period = 0)
        {
            if (updateTimer != null)
            {
                updateTimer.Stop();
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
            //AddToLog("check");

            var statuses = new ServiceControllerStatus[Services.Count];

            if (Services.Count > 0)
            {
                for (int i = 0; i < Services.Count; i++)
                {
                    var service = new ServiceController(Services[i]);
                    try
                    {
                        statuses[i] = service.Status;
                    }
                    catch { }
                }
            }

            if (lastStatuses != null && string.Join(",", statuses) == string.Join(",", lastStatuses))
            {
                return;
            }

            lastStatuses = statuses;
            UpdateState();
        }

        private void UpdateState()
        {
            bool anyRunning = lastStatuses.Any(status => status == ServiceControllerStatus.Running);
            bool anyStopped = lastStatuses.Any(status => status == ServiceControllerStatus.Stopped);

            if (Services.Count == 0) {
                notifyIcon.Icon = Properties.Resources.icon1;
            }
            else if (lastStatuses.All(status => status == 0 || status == ServiceControllerStatus.Stopped))
            {
                notifyIcon.Icon = Properties.Resources.icongray;
            }
            else if (lastStatuses.All(status => status == 0 || status == ServiceControllerStatus.Running))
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

            if (actionInProcess && lastStatuses.All(status => status == 0 || status == ServiceControllerStatus.Stopped || status == ServiceControllerStatus.Running))
            {
                actionInProcess = false;
                InitializeUpdateTimer();
            }

            string info = "";

            contextMenuStrip.Items.Clear();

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

            foreach (var serviceName in Services)
            {
                var service = new ServiceController(serviceName);

                try
                {
                    bool active = service.Status == ServiceControllerStatus.Running || service.Status == ServiceControllerStatus.Stopped;
                    string action = service.Status == ServiceControllerStatus.Running ? "stop" : "start";
                    string actionText = active ? (service.Status == ServiceControllerStatus.Running ? "Остановить " : "Запустить ") : "";
                    string statusText = GetServiceStatusString(service.Status);

                    var menuItem = new ToolStripMenuItem { Text = $"{actionText}{service.ServiceName}{(active ? "" : statusText)}", Enabled = active };
                    if (active)
                    {
                        menuItem.Click += (s, e) => ManageService(serviceName, action);
                    }
                    contextMenuStrip.Items.Add(menuItem);

                    info += (info != "" ? "\n" : "") + service.ServiceName + ": " + service.Status.ToString();
                }
                catch { }
            }

            contextMenuStrip.Items.Add(new ToolStripSeparator());

            var menuItemSettings = new ToolStripMenuItem { Text = "Настройки" };
            menuItemSettings.Click += (s, e) => Settings_Open();
            contextMenuStrip.Items.Add(menuItemSettings);

            var menuItemExit = new ToolStripMenuItem { Text = "Выход" };
            menuItemExit.Click += (s, e) => OnStopped();
            contextMenuStrip.Items.Add(menuItemExit);

            notifyIcon.ContextMenuStrip = contextMenuStrip;
            notifyIcon.Text = info.Length > 63 ? info.Substring(0, 63) : info;
        }
        private void ManageAllService(string action)
        {
            AddToLog("ManageAllService action: " + action);
            foreach (var serviceName in Services)
            {
                ManageService(serviceName, action, true);
            }

            SetActionDoProcess();
        }

        private void ManageService(string serviceName, string action, bool all = false)
        {
            AddToLog("ManageService action: " + action + " " + serviceName);
            var service = new ServiceController(serviceName);
            try
            {
                if (action == "start" && service.Status == ServiceControllerStatus.Stopped)
                {
                    service.Start();
                }
                else if (action == "stop" && service.Status == ServiceControllerStatus.Running)
                {
                    service.Stop();
                }

                if (!all)
                {
                    SetActionDoProcess();
                }
            } catch {
                if (!IsRunAsAdmin())
                {
                    AddToLog("нет прав админа, ндо перезапуститься с правами");

                    ProcessStartInfo proc = new ProcessStartInfo();
                    proc.UseShellExecute = true;
                    proc.WorkingDirectory = Environment.CurrentDirectory;
                    proc.FileName = Application.ExecutablePath;
                    proc.Arguments = $"{action}:{(all ? "all" : serviceName)}";
                    if (WindowState == FormWindowState.Normal)
                    {
                        proc.Arguments += " showlog";
                    }
                    proc.Verb = "runas";
                    try
                    {
                        Process.Start(proc);
                        OnStopped();
                    }
                    catch { }
                }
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
            var autoStartKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", false);
            if (autoStartKey != null)
            {
                ICollection<string> names = autoStartKey.GetValueNames();
                return names.Contains(Application.ExecutablePath);
            }

            return false;
        }

        private void CheckBoxAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            var autoStartKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            if (autoStartKey != null)
            {
                if (!CheckAutoStartStatus())
                {
                    autoStartKey.SetValue(Application.ExecutablePath, Application.ExecutablePath);
                }
                else
                {
                    autoStartKey.DeleteValue(Application.ExecutablePath);
                }
                UpdateState();
            }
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
            if (!toBeClosed)
            {
                e.Cancel = true;
            }
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;
        }

        private void Debug_Open()
        {
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            debugTextBox.Visible = true;
            debugTextBox.BringToFront();
        }

        private void Settings_Open()
        {
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            debugTextBox.Visible = false;

            refreshServicesList_Click(null, null);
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
            WindowState = FormWindowState.Minimized;
            ShowInTaskbar = false;

            Services.Clear();
            foreach (var item in servicesListbox.Items)
            {
                AddToLog(": " + item);
                Services.Add(item.ToString());
            }

            if (programDataKey == null)
            {
                AddToLog("Создаем запись в реестре");
                programDataKey = Registry.CurrentUser.CreateSubKey("SOFTWARE\\ServicesTray");
            }

            if(programDataKey == null)
            {
                AddToLog("Ошибка создания запись в реестре");
                return;
            }

            programDataKey.SetValue("services", string.Join(";", Services));

            if (servicesListbox.Items.Count > 0)
            {
                InitializeUpdateTimer();
            } else
            {
                InitializeUpdateTimer(-1);
            }
            UpdateState();
        }

        private void refreshServicesList_Click(object sender, EventArgs e)
        {
            allServicesListbox.Items.Clear();
            servicesListbox.Items.Clear();

            foreach (var service in ServiceController.GetServices().ToArray())
            {
                allServicesListbox.Items.Add(service.ServiceName);

                if (Services.Contains(service.ServiceName))
                {
                    servicesListbox.Items.Add(service.ServiceName);
                }
            }
        }
    }
}