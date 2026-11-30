// Sekai.CrystalShop.ColorfulPass.ColorfulPassCellDetailContentView
namespace Sekai.CrystalShop.ColorfulPass;

class ColorfulPassCellDetailContentView
{
    public ColorfulPassCellDetailContentView()
    {
        TailCall(Sekai.ColorfulPassCellContentBase..ctor);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override UniTask SetupAsync(IColorfulPassCellContent content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

}
