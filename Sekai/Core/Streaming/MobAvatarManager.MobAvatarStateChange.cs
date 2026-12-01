// Sekai.Core.Streaming.MobAvatarManager.MobAvatarStateChange
namespace Sekai.Core.Streaming;

class MobAvatarManager.MobAvatarStateChange
{
    static MobAvatarStateChange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public MobAvatarStateChange()
    {
        TailCall(System.Object..ctor);
    }

    public static MobAvatarManager.MobAvatarStateChange GetMobAvatarStateChange()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public void Process(MobAvatar avatar)
    {
        // cmp w8, #2
        if (ArmCondition.GT) goto B25;
        if (w8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if (x1 == 0) goto B18;
        Core.Streaming.MobAvatar.ChangeSpeed(/* … */);
        UnityEngine.Random.Range(/* … */);
        TailCall(Sekai.Core.Streaming.MobAvatar.ForcePlay);

    B25:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B33;
        // cmp w8, #5
        if (ArmCondition.NE) goto B13;
        if (x1 == 0) goto B18;

    B13:
        return;

    B29:
        if (x1 == 0) goto B18;
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeDirection);

    B30:
        if (x1 == 0) goto B18;
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeSpeed);

    B31:
        if (x1 == 0) goto B18;
        Core.Streaming.MobAvatar.SetHideBackState(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B33:
        if (x1 == 0) goto B18;
        return;

    B34:
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);

    B18:
        UnresolvedCall();
    }

    public static void SetMobAvatarStateChange(MobAvatarManager.MobAvatarStateChange stateChange)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
