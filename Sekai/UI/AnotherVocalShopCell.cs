// Sekai.UI.AnotherVocalShopCell
namespace Sekai.UI;

class AnotherVocalShopCell
{
    public AnotherVocalShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x23 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B13:
        UnresolvedCall();
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.AnotherVocalPurchaseConfirmDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickDetailOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnClickLock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B7;
        _ = MasterMusicModel.ReleaseConditionId;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnLongClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.AnotherVocalPurchaseConfirmDialog.Setup);

    B7:
        UnresolvedCall();
    }

    public void Setup(AnotherVocalShopCellViewData viewData, TweenRotation masterBadgeTween)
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

    B2:
        UnresolvedCall();
        if (x9 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;
        UnresolvedCall();
        if (x20 == 0) goto B70;
        if (x8 == 0) goto B70;
        System.String.op_Equality(/* … */);
        if (x8 == 0) goto B70;
        System.String.op_Equality(/* … */);
        if (x8 == 0) goto B70;
        UnresolvedCall();
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B70;
        UI.MusicShopCellView.Setup(/* … */);
        if (x8 == 0) goto B70;
        if (x9 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B87;
        goto B88;

    B87:

    B88:
        if (x0 == 0) goto B70;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B90:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B71;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B72;
        UIPartsCharacterIcon.Setup(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B91:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B71;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B72;
        UIPartsCharacterIcon.Setup(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B71;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B72;
        UIPartsCharacterIcon.Setup(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B93:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B71;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B72;
        UIPartsCharacterIcon.Setup(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B71;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x20 == 0) goto B72;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);

    B67:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B96:
        if (w9 == 0) goto B99;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B100;
        goto B68;

    B99:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;

    B100:
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        _ = MasterMusicVocalModel.Id;
        if (x20 == 0) goto B70;
        UIPartsMVIconGroup.Setup(/* … */);

    B68:
        if (x0 == 0) goto B70;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        return;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B96;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B6;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        // fcmp s1, s0
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        return;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        return;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B15:
        UnresolvedCall();
    }

    public AnotherVocalShopCellViewData get_Data()
    {
        return Result();
    }

    public Texture2D get_ImageTexture()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        // cmp x10, x9
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Action<AnotherVocalShopCell> get_OnPurchase()
    {
        return Result();
    }

    public void set_OnPurchase(Action<AnotherVocalShopCell> value)
    {
        TailCall(Unresolved);
    }

}
