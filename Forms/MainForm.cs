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

        private readonly CheatEngineService _cheatService = new();

        public MainForm()
        {
            Text = "Luis Tool";
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Width = 420;
            Height = 300;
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
                Left = 30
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
                Left = 30
            };
            panel.Controls.Add(buttonPanel);

            btnInjetar = new Button
            {
                Text = "Injetar",
                Left = 0,
                Top = 6,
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
                Left = 140,
                Top = 6,
                Width = 120,
                Height = 32,
                BackColor = Color.FromArgb(255, 255, 255),
                FlatStyle = FlatStyle.Flat
            };
            btnCancelar.FlatAppearance.BorderColor = Color.Black;
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.Click += BtnCancelar_Click;
            buttonPanel.Controls.Add(btnCancelar);

            lblStatus = new Label
            {
                Text = "Pronto.",
                Left = 30,
                Top = 130,
                Width = 360,
                Height = 30,
                AutoSize = false,
                Padding = new Padding(8, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Consolas", 10)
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
        }

        private void ShowStatus(string message)
        {
            statusTimer.Stop();
            lblStatus.Text = message;
            statusTimer.Start();
        }

        private async void BtnInjetar_Click(object sender, EventArgs e)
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

            try
            {
                ShowStatus(StatusMessages.Injetando);

                byte? eslNumber = CheatEngineService.ReadEslNumber(hProc);
                byte? modoOpcao = CheatEngineService.ReadModoOpcao(hProc);

                if (eslNumber == null || modoOpcao == null)
                {
                    ShowStatus(StatusMessages.CondicaoNaoAtendida);
                    return;
                }

                List<CheatAddress> lista = CheatEngineService.SelectList(eslNumber.Value, modoOpcao.Value);
                if (lista == null || lista.Count == 0)
                {
                    ShowStatus(StatusMessages.CondicaoNaoAtendida);
                    return;
                }

                bool allOk = true;
                foreach (var addr in lista)
                {
                    bool ok = MemoryService.Write(hProc, new IntPtr(addr.Address), addr.Values, addr.Values.Length, out _);
                    if (!ok)
                    {
                        allOk = false;
                    }
                }

                if (allOk)
                {
                    ShowStatus(StatusMessages.InjecaoConcluida);
                }
                else
                {
                    ShowStatus(StatusMessages.InjecaoFalhou);
                }
            }
            finally
            {
                MemoryService.Close(hProc);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            ShowStatus(StatusMessages.CancelarSemFuncao);
        }
    }
}
