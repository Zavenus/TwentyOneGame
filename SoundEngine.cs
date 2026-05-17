using System;
using System.IO;
using System.Media;

namespace TwentyOneGame;

public class SoundEngine
{
    private readonly string _baseDir;
    private readonly bool _enabled;

    public SoundEngine(bool enabled)
    {
        _enabled = enabled;
        _baseDir = AppContext.BaseDirectory;
    }

    private void TryPlay(string fileName)
    {
        if (!_enabled) return;
        try
        {
            var path = Path.Combine(_baseDir, "Resources", fileName);
            if (!File.Exists(path)) return;
            using var player = new SoundPlayer(path);
            player.Play();
        }
        catch
        {
            // ignore missing/unsupported audio
        }
    }

    public void ButtonClick() => TryPlay("button.wav");
    public void DealCard() => TryPlay("deal.wav");
    public void Win() => TryPlay("win.wav");
    public void Lose() => TryPlay("lose.wav");
    public void StartBackground() => TryPlay("bgm.wav");
    public void StopBackground() { /* optional: no-op for placeholder */ }
}

