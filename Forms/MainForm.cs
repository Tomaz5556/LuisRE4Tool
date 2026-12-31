using Luisre4.Services;

namespace Luisre4.Forms
{
    public class MainForm : Form
    {
        private readonly TextBox txtGameName;
        private readonly Button btnInjetar;
        private readonly Button btnCancelar;
        private readonly Label lblStatus;
        private readonly System.Windows.Forms.Timer statusTimer;
        private readonly System.Windows.Forms.Timer _monitorTimer;
        private bool _InjecaoFeita = false;

        public MainForm()
        {
            Text = "Luis Tool - RE4 2007 - feito por tomazm";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Width = 400;
            Height = 220;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.CenterScreen;

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11),
                BackColor = Color.FromArgb(240, 240, 240)
            };
            Controls.Add(panel);

            var gameNamePanel = new Panel
            {
                Width = 360,
                Height = 36,
                Top = 20,
                Left = 20
            };
            panel.Controls.Add(gameNamePanel);

            var lblGameName = new Label
            {
                Text = "Name of Game:",
                Left = 0,
                Top = 10,
                Width = 120
            };
            gameNamePanel.Controls.Add(lblGameName);

            txtGameName = new TextBox
            {
                Text = "game.exe",
                Left = 130,
                Top = 7,
                Width = 200
            };
            gameNamePanel.Controls.Add(txtGameName);

            var buttonPanel = new Panel
            {
                Width = 360,
                Height = 40,
                Top = 70,
                Left = 20
            };
            panel.Controls.Add(buttonPanel);

            btnInjetar = new Button
            {
                Text = "Injetar",
                Left = 50,
                Top = 4,
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(255, 255, 255),
                FlatStyle = FlatStyle.Flat
            };
            btnInjetar.FlatAppearance.BorderColor = Color.Black;
            btnInjetar.FlatAppearance.BorderSize = 1;
            btnInjetar.Click += BtnInjetar_Click;
            buttonPanel.Controls.Add(btnInjetar);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Left = 190,
                Top = 4,
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(255, 255, 255),
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnCancelar.FlatAppearance.BorderColor = Color.Black;
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.Click += BtnCancelar_Click;
            buttonPanel.Controls.Add(btnCancelar);

            lblStatus = new Label
            {
                Text = "Clique em Injetar para colocar o Luis de parceiro no jogo!",
                Left = 20,
                Top = 130,
                Width = 360,
                Height = 30,
                AutoSize = false,
                Padding = new Padding(8, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Consolas", 9)
            };
            panel.Controls.Add(lblStatus);

            statusTimer = new System.Windows.Forms.Timer
            {
                Interval = 2000
            };
            statusTimer.Tick += (sender, e) =>
            {
                statusTimer.Stop();
                lblStatus.Text = string.Empty;
            };

            _monitorTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            _monitorTimer.Tick += MonitorTimer_Tick;
        }

        private void ShowStatus(string message)
        {
            statusTimer.Stop();
            lblStatus.Text = message;
            statusTimer.Start();
        }

        private void BtnInjetar_Click(object sender, EventArgs e)
        {
            string executableName = Path.GetFileName(txtGameName.Text.Trim());
            string processName = Path.GetFileNameWithoutExtension(executableName);
            if (string.IsNullOrWhiteSpace(processName))
            {
                ShowStatus(StatusMessages.NomeExecutavel);
                return;
            }

            if (!MemoryService.TryGetGameProcessId(processName, out int pid))
            {
                ShowStatus(StatusMessages.NaoEstaExecutando(executableName));
                return;
            }

            IntPtr hProc = MemoryService.Open(MemoryService.ProcessAllAccess, false, pid);
            if (hProc == IntPtr.Zero)
            {
                ShowStatus(StatusMessages.ErroAbrirAdmin);
                return;
            }
            MemoryService.Close(hProc);

            _InjecaoFeita = false;
            btnInjetar.Enabled = false;
            btnCancelar.Enabled = true;
            lblStatus.Text = StatusMessages.InjecaoAtiva;
            _monitorTimer.Start();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            string executableName = Path.GetFileName(txtGameName.Text.Trim());
            string processName = Path.GetFileNameWithoutExtension(executableName);
            if (!string.IsNullOrWhiteSpace(processName))
            {
                if (MemoryService.TryGetGameProcessId(processName, out int pid))
                {
                    IntPtr hProc = MemoryService.Open(MemoryService.ProcessAllAccess, false, pid);
                    if (hProc != IntPtr.Zero)
                    {
                        try
                        {
                            SpawnService.RestoreOriginalValues(hProc);
                        }
                        finally
                        {
                            MemoryService.Close(hProc);
                        }
                    }
                }
            }
            _monitorTimer.Stop();
            btnInjetar.Enabled = true;
            btnCancelar.Enabled = false;
            _InjecaoFeita = false;
            ShowStatus(StatusMessages.InjecaoCancelar);
        }

