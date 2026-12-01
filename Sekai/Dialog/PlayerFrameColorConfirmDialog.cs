// Sekai.Dialog.PlayerFrameColorConfirmDialog
namespace Sekai.Dialog;

class PlayerFrameColorConfirmDialog
{
    public PlayerFrameColorConfirmDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(ScreenLayerPlayerFrameColorSettingModel model, Action onListPreview)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        Dialog.PlayerFrameColorConfirmDialog.SetupPartItems(/* … */);
        Dialog.PlayerFrameColorConfirmDialog.SetupPreviewCell(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    private void SetupPartItems(ScreenLayerPlayerFrameColorSettingModel model)
    {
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
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w8
        Dialog.PlayerFrameColorConfirmPartItem.Setup(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B25;

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPreviewCell(ScreenLayerPlayerFrameColorSettingModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserInformationModel.UserName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x0 == 0) goto B13;
        MultiLiveMatchingRoomPlayerCell.Setup(/* … */);
        if (x0 == 0) goto B13;
        MultiLivePlayerCellBase.HideSelectDifficulty(/* … */);
        if (x0 == 0) goto B13;
        MultiLivePlayerCellBase.HideReady(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
