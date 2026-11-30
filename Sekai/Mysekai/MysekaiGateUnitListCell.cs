// Sekai.Mysekai.MysekaiGateUnitListCell
namespace Sekai.Mysekai;

class MysekaiGateUnitListCell
{
    public MysekaiGateUnitListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int index, MysekaiGateUnitListCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnitLogoLoader.Load(/* … */);
        if (x0 == 0) goto B9;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

}
