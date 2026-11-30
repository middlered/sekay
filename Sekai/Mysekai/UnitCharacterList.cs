// Sekai.Mysekai.UnitCharacterList
namespace Sekai.Mysekai;

class UnitCharacterList
{
    public UnitCharacterList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        return;
    }

    public void Setup(UnitType unitType, int charaCount)
    {
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B14;
        UnitLogoLoader.Load(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B14;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B14;
        UnityEngine.UI.GridLayoutGroup.set_cellSize(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.UI.GridLayoutGroup.set_spacing);

    B11:
        if (x0 == 0) goto B14;
        UnityEngine.UI.GridLayoutGroup.set_cellSize(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.UI.GridLayoutGroup.set_spacing);

    B14:
        UnresolvedCall();
    }

}
