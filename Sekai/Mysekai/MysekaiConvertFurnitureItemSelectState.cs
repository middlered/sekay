// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectState
{
    public MysekaiConvertFurnitureItemSelectState(MysekaiConvertFurnitureItemSelectView itemSelectView, Action<int, IMysekaiConvertItemModel> onConvertStart)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void OnConvertStart(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnEnter()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState.SetupItemSelectView);
    }

    public void OnExit()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    public void Setup(int convertSlotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.Setup);

    B4:
        UnresolvedCall();
    }

    private void SetupItemSelectView()
    {
        if (x0 == 0) goto B6;
        Mysekai.MysekaiConvertFurnitureItemSelectView.Refresh(/* … */);
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B6:
        UnresolvedCall();
    }

}
