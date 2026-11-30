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
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B10:
        if (w8 == 0) goto B36;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B36;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (w8 == 0) goto B32;
        if (w8 == 0) goto B33;

    B20:
        // fcmp s0, s1
        // cmp w8, #0
        if (ArmCondition.LE) goto B34;
        // fcmp s0, s8
        if (ArmCondition.EQ) goto B35;
        if (w8 != 0) goto B35;
        if (x0 == 0) goto B37;
        UnityEngine.AudioSource.Play(/* … */);
        goto B35;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B37;
        _ = UnityEngine.Playables.PlayableDirector.time;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B37;
        CallIndirect(x9);
        if (w8 != 0) goto B11;
        goto B36;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B33:
        UnresolvedCall();
        goto B20;

    B34:

    B35:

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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
