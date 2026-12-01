// Sekai.Mysekai.EditTargetIcon
namespace Sekai.Mysekai;

class EditTargetIcon
{
    public EditTargetIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData fixtureData)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsItemThumbnail.set_Interactable);

    B5:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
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

    public void UpdatePlanningQuantity(int remainingQuantity)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.UIPartsFixtureThumbnail.UpdateQuantity);

    B5:
        UnresolvedCall();
    }

    public int get_FixtureId()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = Mysekai.UIPartsFixtureThumbnail.MasterFixture;
        if (x0 == 0) goto B6;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_TextureId()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.UIPartsFixtureThumbnail.get_TextureId);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
