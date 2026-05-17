namespace TwentyOneGame;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private Label playerLabel;
    private Label dealerLabel;
    private FlowLayoutPanel playerHandPanel;
    private FlowLayoutPanel dealerHandPanel;
    private Label statusLabel;
    private Label totalsLabel;
    private Button startButton;
    private Button hitButton;
    private Button standButton;
    private Button newGameButton;
    private CheckBox soundCheckBox;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 600);
        Text = "21點 - TwentyOneGame";

        playerLabel = new Label();
        playerLabel.AutoSize = false;
        playerLabel.TextAlign = ContentAlignment.MiddleCenter;
        playerLabel.Font = new Font("Microsoft JhengHei", 14F, FontStyle.Bold);
        playerLabel.Location = new Point(40, 20);
        playerLabel.Size = new Size(900, 26);
        playerLabel.Text = "玩家";

        dealerLabel = new Label();
        dealerLabel.AutoSize = false;
        dealerLabel.TextAlign = ContentAlignment.MiddleCenter;
        dealerLabel.Font = new Font("Microsoft JhengHei", 14F, FontStyle.Bold);
        dealerLabel.Location = new Point(40, 290);
        dealerLabel.Size = new Size(900, 26);
        dealerLabel.Text = "莊家";

        playerHandPanel = new FlowLayoutPanel();
        playerHandPanel.Location = new Point(40, 50);
        playerHandPanel.Size = new Size(900, 200);
        playerHandPanel.AutoScroll = true;

        dealerHandPanel = new FlowLayoutPanel();
        dealerHandPanel.Location = new Point(40, 320);
        dealerHandPanel.Size = new Size(900, 200);
        dealerHandPanel.AutoScroll = true;

        statusLabel = new Label();
        statusLabel.AutoSize = false;
        statusLabel.TextAlign = ContentAlignment.MiddleCenter;
        statusLabel.Font = new Font("Microsoft JhengHei", 12F, FontStyle.Regular);
        statusLabel.Location = new Point(40, 250);
        statusLabel.Size = new Size(900, 30);
        statusLabel.Text = "按開始遊戲";

        totalsLabel = new Label();
        totalsLabel.AutoSize = false;
        totalsLabel.Font = new Font("Microsoft JhengHei", 11F, FontStyle.Regular);
        totalsLabel.TextAlign = ContentAlignment.MiddleCenter;
        totalsLabel.Location = new Point(40, 220);
        totalsLabel.Size = new Size(900, 28);
        totalsLabel.Text = "玩家: 0   莊家: 0";

        startButton = new Button();
        startButton.Text = "開始 / 發牌";
        startButton.Font = new Font("Microsoft JhengHei", 11F, FontStyle.Bold);
        startButton.Location = new Point(40, 530);
        startButton.Size = new Size(220, 40);

        hitButton = new Button();
        hitButton.Text = "要牌";
        hitButton.Font = new Font("Microsoft JhengHei", 11F, FontStyle.Bold);
        hitButton.Location = new Point(270, 530);
        hitButton.Size = new Size(160, 40);

        standButton = new Button();
        standButton.Text = "停牌";
        standButton.Font = new Font("Microsoft JhengHei", 11F, FontStyle.Bold);
        standButton.Location = new Point(440, 530);
        standButton.Size = new Size(160, 40);

        newGameButton = new Button();
        newGameButton.Text = "重開";
        newGameButton.Font = new Font("Microsoft JhengHei", 11F, FontStyle.Bold);
        newGameButton.Location = new Point(610, 530);
        newGameButton.Size = new Size(160, 40);

        soundCheckBox = new CheckBox();
        soundCheckBox.Text = "音效開啟";
        soundCheckBox.Checked = true;
        soundCheckBox.Font = new Font("Microsoft JhengHei", 10F, FontStyle.Regular);
        soundCheckBox.Location = new Point(780, 532);
        soundCheckBox.Size = new Size(160, 30);

        Controls.Add(playerLabel);
        Controls.Add(dealerLabel);
        Controls.Add(playerHandPanel);
        Controls.Add(dealerHandPanel);
        Controls.Add(statusLabel);
        Controls.Add(totalsLabel);
        Controls.Add(startButton);
        Controls.Add(hitButton);
        Controls.Add(standButton);
        Controls.Add(newGameButton);
        Controls.Add(soundCheckBox);

        #endregion
    }
}

