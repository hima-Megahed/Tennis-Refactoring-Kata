using System;

namespace Tennis;

public class TennisGame1(string player1Name, string player2Name) : ITennisGame
{
    private int _member1Score = 0;
    private int _member2Score = 0;

    public void WonPoint(string playerName)
    {
        if (playerName == player1Name)
            _member1Score += 1;
        else
            _member2Score += 1;
    }

    public string GetScore()
    {
        if (_member1Score == _member2Score)
            return GetPlayersEqualScoreResult();
            
        if (_member1Score >= 4 || _member2Score >= 4)
            return GetPlayersMaxScoreResult();
            
        return GetPlayerScoreResult(_member1Score) + "-" + GetPlayerScoreResult(_member2Score);
    }

    private string GetPlayersEqualScoreResult()
    {
        return _member1Score switch
        {
            0 => "Love-All",
            1 => "Fifteen-All",
            2 => "Thirty-All",
            _ => "Deuce"
        };
    }

    private string GetPlayersMaxScoreResult()
    {
        var scoreDifference = _member1Score - _member2Score;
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