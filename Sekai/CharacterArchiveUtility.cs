// Sekai.CharacterArchiveUtility
namespace Sekai;

class CharacterArchiveUtility
{
    static CharacterArchiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public CharacterArchiveUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static void CopyPropertyBookViewMaterial(Material mat, Material copiedMat)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B6:
        UnityEngine.Material.GetMatrix(/* … */);
        if (x19 == 0) goto B8;
        UnityEngine.Material.SetMatrix(/* … */);
        UnityEngine.Material.GetMatrix(/* … */);
        UnityEngine.Material.SetMatrix(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static void SetBookViewMaterial(Material mat, Matrix4x4 matrix, float tilt)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Material.SetMatrix(/* … */);
        _ = UnityEngine.Matrix4x4.inverse;
        UnityEngine.Material.SetMatrix(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
