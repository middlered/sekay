// Sekai.Mysekai.DebugFixtureCell
namespace Sekai.Mysekai;

class DebugFixtureCell
{
    public DebugFixtureCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x19 == 0) goto B4;
        _ = UnityEngine.GameObject.activeSelf;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMysekaiFixture fixture, Action<string> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B15;
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        System.String.Contains(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B20;
        if (w10 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetMysekaiGateThumbnailName(/* … */);
        goto B12;

    B20:
        if (w10 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);

    B12:
        if (x0 == 0) goto B15;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void Setup(string fixtureName, Action<string> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        System.String.Contains(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiGateThumbnailName(/* … */);
        goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);

    B11:
        if (x0 == 0) goto B14;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    public string get_FixtureName()
    {
        return Result();
    }

}
