// Sekai.ActionSetDetailPlayer
namespace Sekai;

class ActionSetDetailPlayer
{
    public ActionSetDetailPlayer()
    {
        TailCall(System.Object..ctor);
    }

    public bool GetShowNewIcon()
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (x8 != 0) goto B8;
        goto B14;

    B7:
        if (x8 == 0) goto B14;

    B8:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public int get_ActionSetId()
    {
        return Result();
    }

    public ActionSetDetailPlayer.PathOptionEffectState get_BalloonState()
    {
        return Result();
    }

    public float get_BeforeTimeProgress()
    {
        return Result();
    }

    public AreaObjectCharacter get_Chara()
    {
        return Result();
    }

    public ActionSetController get_Controller()
    {
        return Result();
    }

    public int get_CurrentPathIndex()
    {
        return Result();
    }

    public ActionSetDetail get_Detail()
    {
        return Result();
    }

    public ActionSetDetailPlayer.PathOptionEffectState get_EmoteState()
    {
        return Result();
    }

    public bool get_IsFinish()
    {
        return Result();
    }

    public float get_TimeProgress()
    {
        return Result();
    }

    public void set_ActionSetId(int value)
    {
        return;
    }

    public void set_BalloonState(ActionSetDetailPlayer.PathOptionEffectState value)
    {
        return;
    }

    public void set_BeforeTimeProgress(float value)
    {
        return;
    }

    public void set_Chara(AreaObjectCharacter value)
    {
        TailCall(Unresolved);
    }

    public void set_Controller(ActionSetController value)
    {
        TailCall(Unresolved);
    }

    public void set_CurrentPathIndex(int value)
    {
        return;
    }

    public void set_Detail(ActionSetDetail value)
    {
        TailCall(Unresolved);
    }

    public void set_EmoteState(ActionSetDetailPlayer.PathOptionEffectState value)
    {
        return;
    }

    public void set_IsFinish(bool value)
    {
        return;
    }

    public void set_TimeProgress(float value)
    {
        return;
    }

}
