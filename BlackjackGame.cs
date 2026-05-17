using System;
using System.Collections.Generic;
using System.Linq;

namespace TwentyOneGame;

public enum Suit { Clubs, Diamonds, Hearts, Spades }

public record Card(Suit Suit, int Rank)
{
    public string RankLabel => Rank switch
    {
        1 => "A",
        11 => "J",
        12 => "Q",
        13 => "K",
        _ => Rank.ToString()
    };

    public string ColorName => (Suit == Suit.Hearts || Suit == Suit.Diamonds) ? "Red" : "Black";

    public int GetCardValue(bool dealerMode)
    {
        // dealerMode currently unused (kept for potential rule variants)
        return Rank switch
        {
            1 => 11,
            11 => 10,
            12 => 10,
            13 => 10,
            _ => Rank
        };
    }
}

public class BlackjackGame
{
    private readonly Random _rng = new();

    public List<Card> PlayerHand { get; } = new();
    public List<Card> DealerHand { get; } = new();

    public int PlayerBestValue => BestValue(PlayerHand);
    public int DealerBestValue => BestValue(DealerHand);

    public bool IsRoundOver { get; private set; }
    public string? OutcomeText { get; private set; }

    private List<Card> _deck = new();

    public void NewRound()
    {
        PlayerHand.Clear();
        DealerHand.Clear();
        OutcomeText = null;
        IsRoundOver = false;
        _deck = CreateShuffledDeck();

        // Initial deal
        PlayerHand.Add(Draw());
        DealerHand.Add(Draw());
        PlayerHand.Add(Draw());
        DealerHand.Add(Draw());

        if (PlayerBestValue == 21)
        {
            // Natural 21 => stand outcome immediately
            ResolveAfterPlayerStands();
        }
        else if (PlayerBestValue > 21)
        {
            IsRoundOver = true;
            OutcomeText = "玩家爆牌！你輸了。";
        }
    }

    public void PlayerHit()
    {
        if (IsRoundOver) return;

        PlayerHand.Add(Draw());

        if (PlayerBestValue > 21)
        {
            IsRoundOver = true;
            OutcomeText = "玩家爆牌！你輸了。";
            return;
        }

        if (PlayerBestValue == 21)
        {
            // allow player to stand; but for simplicity auto-resolve
            ResolveAfterPlayerStands();
        }
    }

    public void PlayerStand()
    {
        if (IsRoundOver) return;
        ResolveAfterPlayerStands();
    }

    private void ResolveAfterPlayerStands()
    {
        // Dealer rule: hit until 17 or more. Soft 17 rule: stand on 17 (including soft)
        while (DealerBestValue < 17)
        {
            DealerHand.Add(Draw());
            if (DealerBestValue > 21)
                break;
        }

        IsRoundOver = true;

        int p = PlayerBestValue;
        int d = DealerBestValue;

        if (d > 21)
        {
            OutcomeText = "莊家爆牌！你贏了。";
            return;
        }

        if (p > d)
        {
            OutcomeText = "你贏了！";
        }
        else if (p < d)
        {
            OutcomeText = "你輸了。";
        }
        else
        {
            OutcomeText = "平手！";
        }
    }

    private Card Draw()
    {
        if (_deck.Count == 0) _deck = CreateShuffledDeck();
        var c = _deck[0];
        _deck.RemoveAt(0);
        return c;
    }

    private List<Card> CreateShuffledDeck()
    {
        var list = new List<Card>(52);
        foreach (Suit s in Enum.GetValues<Suit>())
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                list.Add(new Card(s, rank));
            }
        }
        return list.OrderBy(_ => _rng.Next()).ToList();
    }

    public static int BestValue(IEnumerable<Card> hand)
    {
        int total = 0;
        int aces = 0;

        foreach (var c in hand)
        {
            total += c.Rank switch
            {
                1 => 11,
                11 => 10,
                12 => 10,
                13 => 10,
                _ => c.Rank
            };

            if (c.Rank == 1) aces++;
        }

        // Convert aces from 11 to 1 as needed
        while (total > 21 && aces > 0)
        {
            total -= 10;
            aces--;
        }

        return total;
    }
}

