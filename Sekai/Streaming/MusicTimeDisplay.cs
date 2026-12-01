// Sekai.Streaming.MusicTimeDisplay
namespace Sekai.Streaming;

class MusicTimeDisplay
{
    public MusicTimeDisplay()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;
        goto B39;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;

    B39:
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;

    B11:
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;
        goto B36;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Playables.PlayableDirector.time;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B37;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        goto B36;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // fcmp s0, s1
        // cmp w20, #1
        if (ArmCondition.LT) goto B54;
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B54;
        if (w8 != 0) goto B54;
        if (x0 == 0) goto B37;
        UnityEngine.AudioSource.Play(/* … */);

    B54:

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    public static PlayableDirector get_PlayableDirector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void set_PlayableDirector(PlayableDirector value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
