// Sekai.UI.CostumeSelectColorCell
namespace Sekai.UI;

class CostumeSelectColorCell
{
    public CostumeSelectColorCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickInnerCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CostumeUtility.GetReleaseCondition(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B11;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x1 == 0) goto B11;

    B10:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(CostumeSelectColorCell.ViewData viewData, UnitType selectUnitType, ScreenLayerLiveCostumeSelect.SelectMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B10;
        _ = UserCostume3DStatus.Status;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;

    B6:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B17;

    B10:
        // cmp w23, #1
        if (ArmCondition.NE) goto B6;

    B11:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B26;
        _ = UserCostume3DStatus.Status;
        if (x23 == 0) goto B26;
        // cmp w0, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;

    B17:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B26;
        UIPartsThumbnail.Stretch(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B26;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

}
