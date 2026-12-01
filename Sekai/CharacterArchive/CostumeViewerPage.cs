// Sekai.CharacterArchive.CostumeViewerPage
namespace Sekai.CharacterArchive;

class CostumeViewerPage
{
    public CostumeViewerPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeColor(CharacterArchiveCostumeColorCell.ViewData viewData)
    {
        if (x1 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHead);

    B6:
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeBody);

    B12:
        if (x0 == 0) goto B11;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHair);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void Initialize()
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
        if (x0 == 0) goto B14;
        UIParts3DViewerBase.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x9 == 0) goto B14;
        if (x9 == 0) goto B9;
        // cmp w13, w12
        if (ArmCondition.HS) goto B11;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B12;
        goto B14;

    B11:
        // cmp x11, x10
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;

    B12:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void OnChangeModel(CharacterModelRenderStudio studio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.CharacterModelRenderStudio.PlayMotion);

    B7:
        UnresolvedCall();
    }

    public void Refresh(CharacterArchiveCostumeCell.ViewData viewData, int characterId, bool updateModel = true)
    {
        CharacterArchive.CostumeViewerPage.Initialize(/* … */);
        if (x20 == 0) goto B12;
        if (w21 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHead);

    B7:
        return;

    B8:
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeBody);

    B13:
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        TailCall(Sekai.CharacterArchive.CostumeViewerPage.SetCostumeHair);

    B12:
        UnresolvedCall();
    }

    public UniTask ReleaseCostumeViewer()
    {
        // Async MoveNext: 940 bytes, 56 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetCostume(int hairId, int headId, int bodyId)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B5:
        UnresolvedCall();
    }

    public void SetCostumeBody(int bodyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        if (x0 == 0) goto B8;
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void SetCostumeHair(int hairId)
    {
        // Generated implementations: 3, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w9 == 0) goto B44;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B10;
        goto B47;

    B44:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B47;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterCostume3dModelDefaultHairs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B13:
        if (w8 == 0) goto B52;
        if (x1 == 0) goto B53;

    B46:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B21;

    B47:
        if (w9 != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.AnyMasterCostume3dModelAvailablePatterns(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (w9 == 0) goto B58;
        CostumeUtility.GetAvailableHeadCostume3D(/* … */);
        if (x0 == 0) goto B40;

    B36:

    B37:
        if (x0 == 0) goto B41;

    B38:
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B52:
        UnresolvedCall();
        if (x1 != 0) goto B46;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B47;

    B21:
        if (w8 == 0) goto B60;
        if (x1 != 0) goto B64;
        goto B61;

    B58:
        UnresolvedCall();
        CostumeUtility.GetAvailableHeadCostume3D(/* … */);
        if (x0 != 0) goto B36;

    B40:
        if (x0 != 0) goto B38;
        goto B41;

    B60:
        UnresolvedCall();
        if (x1 != 0) goto B64;

    B61:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B41;
        if (w9 != 0) goto B49;
        goto B48;

    B41:
        UnresolvedCall();
    }

    public void SetCostumeHead(int headId)
    {
        // Generated implementations: 3, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w9 == 0) goto B37;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B10;
        goto B40;

    B37:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B40;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCostume3dModelDefaultHairs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B13:
        if (w8 == 0) goto B43;
        if (x1 == 0) goto B17;

    B39:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B21;

    B40:
        if (w9 != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        CostumeUtility.GetDefaultCostumeId(/* … */);
        CostumeUtility.GetDefaultCostumeId(/* … */);
        if (x0 == 0) goto B31;
        UIParts3DCharacterViewer.SetupCurrentEquipCostume(/* … */);
        return;

    B43:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B17:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B40;

    B21:
        if (w8 == 0) goto B46;
        if (x1 != 0) goto B48;
        goto B25;

    B46:
        UnresolvedCall();
        if (x1 != 0) goto B48;

    B25:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        if (w9 != 0) goto B42;
        goto B41;

    B31:
        UnresolvedCall();
    }

    public override void SetPageActions()
    {
        return;
    }

    public override void SetPageInputs()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        if (x9 == 0) goto B5;
        // cmp w13, w12
        if (ArmCondition.HS) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 != 0) goto B8;
        goto B10;

    B7:
        // cmp x11, x10
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;

    B8:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    public bool get_IsError()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIParts3DViewerBase.get_IsError);

    B5:
        UnresolvedCall();
    }

    public bool get_IsShow()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIParts3DViewerBase.get_IsShow);

    B5:
        UnresolvedCall();
    }

}
