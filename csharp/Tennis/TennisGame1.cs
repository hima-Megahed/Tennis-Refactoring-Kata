using System;

namespace Tennis;

public class TennisGame1(string player1Name, string player2Name) : ITennisGame
{
    private int _player1Score = 0;
    private int _player2Score = 0;

    public void WonPoint(string playerName)
    {
        if (playerName == player1Name)
            _player1Score++;
        else
            _player2Score++;
    }

    public string GetScore()
    {
        if (_player1Score == _player2Score)
            return GetPlayersEqualScoreResult();
            
        if (_player1Score >= 4 || _player2Score >= 4)
            return GetAdvantageOrWinScoreResult();
            
        return GetPlayerScoreResult(_player1Score) + "-" + GetPlayerScoreResult(_player2Score);
    }

    private string GetPlayersEqualScoreResult()
    {
        return _player1Score switch
        {
            0 => "Love-All",
            1 => "Fifteen-All",
            2 => "Thirty-All",
            _ => "Deuce"
        };
    }

    private string GetAdvantageOrWinScoreResult()
    {
        var scoreDifference = _player1Score - _player2Score;
        return scoreDifference switch
        {
            1 => "Advantage player1",
            -1 => "Advantage player2",
            >= 2 => "Win for player1",
            _ => "Win for player2"
        };
    }

    private string GetPlayerScoreResult(int  playerScore)
    {
        return playerScore switch
        {
            0 => "Love",
            1 => "Fifteen",
            2 => "Thirty",
            3 => "Forty",
            _ => throw new ArgumentOutOfRangeException(nameof(playerScore), playerScore, null)
        };
    }
}