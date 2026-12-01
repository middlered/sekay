// Sekai.GachaDisplayState
namespace Sekai;

class GachaDisplayState
{
    static GachaDisplayState()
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public GachaDisplayState(MasterCard masterCard, bool isNewCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UserGachaSpinObtainPrize>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public GachaDisplayState(UserGachaSpinObtainPrize obtainPrize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Click(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        if (w8 == 0) goto B11;
        // fcmp d8, d0
        if (ArmCondition.PL) goto B12;

    B6:
        if (x20 == 0) goto B14;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Playables.PlayableDirector.Evaluate);

    B11:
        UnresolvedCall();
        // fcmp d8, d0
        if (ArmCondition.MI) goto B6;

    B12:
        if (x20 == 0) goto B14;
        TailCall(Sekai.ScreenLayerGachaAnimation.NextState);

    B14:
        UnresolvedCall();
    }

    public void Execute(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        if (x19 == 0) goto B11;
        TailCall(Sekai.ScreenLayerGachaAnimation.NextState);

    B11:
        UnresolvedCall();
    }

    public void Exit(ScreenLayerGachaAnimation controller)
    {
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w9 == 0) goto B42;

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B40;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        AssetBundleNames.GetMemberGachaCardAssetBundleName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        AssetBundleNames.GetGachaVoiceBundleName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterLabelAssetBundlelName(/* … */);
        if (x20 == 0) goto B32;
        AssetManager.DisposeImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        AssetBundleNames.GetGachaVoiceBundleName(/* … */);
        if (x20 == 0) goto B32;
        SoundManager.UnloadSoundBundle(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B31;
        CallIndirect(x9);
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        goto B20;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Init(ScreenLayerGachaAnimation controller)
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // cmp w8, #3
        if (ArmCondition.GT) goto B64;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B70;
        // cmp w8, #3
        if (ArmCondition.NE) goto B56;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;
        goto B33;

    B64:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B78;
        // cmp w8, #5
        if (ArmCondition.NE) goto B56;
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x20 == 0) goto B60;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        GachaDisplayState.SetupVoice(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        goto B77;

    B70:
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B60;
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        AssetBundleNames.GetMemberGachaCardAssetBundleName(/* … */);
        if (x20 == 0) goto B60;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B60;
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        GachaDisplayState.SetupBackground(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:

    B77:
        goto B84;

    B78:
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;
        goto B45;

    B30:
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;

    B33:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        _ = MasterCard.IsOnlyAfterTraining;
        // cmp w0, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x21 == 0) goto B60;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        GachaDisplayState.SetupVoice(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        goto B83;

    B42:
        if (x20 == 0) goto B60;
        if (x0 == 0) goto B60;

    B45:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        _ = MasterCard.IsOnlyAfterTraining;
        // cmp w0, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetMemberStillName(/* … */);
        if (x21 == 0) goto B60;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        GachaDisplayState.SetupVoice(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:

    B83:

    B84:
        GachaDisplayState.SetupCharacter(/* … */);

    B56:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        return;

    B60:
        UnresolvedCall();
    }

    private void SetupBackground(GameObject cardEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x19 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        if (x20 == 0) goto B13;
        AssetBundleNames.GetUnitBackgroundFileName(/* … */);
        if (x21 == 0) goto B13;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x19 == 0) goto B13;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupCharacter(GameObject cardEffect, Sprite sprite, string[] cardObjNames, string[] charaColorObjNames)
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
        if (x22 == 0) goto B59;
        if (x20 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B7;

    B6:
        // cmp x28, x8
        if (ArmCondition.GE) goto B16;

    B7:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B60:
        if (x25 == 0) goto B59;
        _ = UnityEngine.SpriteRenderer.size;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        UnityEngine.SpriteRenderer.set_size(/* … */);
        goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B60;

    B14:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.SpriteMask.set_sprite(/* … */);
        goto B6;

    B16:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x22 == 0) goto B59;
        TMPro.TMP_Text.set_font(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B59;
        CallIndirect(x9);
        if (x21 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B30;

    B28:
        UnityEngine.SpriteRenderer.set_color(/* … */);

    B61:
        // cmp x23, x8
        if (ArmCondition.GE) goto B46;

    B30:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        goto B36;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;

    B36:
        if (x22 == 0) goto B59;
        _ = UnityEngine.SpriteRenderer.color;
        if (x8 == 0) goto B59;
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        ColorUtility.GetCharacterColor(/* … */);
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B28;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B59;
        UnityEngine.Material.SetColor(/* … */);
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B59;
        UnityEngine.Material.SetColor(/* … */);
        goto B61;

    B46:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        AssetBundleNames.GetCharacterLabelAssetBundlelName(/* … */);
        if (x8 == 0) goto B59;
        AssetBundleNames.GetCharacterHorizontalLabelFileName(/* … */);
        if (x22 == 0) goto B59;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B59;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B59;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnityEngine.Renderer.set_enabled(/* … */);
        return;

    B58:
        // cmp w8, #1

    B59:
        UnresolvedCall();
    }

    private void SetupVoice(GameObject cardEffect)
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
        if (x20 == 0) goto B22;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B22;
        UnityEngine.Transform.Find(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x20 == 0) goto B22;
        TMPro.TMP_Text.set_font(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        TMPro.TMP_Text.set_fontMaterial(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        CallIndirect(x9);
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetGachaVoiceBundleName(/* … */);
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.LoadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.PlayVoice(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public bool get_IsEnableSkip()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #2
        if (ArmCondition.HS) goto B3;
        return Result();

    B3:
        // cmp w8, #3
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
