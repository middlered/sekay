// Sekai.GachaMemberRateCell
namespace Sekai;

class GachaMemberRateCell
{
    public GachaMemberRateCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLineActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(List<string> extraIconNames, string prefix, string characterName, CardAttributeType attributeType, int weight, int weightSum, float rarityRate, SpriteAtlas atlas, bool isObtained)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Convert.ToDouble(/* … */);
        System.Convert.ToDouble(/* … */);
        System.Convert.ToDouble(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Round(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B17;
        if (x24 == 0) goto B17;
        UnityEngine.UI.Image.set_sprite(/* … */);
        GachaMemberRateCell.SetupOmakeIcon(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(float rate)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Round(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(string itemName, float rate)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Round(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupOmakeIcon(List<string> extraText, SpriteAtlas atlas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x19 == 0) goto B46;
        // cmp w22, #1
        if (ArmCondition.LT) goto B38;
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x25 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w22, #1
        if (ArmCondition.EQ) goto B38;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x25 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w22, #2
        if (ArmCondition.EQ) goto B38;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x20 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B61:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupWithDashRate(List<string> extraIconNames, string prefix, string characterName, CardAttributeType attributeType, SpriteAtlas atlas)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B19;
        if (x24 == 0) goto B19;
        UnityEngine.UI.Image.set_sprite(/* … */);
        GachaMemberRateCell.SetupOmakeIcon(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B12:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
