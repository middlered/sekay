// Sekai.CriPlayer
namespace Sekai;

class CriPlayer
{
    public CriPlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName, int playerPoolSize, int playbackPoolSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<CP.CRI.CriCorePlayer>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x10 == 0) goto B8;
        // cmp x8, x11
        if (ArmCondition.HS) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected virtual void CreatePlayer(SoundManager.AddPlayerHandler addPlayerCallback, string playerPrefixName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x20 == 0) goto B13;

    B5:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x8);
        if (x25 == 0) goto B14;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B8:
        // cmp w24, w8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);

    B14:
        UnresolvedCall();
    }

    public virtual void Destroy()
    {
        return;
    }

    public void Destroy(SoundManager.DestroyPlayerHandler destroyPlayerCallback)
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        if (x1 == 0) goto B4;

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x8);
        // cmp w8, w9
        if (ArmCondition.LT) goto B2;

    B3:
        UnresolvedCall();
        return;

    B4:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
    }

    public int GetPlaybackIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B21;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B11;

    B7:
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        // cmp w10, w9
        if (ArmCondition.HS) goto B21;
        CriWare.CriAtomExPlayback.GetStatus(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B20;
        if (x8 != 0) goto B7;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B16:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public CriAtomExPlayer GetPlayer(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public virtual int GetPlayerIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, w10
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B13;

    B8:
        // cmp w20, w9
        if (ArmCondition.GE) goto B14;
        // cmp w10, w9
        if (ArmCondition.HS) goto B23;
        if (x0 == 0) goto B13;
        CriWare.CriAtomExPlayer.GetStatus(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B22;
        if (x8 != 0) goto B8;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        return;
    }

    public void SetVolume(float volume, float masterVolume)
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B2:
        if (x8 == 0) goto B7;
        // cmp w20, w9
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B2;

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void UpdateAll()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B2:
        if (x8 == 0) goto B7;
        // cmp w20, w9
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        CriWare.CriAtomExPlayer.UpdateAll(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B2;

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public float get_PlayerVolume()
    {
        return Result();
    }

    public float get_Volume()
    {
        return Result();
    }

    public void set_Volume(float value)
    {
        return;
    }

}
