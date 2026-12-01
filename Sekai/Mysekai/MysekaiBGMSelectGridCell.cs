// Sekai.Mysekai.MysekaiBGMSelectGridCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectGridCell
{
    public MysekaiBGMSelectGridCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void Setup(MysekaiBGMSelectGridCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.Setup);

    B6:
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public override void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListCellBase<__Il2CppFullySharedGenericType>.SetupEmpty);

    B4:
        UnresolvedCall();
    }

    protected override void SetupTitleText()
    {
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

}
