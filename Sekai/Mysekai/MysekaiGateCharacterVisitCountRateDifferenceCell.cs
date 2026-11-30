// Sekai.Mysekai.MysekaiGateCharacterVisitCountRateDifferenceCell
namespace Sekai.Mysekai;

class MysekaiGateCharacterVisitCountRateDifferenceCell
{
    public MysekaiGateCharacterVisitCountRateDifferenceCell()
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

    public void Setup(float beforeCharacterVisitCountRate, float afterCharacterVisitCountRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Mysekai.UIPartsMysekaiGateCharacterVisitCountIcon.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s9, s4
        // fcmp s8, s4
        ColorUtility.GetChangedValueTextColor(/* … */);
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public int get_CharacterVisitCount()
    {
        return Result();
    }

}
