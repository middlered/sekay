// Sekai.TournamentModeToggle
namespace Sekai;

class TournamentModeToggle
{
    static TournamentModeToggle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public TournamentModeToggle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    internal void Initialize(Action onToggleOnEvent, Action onToggleOffEvent, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x23 == 0) goto B19;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        if (x22 != 0) goto B11;
        goto B19;

    B10:
        UnresolvedCall();
        if (x22 == 0) goto B19;

    B11:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B16;

    B14:
        UnresolvedCall();

    B15:

    B16:
        UnresolvedCall();
        TournamentModeToggle.IsTournamentMode(/* … */);
        if (x21 == 0) goto B19;
        // cmp w0, #0
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B19:
        UnresolvedCall();
    }

    public bool IsTournamentMode(int musicId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B14:
        return Result();

    B12:
        UnresolvedCall();
    }

    internal void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetMusicId(int id)
    {
        return;
    }

    internal void SetToggleState(UIPartsToggleBase.State state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        // cmp w19, #2
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public UIPartsReleaseConditionsBalloon get_Balloon()
    {
        return Result();
    }

}
