// Sekai.CellPhoneLoader
namespace Sekai;

class CellPhoneLoader
{
    public CellPhoneLoader()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B17:
        if (w9 == 0) goto B20;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B9:
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B16;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w9 != 0) goto B18;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B13:
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B16;
        UnityEngine.UI.Image.set_sprite(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

}
