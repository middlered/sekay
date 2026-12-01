// Sekai.Mysekai.FloorView
namespace Sekai.Mysekai;

class FloorView
{
    public FloorView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeFloorAppearance(Texture2D texture, string assetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B4:
        return;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        Mysekai.FloorView.Setup(/* … */);
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B13:
        if (w8 == 0) goto B29;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B20:
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        Mysekai.FloorView.SetFloorMaterialParam(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.Texture2D.set_requestedMipmapLevel(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 == 0) goto B31;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B31:
        UnresolvedCall();
    }

    private void SetFloorMaterialParam(string assetBundleName, MaterialPropertyBlock materialPropertyBlock, Texture2D texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        _ = UnityEngine.Object.name;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        System.Text.RegularExpressions.GroupCollection.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Text.RegularExpressions.Capture.Value;
        System.Int32.TryParse(/* … */);
        if (w21 == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        if (x19 == 0) goto B14;

    B11:
        // cmp w8, #1
        // cmp w8, #2
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        return;

    B12:
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B14:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

}
