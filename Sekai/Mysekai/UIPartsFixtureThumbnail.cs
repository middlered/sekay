// Sekai.Mysekai.UIPartsFixtureThumbnail
namespace Sekai.Mysekai;

class UIPartsFixtureThumbnail
{
    public UIPartsFixtureThumbnail()
    {
        TailCall(Sekai.UIPartsItemThumbnail..ctor);
    }

    public void RegisterOnLongPress(Action onLongPress)
    {
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void SetCanvasSubIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        CardUtility.GetMasterCard(/* … */);
        if (x21 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B23;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x20 == 0) goto B23;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B23;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public void SetInnerTextColor(Color color)
    {
        TailCall(Sekai.UIPartsItemThumbnail.SetInnerColor);
    }

    public void Setup(UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, Action onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);

    B9:
        UnresolvedCall();
        if (x23 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x27 == 0) goto B13;
        if (x25 != 0) goto B26;
        goto B25;

    B13:
        if (x25 == 0) goto B25;

    B26:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        goto B17;

    B16:

    B17:
        UIPartsItemThumbnail.SetupMysekaiFixture(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x27 == 0) goto B24;
        // cmp w8, #7
        if (ArmCondition.NE) goto B24;
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        Mysekai.UIPartsFixtureThumbnail.SetCanvasSubIcon(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void Setup(UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, SeType seType = (SeType)5)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        goto B8;

    B7:

    B8:
        UIPartsItemThumbnail.SetupMysekaiFixture(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateQuantity(int newQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        // cmp w19, #1
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.UIPartsThumbnail.SetQuantityWithColor);

    B15:
        return;
    }

    public Nullable<int> get_CardId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Nullable<bool> get_IsSpecialTraining()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterMysekaiFixture get_MasterFixture()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_TextureId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
