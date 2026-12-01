// Sekai.TutorialUnitSelectVirtualSingers
namespace Sekai;

class TutorialUnitSelectVirtualSingers
{
    static TutorialUnitSelectVirtualSingers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public TutorialUnitSelectVirtualSingers()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void PlayStartAnimation()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B15;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.UI.Graphic.rectTransform;
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        return;

    B10:
        UnresolvedCall();
        goto B35;

    B11:
        UnresolvedCall();
        goto B35;

    B12:
        UnresolvedCall();
        goto B35;

    B13:
        UnresolvedCall();
        goto B35;

    B14:
        UnresolvedCall();
        goto B35;

    B15:
        UnresolvedCall();
        goto B35;

    B16:
        UnresolvedCall();
        goto B35;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(CP.LogUtility.LogException);

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetIconBaseImage()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B16;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(UnitType unitType)
    {
        // Generated implementations: 1, 40 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 == 0) goto B6;
        if (x23 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        // cmp w21, #3
        if (ArmCondition.LE) goto B178;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B35;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B46;
        // cmp w21, #6
        if (ArmCondition.NE) goto B68;
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B94;
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 == 0) goto B74;
        if (x0 == 0) goto B74;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B68;

    B178:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B57;
        // cmp w21, #3
        if (ArmCondition.NE) goto B68;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B96;
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B76;
        if (x0 == 0) goto B76;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B101;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B81;
        if (x0 == 0) goto B81;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B106;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B68;

    B35:
        if (x0 == 0) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B92;
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B72;
        if (x0 == 0) goto B72;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B78;
        if (x0 == 0) goto B78;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B86;
        if (x0 == 0) goto B86;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B68;

    B46:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B93;
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B73;
        if (x0 == 0) goto B73;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B98;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B79;
        if (x0 == 0) goto B79;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B104;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B68;

    B57:
        if (x0 == 0) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B95;
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 == 0) goto B80;
        if (x0 == 0) goto B80;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);

    B68:
        TutorialUnitSelectVirtualSingers.SetIconBaseImage(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();
        goto B163;

    B71:
        UnresolvedCall();
        goto B163;

    B72:
        UnresolvedCall();
        goto B163;

    B73:
        UnresolvedCall();
        goto B163;

    B74:
        UnresolvedCall();
        goto B163;

    B75:
        UnresolvedCall();
        goto B163;

    B76:
        UnresolvedCall();
        goto B163;

    B77:
        UnresolvedCall();
        goto B163;

    B78:
        UnresolvedCall();
        goto B163;

    B79:
        UnresolvedCall();
        goto B163;

    B80:
        UnresolvedCall();
        goto B163;

    B81:
        UnresolvedCall();
        goto B163;

    B82:
        UnresolvedCall();
        goto B163;

    B83:
        UnresolvedCall();
        goto B163;

    B84:
        UnresolvedCall();
        goto B163;

    B85:
        UnresolvedCall();
        goto B163;

    B86:
        UnresolvedCall();
        goto B163;

    B87:
        UnresolvedCall();
        goto B163;

    B88:
        UnresolvedCall();
        goto B163;

    B89:
        UnresolvedCall();
        goto B163;

    B90:
        UnresolvedCall();
        goto B163;

    B91:
        UnresolvedCall();
        goto B163;

    B92:
        UnresolvedCall();
        goto B163;

    B93:
        UnresolvedCall();
        goto B163;

    B94:
        UnresolvedCall();
        goto B163;

    B95:
        UnresolvedCall();
        goto B163;

    B96:
        UnresolvedCall();
        goto B163;

    B97:
        UnresolvedCall();
        goto B163;

    B98:
        UnresolvedCall();
        goto B163;

    B99:
        UnresolvedCall();
        goto B163;

    B100:
        UnresolvedCall();
        goto B163;

    B101:
        UnresolvedCall();
        goto B163;

    B102:
        UnresolvedCall();
        goto B163;

    B103:
        UnresolvedCall();
        goto B163;

    B104:
        UnresolvedCall();
        goto B163;

    B105:
        UnresolvedCall();
        goto B163;

    B106:
        UnresolvedCall();
        goto B163;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;
        goto B157;

    B157:
        // cmp w1, #1
        if (ArmCondition.NE) goto B164;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B161;
        UnresolvedCall();

    B161:
        CP.LogUtility.LogException(/* … */);
        goto B69;

    B162:
        UnresolvedCall();
        UnresolvedCall();

    B163:
        UnresolvedCall();

    B164:
        UnresolvedCall();
        UnresolvedCall();
    }

}
