using UnityEngine;

public static class GameSystem
{
    public static float DeltaTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.deltaTime;
    public static float FixedTime => GameController.Instance.IsPaused ? 0 : GameController.Instance.GameSpeed * Time.fixedDeltaTime;
}
