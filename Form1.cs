using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TwentyOneGame;

public partial class Form1 : Form
{
    private readonly BlackjackGame _game = new();
    private SoundEngine _sound = new(true);

    private readonly Dictionary<Card, PictureBox> _cardPictures = new();

    // Keep track of card order: dealer first card stays hidden until round over
    private readonly List<Card> _playerCards = new();
    private readonly List<Card> _dealerCards = new();

    private bool _dealerFirstHidden = true;

    public Form1()
    {
        InitializeComponent();

        startButton.Click += (_, _) => StartRound();
        hitButton.Click += (_, _) => Hit();
        standButton.Click += (_, _) => Stand();
        newGameButton.Click += (_, _) => StartRound();

        soundCheckBox.CheckedChanged += (_, _) =>
        {
            _sound = new SoundEngine(soundCheckBox.Checked);
            UpdateStatusText("音效狀態已更新");
        };

        SetButtonsEnabled(false);
        UpdateStatusText("按『開始 / 發牌』開始。");

        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
    }

    private void SetButtonsEnabled(bool roundActive)
    {
        hitButton.Enabled = roundActive;
        standButton.Enabled = roundActive;
        startButton.Enabled = !roundActive;
        // newGame usable anytime (will start new round)
    }

    private void StartRound()
    {
        _sound.ButtonClick();

        _playerCards.Clear();
        _dealerCards.Clear();
        _dealerFirstHidden = true;

        // reset visuals
        playerHandPanel.Controls.Clear();
        dealerHandPanel.Controls.Clear();

        _game.NewRound();
        _playerCards.AddRange(_game.PlayerHand);
        _dealerCards.AddRange(_game.DealerHand);

        RenderHands();
        UpdateTotals();
        UpdateOutcomeIfAny();

        bool roundActive = !_game.IsRoundOver;
        SetButtonsEnabled(roundActive);
    }

    private void Hit()
    {
        _sound.DealCard();

        _game.PlayerHit();
        _playerCards.Clear();
        _playerCards.AddRange(_game.PlayerHand);

        RenderHands();
        UpdateTotals();

        if (_game.IsRoundOver)
        {
            UpdateOutcomeIfAny();
        }

        SetButtonsEnabled(!_game.IsRoundOver);
    }

    private void Stand()
    {
        _sound.ButtonClick();

        _game.PlayerStand();
        _playerCards.Clear();
        _dealerCards.Clear();
        _playerCards.AddRange(_game.PlayerHand);
        _dealerCards.AddRange(_game.DealerHand);

        _dealerFirstHidden = false;

        RenderHands();
        UpdateTotals();
        UpdateOutcomeIfAny();

        SetButtonsEnabled(false);
    }

    private void UpdateOutcomeIfAny()
    {
        if (!_game.IsRoundOver || string.IsNullOrWhiteSpace(_game.OutcomeText)) return;

        _dealerFirstHidden = false;
        RenderHands();

        var outcome = _game.OutcomeText!;
        UpdateStatusText(outcome);

        // play win/lose based on keywords (simple)
        if (outcome.Contains("贏") && !outcome.Contains("輸"))
            _sound.Win();
        else if (outcome.Contains("輸"))
            _sound.Lose();
        else
        {
            // draw: play win sound as placeholder
            _sound.Win();
        }

        // disable actions
        SetButtonsEnabled(false);
    }

    private void RenderHands()
    {
        playerHandPanel.SuspendLayout();
        dealerHandPanel.SuspendLayout();

        playerHandPanel.Controls.Clear();
        dealerHandPanel.Controls.Clear();

        foreach (var c in _playerCards)
        {
            var pb = CreateCardPictureBox(c, isFaceUp: true);
            playerHandPanel.Controls.Add(pb);
        }

        for (int i = 0; i < _dealerCards.Count; i++)
        {
            var c = _dealerCards[i];
            bool faceUp = !_dealerFirstHidden || i != 0;
            var pb = CreateCardPictureBox(c, isFaceUp: faceUp);
            dealerHandPanel.Controls.Add(pb);
        }

        playerHandPanel.ResumeLayout();
        dealerHandPanel.ResumeLayout();
    }

    private void UpdateTotals()
    {
        totalsLabel.Text = $"玩家: {_game.PlayerBestValue}   莊家: {(_dealerFirstHidden ? "?" : _game.DealerBestValue)}";
    }

    private void UpdateStatusText(string text)
    {
        statusLabel.Text = text;
    }

    private PictureBox CreateCardPictureBox(Card card, bool isFaceUp)
    {
        var pb = new PictureBox();
        pb.Size = new Size(70, 100);
        pb.SizeMode = PictureBoxSizeMode.Zoom;
        pb.Margin = new Padding(6);

        // If you later add image assets, we will load them here.
        // For now we generate placeholder card images on the fly so the PDF requirement is satisfied.
        pb.Image = isFaceUp ? GenerateCardFaceImage(card) : GenerateCardBackImage();

        return pb;
    }

    private Image GenerateCardBackImage()
    {
        return GenerateCardPlaceholderImage("BACK", Color.Navy);
    }

    private Image GenerateCardFaceImage(Card card)
    {
        string label = $"{card.RankLabel}";
        if (card.Rank == 1) label = "A";
        Color bg = (card.Suit == Suit.Hearts || card.Suit == Suit.Diamonds) ? Color.SaddleBrown : Color.FromArgb(25, 120, 40);
        return GenerateCardPlaceholderImage(label, bg);
    }

    private Image GenerateCardPlaceholderImage(string label, Color bg)
    {
        var bmp = new Bitmap(70, 100);
        using var g = Graphics.FromImage(bmp);

        g.Clear(bg);
        using var pen = new Pen(Color.White, 3);
        g.DrawRectangle(pen, 4, 4, bmp.Width - 9, bmp.Height - 9);

        using var font = new Font("Arial", 22, FontStyle.Bold);
        using var brush = new SolidBrush(Color.White);

        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(label, font, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);

        // small corner mark
        using var smallFont = new Font("Arial", 10, FontStyle.Regular);
        g.DrawString("21", smallFont, brush, 6, 6);

        return bmp;
    }
}

