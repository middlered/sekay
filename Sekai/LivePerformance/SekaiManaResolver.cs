// Sekai.LivePerformance.SekaiManaResolver
namespace Sekai.LivePerformance;

class SekaiManaResolver
{
    public SekaiManaResolver(Func<string, MovieType, string> getFilePathFunc, Transform stageParent, GameObject[] decorations, ManaMeshInfoContainer infoContainer, bool isArchive = false)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void AllReleaseMovieMaterials()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        LivePerformance.SekaiManaResolver.ReleaseMaterial(/* … */);
        goto B6;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ManaMeshInfo CreateMeshInfo(SekaiManaClip.TargetMeshData.MeshType meshType, int decorationIndex, string path, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #1
        if (ArmCondition.EQ) goto B7;
        if (w23 != 0) goto B40;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:

    B33:
        System.String.Concat(/* … */);
        if (x0 != 0) goto B45;
        goto B44;

    B7:
        if ((w22 & (1UL << 31)) != 0) goto B20;
        if (x8 == 0) goto B44;
        // cmp w9, w22
        if (ArmCondition.LE) goto B20;
        if (x22 == 0) goto B44;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        LivePerformance.SekaiManaResolver.GetCurrentActiveDecorationIndex(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B33;

    B40:
        if (x0 == 0) goto B44;

    B45:
        LivePerformance.ManaMeshInfoContainer.GetMeshInfo(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B30;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B44:
        UnresolvedCall();
    }

    public ManaMeshInfo CreateMeshInfo(string targetName, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Debug.LogWarning(/* … */);
        goto B27;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B9:
        if (x20 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B15;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        return Result();

    B15:
        UnresolvedCall();
    }

    public List<ManaMeshInfo> CreateMeshInfos(SekaiManaClip.TargetMeshData[] targetMeshData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B29:
        return Result();

    B30:
        if (x28 == 0) goto B27;
        // cmp w8, #1
        if (x22 == 0) goto B17;
        if (ArmCondition.LT) goto B29;
        goto B35;

    B33:

    B34:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B35:
        if (x26 == 0) goto B27;
        if (x27 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.LT) goto B34;
        goto B15;

    B38:
        // cmp x28, x8
        if (ArmCondition.GE) goto B33;

    B15:
        LivePerformance.SekaiManaResolver.CreateMeshInfo(/* … */);
        if (x0 == 0) goto B38;
        UnresolvedCall();
        goto B38;

    B17:
        if (ArmCondition.LT) goto B29;
        goto B21;

    B8:

    B39:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B21:
        if (x25 == 0) goto B27;
        if (x26 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.LT) goto B39;

    B24:
        LivePerformance.SekaiManaResolver.CreateMeshInfo(/* … */);
        if (x0 != 0) goto B27;
        // cmp x19, x8
        if (ArmCondition.LT) goto B24;
        goto B8;

    B27:
        UnresolvedCall();
    }

    private int GetCurrentActiveDecorationIndex(Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B14;
        goto B6;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B14;

    B6:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B15;
        System.String.StartsWith(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.String.Substring(/* … */);
        TailCall(System.Int32.Parse);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public string GetFilePath(string budnelName, MovieType movieType)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        return Result();

    B5:
        return Result();
    }

    public Transform GetStageParent()
    {
        return Result();
    }

    private void ReleaseMaterial(ManaMeshInfo manaMeshInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Renderer.set_material);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void ReleaseMovieMaterial(List<ManaMeshInfo> targetMeshInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LivePerformance.SekaiManaResolver.ReleaseMaterial(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B6:
        return;
    }

    private void SetupMaterial(ManaMeshInfo manaMeshInfo, Material movieMaterial)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Renderer.set_material);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetupMovieMaterial(List<ManaMeshInfo> targetMeshInfos, CriManaMovieMaterial movieMaterial)
    {
        if (x2 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LivePerformance.SekaiManaResolver.SetupMaterial(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupMovieMaterial(List<ManaMeshInfo> targetMeshInfos, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LivePerformance.SekaiManaResolver.SetupMaterial(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B6:
        return;
    }

}
