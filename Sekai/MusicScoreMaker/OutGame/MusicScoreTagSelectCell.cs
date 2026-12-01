// Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectCell
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreTagSelectCell
{
    public MusicScoreTagSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UnresolvedCall();

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnCheckValueChanged(bool isOn)
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsCheckBox.SetEnableToggle);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup(MusicScoreTagSelectCellData data, Action<int, bool> onToggleChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B11;
        UIPartsCheckBox.set_CheckDefaultValue(/* … */);
        if (x0 == 0) goto B11;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Unresolved);

    B11:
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

}
