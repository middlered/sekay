// Sekai.Avatar.AvatarInfoBase
namespace Sekai.Avatar;

class AvatarInfoBase
{
    public AvatarInfoBase()
    {
        TailCall(System.Object..ctor);
    }

    public void DebugSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(NetworkView networkView, Player player)
    {
        if (x1 == 0) goto B6;
        if (x2 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:

    B5:
        return;

    B9:
        if (w8 != 0) goto B4;
        goto B5;

    B6:
        UnresolvedCall();
    }

    public PlayerNotifyProperty<float> get_Alpha()
    {
        return Result();
    }

    public PlayerNotifyProperty<float> get_AnimationSpeed()
    {
        return Result();
    }

    public PlayerNotifyProperty<AvatarData> get_AvatarData()
    {
        return Result();
    }

    public PlayerNotifyProperty<MasterAvatarMotion> get_AvatarMotion()
    {
        return Result();
    }

    public float get_HudScale()
    {
        return Result();
    }

    public bool get_IsMine()
    {
        return Result();
    }

    public bool get_IsVisible()
    {
        return Result();
    }

    public PlayerNotifyProperty<PenlightColorData> get_LeftPenlightColor()
    {
        return Result();
    }

    public string get_NickName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();

    B1:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.WordingManager.Get);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public PlayerNotifyProperty<PenlightColorData> get_RightPenlightColor()
    {
        return Result();
    }

    public float get_SqrDistance()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_Alpha(PlayerNotifyProperty<float> value)
    {
        TailCall(Unresolved);
    }

    public void set_AnimationSpeed(PlayerNotifyProperty<float> value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarData(PlayerNotifyProperty<AvatarData> value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarMotion(PlayerNotifyProperty<MasterAvatarMotion> value)
    {
        TailCall(Unresolved);
    }

    public void set_HudScale(float value)
    {
        return;
    }

    private void set_IsMine(bool value)
    {
        return;
    }

    public void set_IsVisible(bool value)
    {
        return;
    }

    public void set_LeftPenlightColor(PlayerNotifyProperty<PenlightColorData> value)
    {
        TailCall(Unresolved);
    }

    private void set_NickName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_RightPenlightColor(PlayerNotifyProperty<PenlightColorData> value)
    {
        TailCall(Unresolved);
    }

    public void set_SqrDistance(float value)
    {
        return;
    }

    private void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
