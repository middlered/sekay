// Sekai.UIPartsDeformationCharacterIcon
namespace Sekai;

class UIPartsDeformationCharacterIcon
{
    public UIPartsDeformationCharacterIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.UIPartsDeformationCharacterIcon.UpdateIcon);
    }

    public void Empty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B4:
        UnresolvedCall();
    }

    private void UpdateIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetCharacterResourceName(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B13;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B13;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public void set_CharacterId(int value)
    {
        TailCall(Sekai.UIPartsDeformationCharacterIcon.UpdateIcon);
    }

}
