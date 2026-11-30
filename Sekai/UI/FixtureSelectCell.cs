// Sekai.UI.FixtureSelectCell
namespace Sekai.UI;

class FixtureSelectCell
{
    public FixtureSelectCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnDestroy()
    {
        UI.FixtureSelectCell.RemoveAllEventDispatcher(/* … */);
        TailCall(Unresolved);
    }

    public void RemoveAllAndSetupEventDispatcher(MysekaiEventAction action)
    {
        UI.FixtureSelectCell.RemoveAllEventDispatcher(/* … */);
        TailCall(Sekai.UI.FixtureSelectCell.SetupEventDispatcher);
    }

    public void RemoveAllEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.EventDispatcher.Remove(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetSelected(int fixtureId, int textureId)
    {
        if (x0 == 0) goto B8;
        _ = Mysekai.UIPartsFixtureThumbnail.MasterFixture;
        if (x0 == 0) goto B8;
        // cmp w8, w22
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B8;
        _ = Mysekai.UIPartsFixtureThumbnail.TextureId;
        // cmp w0, w20
        goto B6;

    B5:

    B6:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void Setup(int index, UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, Action onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x19 == 0) goto B22;
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;
        if (x0 == 0) goto B22;
        UIPartsThumbnail.set_Enabled(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B22;
        goto B15;

    B10:
        if (x0 == 0) goto B22;
        UIPartsThumbnail.set_Enabled(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B22;

    B15:
        Mysekai.UIPartsFixtureThumbnail.SetInnerTextColor(/* … */);
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B21;
        goto B22;

    B19:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;

    B21:
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    public void SetupEventDispatcher(MysekaiEventAction action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.EventDispatcher.Register(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupHideInerText(UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData, Action onClick, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.set_Enabled(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B10;
        goto B11;

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;

    B10:
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public int get_FixtureId()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.UIPartsFixtureThumbnail.MasterFixture;
        if (x0 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public int get_Index()
    {
        return Result();
    }

    public Action get_OnClick()
    {
        return Result();
    }

    public List<MysekaiEventAction> get_eventDispatcherActions()
    {
        return Result();
    }

    private void set_Index(int value)
    {
        return;
    }

    private void set_OnClick(Action value)
    {
        TailCall(Unresolved);
    }

}
