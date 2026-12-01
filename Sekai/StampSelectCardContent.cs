// Sekai.StampSelectCardContent
namespace Sekai;

class StampSelectCardContent
{
    public StampSelectCardContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddMissionButton(StampMissionData missionData, AssetBundleLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x0 != 0) goto B7;
        goto B16;

    B6:
        if (x0 == 0) goto B16;

    B7:
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B16;
        StampCardMissionButton.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        _ = StampCardData.CardAssetBundleName;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        TailCall(Sekai.StampCardCompleteMissionIcon.Setup);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickMissionButton(StampCardMissionButton button)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.PanelMissionDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(StampCardData data, AssetBundleLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        StampSelectCardContent.AddMissionButton(/* … */);
        goto B5;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B16;
        _ = StampCardData.CardAssetBundleName;
        if (x21 == 0) goto B16;
        StampCardBoard.Setup(/* … */);
        return;

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
