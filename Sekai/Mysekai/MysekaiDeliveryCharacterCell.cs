// Sekai.Mysekai.MysekaiDeliveryCharacterCell
namespace Sekai.Mysekai;

class MysekaiDeliveryCharacterCell
{
    public MysekaiDeliveryCharacterCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnabled(bool isEnabled)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void SetMaterialCount(int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B6:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        // cmp w19, #0
        if (ArmCondition.LE) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B20;
        goto B19;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B20;

    B19:
        CallIndirect(x9);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiDeliveryCharacterCell.ViewData viewData, int cellIndex, Action<int> onClick)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMaterialThumbnailName(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B8;
        UI.UITextureLoader.Load(/* … */);
        Mysekai.MysekaiDeliveryCharacterCell.SetMaterialCount(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public int get_MaterialId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
