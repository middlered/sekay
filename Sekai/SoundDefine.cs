// Sekai.SoundDefine
namespace Sekai;

class SoundDefine
{
    static SoundDefine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SoundDefine.InitializeSeLobbyPianos(/* … */);
        TailCall(Unresolved);
    }

    public SoundDefine()
    {
        TailCall(System.Object..ctor);
    }

    public static string GetLobbyPianoSE(int octave, SoundDefine.LobbyPianoNoteType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (ArmCondition.MI) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B16;
        System.Array.GetLength(/* … */);
        // cmp w20, w0
        if (ArmCondition.GE) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B16;
        // cmp w20, w10
        if (ArmCondition.HS) goto B17;
        // cmp w9, w19
        if (ArmCondition.LS) goto B17;
        return Result();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public static string GetLobbyScreenMusicCueName(string baseCueName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.Concat);
    }

    public static string GetRoomIdNumberSEName(string number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.Concat);
    }

    private static string[,] InitializeSeLobbyPianos()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Array.GetLength(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;
        goto B6;

    B5:
        System.Array.GetLength(/* … */);
        // cmp x26, w0, sxtw
        if (ArmCondition.GE) goto B12;

    B6:
        System.Array.GetLength(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x25, x9
        if (ArmCondition.HS) goto B14;
        // cmp x27, w8, uxtw
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        System.Array.GetLength(/* … */);
        // cmp x27, w0, sxtw
        if (ArmCondition.LT) goto B8;
        goto B5;

    B12:
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public static SoundDefine.TitleCallValues get_DefaultTitleCallValue()
    {
        return Result();
    }

}
