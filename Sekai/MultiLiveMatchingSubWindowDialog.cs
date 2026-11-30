// Sekai.MultiLiveMatchingSubWindowDialog
namespace Sekai;

class MultiLiveMatchingSubWindowDialog
{
    public MultiLiveMatchingSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public static MultiLiveMatchingSubWindowDialog Create(Action onClose, DisplayLayerType layerType = (DisplayLayerType)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Setup(string matchingLogic, Action onCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DeckUtility.GetMainDeckTotalPower(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        goto B12;

    B9:
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
