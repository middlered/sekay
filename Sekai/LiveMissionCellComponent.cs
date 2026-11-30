// Sekai.LiveMissionCellComponent
namespace Sekai;

class LiveMissionCellComponent
{
    public LiveMissionCellComponent()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private UIPartsThumbnail CreateThumbnail(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.LiveMissionCellComponent.CreateThumbnailByExpandResourceBox);

    B5:
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B6:
        UnresolvedCall();
    }

    private UIPartsThumbnail CreateThumbnailByExpandResourceBox(MasterResourceBox box)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B5:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;

    B13:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B19;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B19:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.LiveMissionDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void SetActiveAchieveObject(bool active)
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetLine(bool isActive)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup(LiveMissionViewData viewData, Action<LiveMissionViewData> onClickCell)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<LiveMissionCellComponent.<>c__DisplayClass13_0>(/* … */);
        if (x21 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B57;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B62;
        // cmp x9, x1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B57;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B57;

    B11:
        if (x0 == 0) goto B57;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B57;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B57;
        LiveMissionCellComponent.SetupCellView(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B57;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B57;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B20;

    B19:
        UnityEngine.Object.Destroy(/* … */);

    B20:
        if (x21 == 0) goto B58;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        // cmp w10, w9
        if (ArmCondition.LO) goto B56;
        // cmp x8, x1
        if (ArmCondition.NE) goto B56;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B40:
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x21 != 0) goto B63;
        LiveMissionCellComponent.SetupThumbnail(/* … */);
        if (x8 == 0) goto B57;
        if (x19 == 0) goto B57;
        // cmp w9, #1
        if (ArmCondition.LT) goto B55;

    B53:
        if (x0 == 0) goto B57;
        // cmp w21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B53;

    B55:
        return;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B41;
        goto B48;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCellView(LiveMissionCellComponent.CellState state)
    {
        if (x0 == 0) goto B19;
        // cmp w1, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        // cmp w19, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        // cmp w19, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if (x0 == 0) goto B19;
        // cmp w19, #2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Behaviour.enabled;
        if (x21 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        // cmp w21, #2
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B18;
        if (x0 == 0) goto B19;
        // cmp w19, #4
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B22;
        _ = MasterLiveMissionModel.Rewards;
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B8;

    B7:
        // cmp w23, w8
        if (ArmCondition.GE) goto B22;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B7;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        LiveMissionCellComponent.CreateThumbnailByExpandResourceBox(/* … */);
        if (w8 != 0) goto B19;
        goto B18;

    B17:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;
        if (x22 == 0) goto B35;
        UIPartsThumbnail.Stretch(/* … */);
        goto B7;

    B22:
        return;

    B23:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B25:
        if (w8 == 0) goto B33;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(CP.LogUtility.LogError);

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B35:
        UnresolvedCall();
    }

}
