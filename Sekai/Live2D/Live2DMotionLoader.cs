// Sekai.Live2D.Live2DMotionLoader
namespace Sekai.Live2D;

class Live2DMotionLoader
{
    public Live2DMotionLoader(string keyCode)
    {
        TailCall(Sekai.Live2D.Live2DLoaderBase..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Unresolved);

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B28;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B10:
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.LT) goto B17;

    B14:
        if (x8 == 0) goto B29;
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;
        if (x8 == 0) goto B29;

    B17:
        if (x20 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;

    B20:
        if (x8 == 0) goto B29;
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B20;
        if (x8 == 0) goto B29;

    B23:
        if (x20 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B26:
        if (x8 == 0) goto B29;
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B26;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void LoadAssetBundle(string assetBundleName)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B15;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B18:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B14;

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B45;

    B24:
        UnresolvedCall();
        goto B45;

    B25:
        UnresolvedCall();
        goto B45;

    B26:
        UnresolvedCall();
        goto B45;

    B27:
        UnresolvedCall();
        goto B45;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        goto B45;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        goto B45;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        TailCall(CP.LogUtility.LogException);

    B44:
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadAssetBundleAsync(string assetBundleName)
    {
        // Generated implementations: 6, 1764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadAssetBundleSimple(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B8:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        goto B26;

    B13:
        UnresolvedCall();
        goto B26;

    B14:
        UnresolvedCall();
        goto B26;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadAssetBundleSimpleAsync(string assetBundleName)
    {
        // Generated implementations: 6, 656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Live2D.Live2DMotionLoader.<LoadAssetBundleSimpleAsync>d__18>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void LoadResource(string resourcePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B8:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B26;

    B14:
        UnresolvedCall();
        goto B26;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsync(string resourcePath)
    {
        // Generated implementations: 6, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Live2D.Live2DMotionLoader.<LoadResourceAsync>d__14>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public Live2DBuildMotion[] get_Arms()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Live2DBuildMotionData get_BuildData()
    {
        return Result();
    }

    public Live2DBuildMotion[] get_Facials()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Live2DBuildMotion[] get_Motions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Live2DBuildMotion[] get_Poses()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void set_BuildData(Live2DBuildMotionData value)
    {
        TailCall(Unresolved);
    }

}
