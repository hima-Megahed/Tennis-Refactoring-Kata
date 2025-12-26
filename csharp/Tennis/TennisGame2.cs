using System;

namespace Tennis;

public class TennisGame2(string player1Name, string player2Name) : ITennisGame
{
    private int _player1Points;
    private int _player2Points;

    public string GetScore()
    {
        if (_player1Points == _player2Points)
            return GetAllOrDeuceResult(_player1Points);

        if (Math.Max(_player1Points, _player2Points) >= 4 &&
            Math.Abs(_player1Points - _player2Points) >= 2)
            return GetWinResult(_player1Points, _player2Points);

        if (Math.Abs(_player1Points - _player2Points) > 0 &&
            Math.Min(_player1Points, _player2Points) >= 3)
            return GetAdvantageResult(_player1Points, _player2Points);

        return GetPlayerResult(_player1Points) + "-" + GetPlayerResult(_player2Points);
    }

    public void WonPoint(string player)
    {
        if (player == player1Name)
            _player1Points++;
        else
            _player2Points++;
    }

    private string GetPlayerResult(int playerPoints)
    {
        return playerPoints switch
        {
            0 => "Love",
            1 => "Fifteen",
            2 => "Thirty",
            3 => "Forty",
            _ => ""
        };
    }

    private string GetAdvantageResult(int player1Points, int player2Points)
    {
        return player1Points > player2Points ?
            $"Advantage {player1Name}" : $"Advantage {player2Name}";
    }

    private string GetWinResult(int player1Points, int player2Points)
    {
        return player1Points - player2Points >= 2 ?
            $"Win for {player1Name}" : $"Win for {player2Name}";
    }

    private string GetAllOrDeuceResult(int player1Points)
    {
        if (player1Points < 3)
            return GetPlayerResult(_player1Points) + "-All";

        return "Deuce";
    }
}