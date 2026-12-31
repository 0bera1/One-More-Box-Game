using Godot;

public partial class Main
{
    record Finish(string Name,string Color,int Needed);
    static readonly Finish[] Finishes={
        new("Bal sarısı","ffad26",0),new("Mercan","d83230",1),
        new("Okyanus","216faf",3),new("Nane","0b9970",6),
        new("Mor gece","6e46ae",10),new("Grafit","2a3441",15)
    };
    readonly Camera3D showcase=new(){Fov=49};
    readonly CanvasLayer garage=new(){Layer=6};
    readonly Label paintName=new(),unlockInfo=new();
    readonly StandardMaterial3D enamel=Paint("ffad26");
    Button garageButton,applyPaint;
    int paintIndex,trial;
    float angle;
    void BuildGarage(){
        BuildParts();
        AddChild(showcase);
        AddChild(garage);
        garage.Visible=false;
        var panel=new PanelContainer{AnchorLeft=.5f,AnchorRight=.5f,AnchorTop=1,AnchorBottom=1,
            OffsetLeft=-390,OffsetRight=390,OffsetTop=-174,OffsetBottom=-22};
        var skin=new StyleBoxFlat{BgColor=new Color("102f42f5")};
        skin.SetCornerRadiusAll(13);skin.SetContentMarginAll(15);
        panel.AddThemeStyleboxOverride("panel",skin);
        garage.AddChild(panel);
        var stack=new VBoxContainer();
        panel.AddChild(stack);
        stack.AddThemeConstantOverride("separation",8);
        stack.AddChild(paintName);
        stack.AddChild(unlockInfo);
        paintName.AddThemeFontSizeOverride("font_size",24);
        paintName.AddThemeColorOverride("font_color",amber);
        unlockInfo.AddThemeFontSizeOverride("font_size",17);
        var actions=new HBoxContainer();
        actions.AddThemeConstantOverride("separation",8);
        stack.AddChild(actions);
        garageTab=ActionButton(actions,"",Key.Tab);
        var previous=ActionButton(actions,"",Key.Left);
        Localize(()=>previous.Text=L("←   Önceki","←   Previous"));
        var next=ActionButton(actions,"",Key.Right);
        Localize(()=>next.Text=L("Sonraki   →","Next   →"));
        applyPaint=ActionButton(actions,"Uygula",Key.Enter);
        var cancel=ActionButton(actions,"",Key.Escape);
        Localize(()=>cancel.Text=L("Geri","Back"));
    }
    void EnterGarage(){
        previewLoad.Visible=false;
        workshop=confirmPart=false;
        part=reinforced?PartId.Brakes:PartId.Strap;
        trial=paintIndex;
        angle=2.45f;
        menu.Visible=false;
        garage.Visible=true;
        showcase.Current=true;
        PositionShowcase();
        RefreshPaint();
    }
    void PositionShowcase(){
        var target=truck.Position+V(0,.4f,0);
        showcase.Position=target+V(6.6f*Mathf.Sin(angle),3.3f,6.6f*Mathf.Cos(angle));
        showcase.LookAt(target,Vector3.Up);
    }
    public override void _Process(double delta){
        if(!garage.Visible)return;
        angle=2.45f+.44f*Mathf.Sin((float)(Time.GetTicksMsec()%20000)*Mathf.Tau/20000);
        PositionShowcase();
    }
    void RefreshPaint(){
        garageTab.Text=(usingPad?"Y":"Tab")+"   "+(workshop?L("Boyalar","Paint"):L("Atölye","Workshop"));
        if(workshop){
            enamel.AlbedoColor=new Color(Finishes[paintIndex].Color);
            ShowPart();
            return;
        }
        var paint=Finishes[trial];
        enamel.AlbedoColor=new Color(paint.Color);
        bool unlocked=perfect>=paint.Needed;
        paintName.Text=L($"GARAJ    /    {trial+1} • {Finishes.Length}     {paint.Name}",$"GARAGE    /    {trial+1} • {Finishes.Length}     {FinishNames[trial]}");
        unlockInfo.Text=unlocked?L($"{perfect} kusursuz teslimat     •     ",$"Perfect deliveries {perfect}     •     ")+(paintIndex==trial?L("Şu an seçili","Equipped"):L("Ücretsiz uygula","Free to apply")):
            L($"Kilidi açmak için {paint.Needed-perfect} kusursuz teslimat daha yap.",$"Perfect deliveries until unlock    {paint.Needed-perfect}");
        applyPaint.Disabled=!unlocked || saveFailed;
        applyPaint.Text=usingPad?L("A   Uygula","A   Apply"):L("Enter   Uygula","Enter   Apply");
    }
    void GarageKey(Key key){
        if(WorkshopKey(key))return;
        if(key==Key.Left || key==Key.Right){
            trial=(trial+Finishes.Length+(key==Key.Left?-1:1))%Finishes.Length;
            RefreshPaint();
            return;
        }
        if(key==Key.Enter){
            if(perfect<Finishes[trial].Needed || saveFailed)return;
            paintIndex=trial;
            SaveCareer();
        }else if(key!=Key.Escape && key!=Key.G)return;
        enamel.AlbedoColor=new Color(Finishes[paintIndex].Color);
        garage.Visible=false;
        menu.Visible=true;
        cam.Current=true;
        RefreshMenu();
    }
}
