// Sekai.Mysekai.MysekaiGateCharacterVisitCountRateCell
namespace Sekai.Mysekai;

class MysekaiGateCharacterVisitCountRateCell
{
    public MysekaiGateCharacterVisitCountRateCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.UITextureLoader.HideTargetGraphic(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B4:
        UnresolvedCall();
    }

    public void Setup(float characterVisitCountRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        Mysekai.UIPartsMysekaiGateCharacterVisitCountIcon.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.UIPartsMysekaiGateCharacterVisitCountIcon.Setup(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public int get_CharacterVisitCount()
    {
        return Result();
    }

}
