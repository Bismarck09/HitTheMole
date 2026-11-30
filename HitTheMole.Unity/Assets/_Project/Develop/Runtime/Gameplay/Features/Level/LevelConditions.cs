using System;
using UnityEngine;

[Serializable]
internal sealed class LevelConditions
{
    [SerializeField, Range(1, 3)] private int _rows = 3;
    [SerializeField, Range(1, 3)] private int _columns = 3;
    [SerializeField, Min(1)] private int _countPointsRequiredToWin = 10;
    [SerializeField, Min(1)] private int _health = 10;
    [SerializeField, Min(0.01f)] private float _popUpInterval = 1f;
    [SerializeField, Min(0.01f)] private float _popUpDuration = 1.5f;
    [SerializeField, Min(0)] private int _goldPerClick = 1;

    public int Rows => Mathf.Clamp(_rows, 1, 3);
    public int Columns => Mathf.Clamp(_columns, 1, 3);
    public int CountPointsRequiredToWin => _countPointsRequiredToWin;
    public int Health => _health;
    public float PopUpInterval => _popUpInterval;
    public float PopUpDuration => _popUpDuration;
    public int GoldPerClick => _goldPerClick;
}
