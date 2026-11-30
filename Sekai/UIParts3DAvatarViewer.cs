// Sekai.UIParts3DAvatarViewer
namespace Sekai;

class UIParts3DAvatarViewer
{
    public UIParts3DAvatarViewer()
    {
        TailCall(Sekai.UIParts3DViewerBase..ctor);
    }

    public void ChangeAccessory(MasterAvatarAccessory accessory)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B4;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B8;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B5:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ChangeConstume(MasterAvatarCostume costume)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B4;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B8;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B5:
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ChangeCoordinate(MasterAvatarCoordinate coordinate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B12;

    B6:
        goto B10;

    B7:
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B12;

    B10:
        UnresolvedCall();
        UIParts3DAvatarViewer.CheckLoading(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void ChangePenlight(MasterPenlight penlight)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B6:
        UnresolvedCall();
    }

    public void ChangeSkinColor(MasterAvatarSkinColor skinColor)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
        TailCall(Sekai.UIParts3DAvatarViewer.CheckLoading);

    B6:
        UnresolvedCall();
    }

    private void CheckLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #2
        if (ArmCondition.LO) goto B8;
        // cmp w8, #2
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        goto B9;

    B8:
        UIParts3DViewerBase.StartDownload(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B11:
        UnresolvedCall();
    }

    public override IEnumerator Destroy()
    {
        // Generated implementations: 6, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override List<string> GetDownloadBundles()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarData.GetAssetBundleNames);

    B2:
        UnresolvedCall();
    }

    protected override bool InitializeStudio()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B4:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B6:
        if (w8 == 0) goto B26;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B23;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B13:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;

    B15:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B17:
        if (w8 == 0) goto B33;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B29:
        if (x0 == 0) goto B35;
        ModelRenderStudioBase.Initialize(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B35:
        UnresolvedCall();
    }

    private void OnChangeModelFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        UIParts3DViewerBase.StartDownload(/* … */);
        return;

    B6:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B12:
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
        // cmp x10, x9

    B16:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    protected override void OnFailureDownload(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        UIParts3DViewerBase.StartDownload(/* … */);
        return;

    B6:
        TailCall(Sekai.UIParts3DViewerBase.StartDownload);

    B7:
        UnresolvedCall();
    }

    protected override void OnSuccessDownload(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        UIParts3DViewerBase.StartDownload(/* … */);

    B6:
        return;

    B7:
        if (w9 == 0) goto B16;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        TailCall(Sekai.AudienceRenderStudio.ChangeModel);

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x20 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        AudienceRenderStudio.CreateModel(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public void PlayIdle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.AudienceRenderStudio.PlayIdle);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void PlayMotion(MasterAvatarMotion motion, float fadeTime = 0, PlayableAnimatorLoopType loopType = (PlayableAnimatorLoopType)0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.AudienceRenderStudio.PlayMotion);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetAvatarModelLayer(int layer)
    {
        return;
    }

    private void SetupCurrentAvatar(AvatarData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Avatar.AvatarData.CheckSameData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.EQ) goto B9;

    B8:
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;

    B9:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        return;

    B12:
        TailCall(Sekai.UIParts3DViewerBase.StartDownload);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void SetupCurrentAvatar(UserAvatar userAvatar, int penlightId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        TailCall(Sekai.UIParts3DAvatarViewer.SetupCurrentAvatar);
    }

    public void SetupCurrentAvatar(int avatarCostumeId, int avatarAccessoryId, int avatarSkinColorId, int avatarCoordinateId, int penlightId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        TailCall(Sekai.UIParts3DAvatarViewer.SetupCurrentAvatar);
    }

    // Generated implementations without a unique parent method: 1.
}
