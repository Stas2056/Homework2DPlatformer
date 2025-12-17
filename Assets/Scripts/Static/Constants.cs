using UnityEngine;

public static class Constants
{
    public static class AnimatorParams
    {
        public static readonly int Idle = Animator.StringToHash(nameof(Idle));
        public static readonly int Run = Animator.StringToHash(nameof(Run));
        public static readonly int Jump = Animator.StringToHash(nameof(Jump));
    }

    public static class InputReaderParams
    {
        public const string Horizontal = "Horizontal";
        public const KeyCode W = KeyCode.W;
    }
}