        private void MonitorTimer_Tick(object sender, EventArgs e)
        {
            string executableName = Path.GetFileName(txtGameName.Text.Trim());
            string processName = Path.GetFileNameWithoutExtension(executableName);
            if (string.IsNullOrWhiteSpace(processName))
            {
                return;
            }

            if (!MemoryService.TryGetGameProcessId(processName, out int pid))
            {
                _monitorTimer.Stop();
                btnInjetar.Enabled = true;
                btnCancelar.Enabled = false;
                _InjecaoFeita = false;
                return;
            }

            IntPtr hProc = MemoryService.Open(MemoryService.ProcessAllAccess, false, pid);
            if (hProc == IntPtr.Zero)
            {
                _monitorTimer.Stop();
                btnInjetar.Enabled = true;
                btnCancelar.Enabled = false;
                _InjecaoFeita = false;
                return;
            }

            try
            {
                byte? eslNumber = SpawnService.ReadEslNumber(hProc);
                byte? capNumber = SpawnService.ReadCapNumber(hProc);
                ushort? stageNumber = SpawnService.ReadStageNumber(hProc);

                if (eslNumber == null || capNumber == null || stageNumber == null)
                {
                    return;
                }

                List<SpawnAddress> lista = SpawnService.SelectList(eslNumber.Value);
                if (lista == null || lista.Count == 0)
                {
                    return;
                }
                lista = SpawnService.FilterByCapNumber(lista, capNumber.Value);

                foreach (var addr in lista)
                {
                    MemoryService.Write(hProc, new IntPtr(addr.Address), addr.Values, addr.Values.Length, out _);
                }

                byte[] swapperValues = SpawnService.GetSwapperValues(capNumber.Value, stageNumber.Value);
                MemoryService.Write(hProc, new IntPtr(SpawnService.Swapper), swapperValues, swapperValues.Length, out _);
                byte[] ignoreAttack1Values = SpawnService.GetIgnoreAttack1Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.IgnoreAttack1), ignoreAttack1Values, ignoreAttack1Values.Length, out _);
                byte[] ignoreAttack2Values = SpawnService.GetIgnoreAttack2Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.IgnoreAttack2), ignoreAttack2Values, ignoreAttack2Values.Length, out _);
                byte[] ignoreAttack3Values = SpawnService.GetIgnoreAttack3Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.IgnoreAttack3), ignoreAttack3Values, ignoreAttack3Values.Length, out _);
                byte[] ignoreAttack4Values = SpawnService.GetIgnoreAttack4Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.IgnoreAttack4), ignoreAttack4Values, ignoreAttack4Values.Length, out _);
                byte[] ignoreDoorValues = SpawnService.GetIgnoreDoorValues();
                MemoryService.Write(hProc, new IntPtr(SpawnService.IgnoreDoor), ignoreDoorValues, ignoreDoorValues.Length, out _);
                byte[] removeEnemiesr1001Values = SpawnService.GetRemoveEnemiesr1001Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.RemoveEnemiesr1001), removeEnemiesr1001Values, removeEnemiesr1001Values.Length, out _);
                byte[] removeEnemiesr1002Values = SpawnService.GetRemoveEnemiesr1002Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.RemoveEnemiesr1002), removeEnemiesr1002Values, removeEnemiesr1002Values.Length, out _);
                byte[] removeEnemiesr106Values = SpawnService.GetRemoveEnemiesr106Values();
                MemoryService.Write(hProc, new IntPtr(SpawnService.RemoveEnemiesr106), removeEnemiesr106Values, removeEnemiesr106Values.Length, out _);

                if (!_InjecaoFeita)
                {
                    _InjecaoFeita = true;
                    ShowStatus(StatusMessages.InjecaoConcluida);
                }
            }
            finally
            {
                MemoryService.Close(hProc);
            }
        }
    }
}
