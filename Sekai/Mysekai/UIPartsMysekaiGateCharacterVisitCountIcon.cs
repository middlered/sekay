// Sekai.Mysekai.UIPartsMysekaiGateCharacterVisitCountIcon
namespace Sekai.Mysekai;

class UIPartsMysekaiGateCharacterVisitCountIcon
{
    public UIPartsMysekaiGateCharacterVisitCountIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        UI.UITextureLoader.HideTargetGraphic(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B3:
        UnresolvedCall();
    }

    public void Setup(int characterVisitCount)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UI.UITextureLoader.LoadSync(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

}
