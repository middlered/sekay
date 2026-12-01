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
        if (x0 == 0) goto B3;
        Mysekai.MysekaiConvertFurnitureItemSelectView.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void OnConvertStart(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void OnEnter()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiConvertFurnitureItemSelectView.Refresh(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.Show);

    B4:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.Hide);

    B10:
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
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.Show);

    B6:
        UnresolvedCall();
    }

}
