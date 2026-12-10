// Scene build indices (see File > Build Profiles / EditorBuildSettings).
public static class SceneIndex
{
    public const int Intro = 0;
    public const int Menu = 1;
    public const int AllLevels = 2;
    // Level N is at build index N + LevelOffset.
    public const int LevelOffset = 2;
}

// Physics layers. Must match Project Settings > Tags and Layers.
public static class Layers
{
    public const int Ground = 8;
    public const int Player = 9;
    public const int Bullet = 10;
    public const int EnemyCollider = 11;
    public const int Invincible = 13;
    public const int Wall = 14;
}
