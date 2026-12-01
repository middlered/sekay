// Sekai.UIPartsGroupMusicDifficultyClearStatus
namespace Sekai;

class UIPartsGroupMusicDifficultyClearStatus
{
    public UIPartsGroupMusicDifficultyClearStatus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static Dictionary<string, MusicClearStatus> BuildCustomScoreClearStatusDic()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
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
        if (x21 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        if (x19 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B22;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x19 == 0) goto B57;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B22;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x21 == 0) goto B39;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x19 == 0) goto B58;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        MusicUtility.GetClearStatusFromPlayResult(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B39;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        return Result();

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B79;
        goto B79;
        goto B79;
        goto B74;
        goto B79;
        goto B84;
        goto B84;
        goto B84;
        goto B74;
        goto B79;
        goto B84;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B54;
        goto B86;

    B78:
        UnresolvedCall();
        goto B88;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B35;
        goto B86;

    B83:
        UnresolvedCall();
        goto B88;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel masterMusicAllModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B13:
        MusicUtility.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B9;

    B6:
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel masterMusicAllModel, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic)
    {
        UIPartsGroupMusicDifficultyClearStatus.BuildCustomScoreClearStatusDic(/* … */);
        if (x22 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup(MusicSelectCellBase.ViewData viewData)
    {
        if (x23 == 0) goto B6;
        // cmp w8, #1
        if (x1 == 0) goto B15;
        if (ArmCondition.LT) goto B16;

    B11:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        UI.MusicSelectCellBase.ViewData.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B11;
        goto B16;

    B15:
        if (ArmCondition.GE) goto B17;

    B16:
        return;

    B17:

    B6:
        UnresolvedCall();
    }

    public void Setup(MusicViewDataBase viewData)
    {
        if (x23 == 0) goto B6;
        // cmp w8, #1
        if (x1 == 0) goto B34;
        if (ArmCondition.LT) goto B35;

    B31:
        if (x20 == 0) goto B6;
        MusicViewDataBase.GetClearStatus(/* … */);
        MusicDifficultyClearStatusInfo.Setup(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B31;
        goto B35;

    B34:
        if (ArmCondition.GE) goto B36;

    B35:
        return;

    B36:

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
