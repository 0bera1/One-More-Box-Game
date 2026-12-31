using Godot;

public partial class Main
{
    const int SlotCount=3;
    readonly CanvasLayer profiles=new(){Layer=9};
    readonly Button[] slotButtons=new Button[SlotCount];
    readonly Label slotHelp=new();
    Button profileButton;
    int activeSlot,selectedSlot;
    string SlotPath(int slot){
        if(uiTesting || testing && testSave==null)return null;
        string path=testing?testSave:"user://delivery.cfg";
        return slot==0?path:path[..^4]+"-"+(slot+1)+".cfg";
    }
    string IndexPath=>SlotPath(0)==null?null:SlotPath(0)+".profile";
    int ReadActive(){
        if(IndexPath==null || !FileAccess.FileExists(IndexPath))return 0;
        using var cfg=new ConfigFile();
        if(cfg.Load(IndexPath)!=Error.Ok)return 0;
        var value=cfg.GetValue("profiles","active",0);
        return value.VariantType==Variant.Type.Int && value.AsInt64() is >=0 and <SlotCount?value.AsInt32():0;
    }
    bool RememberSlot(int slot){
        if(IndexPath==null || IsPreview)return true;
        using var cfg=new ConfigFile();
        cfg.SetValue("profiles","active",slot);
        return cfg.Save(IndexPath+".tmp")==Error.Ok && DirAccess.RenameAbsolute(IndexPath+".tmp",IndexPath)==Error.Ok;
    }
    void BuildProfiles(){
        AddChild(profiles);
        profiles.Visible=false;
        var shade=new ColorRect{Color=new Color("081a2bdc")};
        profiles.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        profiles.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(760,0)};
        var style=new StyleBoxFlat{BgColor=new Color("102f42fc"),BorderWidthTop=6,BorderColor=amber};
        style.SetCornerRadiusAll(14);
        style.SetContentMarginAll(30);
        center.AddChild(panel);
        panel.AddThemeStyleboxOverride("panel",style);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",16);
        panel.AddChild(stack);
        var title=new Label{Modulate=amber};
        title.AddThemeFontSizeOverride("font_size",30);
        stack.AddChild(title);
        Localize(()=>title.Text=L("KARİYER SEÇ","CHOOSE CAREER"));
        for(int i=0;i<SlotCount;i++){
            int n=i;
            var b=slotButtons[i]=ActionButton(stack,"",Key.Enter);
            b.CustomMinimumSize=new Vector2(0,68);
            b.ButtonDown+=()=>selectedSlot=n;
        }
        stack.AddChild(slotHelp);
        slotHelp.Modulate=mint;
        var cancel=ActionButton(stack,"",Key.Escape);
        Localize(()=>cancel.Text=L("Geri","Return"));
    }
    string SlotSummary(int n,out bool available){
        available=true;
        if(n==activeSlot)return L($"Etkin     /     {cash} TL     /     {deliveries} teslimat",$"Active     /     {cash} TL     /     {deliveries} deliveries");
        string main=SlotPath(n);
        bool any=false;
        if(main!=null)foreach(var path in new[]{main,main+".tmp",main+".bak"}){
            if(!FileAccess.FileExists(path))continue;
            any=true;
            using var cfg=new ConfigFile();
            if(cfg.Load(path)!=Error.Ok)continue;
            if(cfg.GetValue("career","version",0).AsInt64()>SaveVersion){
                available=false;
                return L("Daha yeni sürüm gerekli","Newer game version required");
            }
            if(!ValidCareer(cfg))continue;
            int amount=cfg.GetValue("career","cash",0).AsInt32();
            int runs=cfg.GetValue("career","deliveries",0).AsInt32();
            int perfectRuns=cfg.GetValue("career","perfect",0).AsInt32();
            return L($"{amount} TL     /     {runs} teslimat     /     {perfectRuns} kusursuz",$"{amount} TL     /     {runs} deliveries     /     {perfectRuns} perfect")+
                (path==main?"":L("    •    Yedek","    •    Backup"));
        }
        available=!any;
        return any?L("Kayıt okunamadı","Unreadable save"):L("Yeni kariyer","New career");
    }
    void OpenProfiles(){
        selectedSlot=activeSlot;
        profiles.Visible=true;
        menu.Visible=false;
        for(int i=0;i<SlotCount;i++){
            var b=slotButtons[i];
            b.Text=$"0{i+1}     •     "+SlotSummary(i,out bool available);
            b.Disabled=!available;
        }
        RefreshSlots();
    }
    void RefreshSlots(){
        for(int i=0;i<SlotCount;i++){
            var style=(StyleBoxFlat)slotButtons[i].GetThemeStylebox("normal");
            style.BgColor=new Color(i==selectedSlot?"097566":"1d465e");
        }
        slotHelp.Text=saveFailed? L("Kayıt kapalı. Profil değiştirirsen kaydedilmemiş ilerleme kaybolur.","Saving disabled. Switching will lose unsaved progress."):
            usingPad?L("Yön tuşlarıyla seç ve A ile aç. B ile geri dön.","Select with the D-pad. Press A to open or B to return."):
            L("Her kariyer ayrı kaydedilir. Yön tuşlarıyla seç ve Enter ile aç.","Careers are saved separately. Use arrows to select and Enter to open.");
    }
    void SelectSlot(int slot){
        activeSlot=slot;
        daily=saveFailed=recovered=reinforced=brakes=dampers=onShift=rain=false;
        dailyDay=lastClaimed=dailyWins=0;
        archived=null;
        cash=deliveries=perfect=badges=boxesMoved=completedOrders=paintIndex=0;
        grossIncome=0;
        System.Array.Clear(bestMs);
        System.Array.Clear(ghosts);
        mission=Mission.Local;
        SelectJob(0);
        LoadCareer();
        UpdateTrim();
        enamel.AlbedoColor=new Color(Finishes[paintIndex].Color);
        UpdateLanguage();
        ApplyPreferences();
        Reset();
    }
    void ProfileKey(Key key){
        if(key is Key.Up or Key.Down or Key.Left or Key.Right){
            int dir=key is Key.Up or Key.Left?-1:1;
            do selectedSlot=(selectedSlot+SlotCount+dir)%SlotCount;while(slotButtons[selectedSlot].Disabled);
            RefreshSlots();
            return;
        }
        if(key==Key.Enter && selectedSlot!=activeSlot){
            SlotSummary(selectedSlot,out bool available);
            if(!available)return;
            if(!RememberSlot(selectedSlot)){
                slotHelp.Text=L("Profil seçimi kaydedilemedi.","Could not save profile selection.");
                return;
            }
            SelectSlot(selectedSlot);
            if(SavePath!=null && !FileAccess.FileExists(SavePath))SaveCareer();
        }else if(key!=Key.Escape && key!=Key.P && key!=Key.Enter)return;
        profiles.Visible=false;
        OpenMenu(true);
    }
}
