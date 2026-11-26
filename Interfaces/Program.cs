using System;

MusicPlayer player = new MusicPlayer();

Console.WriteLine("Pista inicial: " + player.GetCurrentTrack());
player.Play();

player.LoadTrack("Clocks - Coldplay");
Console.WriteLine("Pista actual: " + player.GetCurrentTrack());
player.Play();

player.Pause();
player.Stop();

Console.WriteLine("Pista tras detener: " + player.GetCurrentTrack());
player.Play();