// Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData
namespace Sekai.UI;

class UIPartsReleaseConditionsBalloon.ViewData
{
    public ViewData(int releaseConditionId, bool needsCanvas = true, int extraId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #3
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B16;

    B8:
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B11:
        return Result();

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public ViewData(string description, Action onTransition, bool needsCanvas = true)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_Description()
    {
        return Result();
    }

    public bool get_IsTransitionable()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterReleaseCondition get_MasterReleaseCondition()
    {
        return Result();
    }

    public bool get_NeedsCanvas()
    {
        return Result();
    }

    public Action get_OnTransition()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 2.
}
