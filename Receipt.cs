using Godot;

public partial class Main
{
    readonly CanvasLayer receipt=new(){Layer=8};
    readonly Label[] bill=new Label[9];
    Button again,choose;
    Transform3D departure;
    bool fastened,newBest;
    float loadingTime;
    void BuildReceipt(){
        AddChild(receipt);
        receipt.Visible=false;
        var shade=new ColorRect{Color=new Color("081a2ba8")};
        receipt.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        receipt.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(640,0)};
        center.AddChild(panel);
        var skin=new StyleBoxFlat{BgColor=new Color("102f42fa"),BorderWidthTop=5,BorderColor=amber};
        skin.SetCornerRadiusAll(16);
        skin.SetContentMarginAll(30);
        panel.AddThemeStyleboxOverride("panel",skin);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",11);
        panel.AddChild(stack);
        for(int i=0;i<bill.Length;i++){
            if(i==3 || i==6)stack.AddChild(new HSeparator());
            var line=bill[i]=new Label();
            line.AddThemeFontSizeOverride("font_size",i==0?32:i==6?26:18);
            line.AddThemeColorOverride("font_color",i==0?amber:i==6?mint:new Color("ebf5ff"));
            stack.AddChild(line);
        }
        var row=new HBoxContainer();
        row.AddThemeConstantOverride("separation",10);
        stack.AddChild(row);
        again=ActionButton(row,"",Key.R);
        choose=ActionButton(row,"",Key.Enter);
    }
    void RememberLoad(){
        departure=truck.GlobalTransform.AffineInverse()*box.GlobalTransform;
        fastened=tied;
        loadingTime=elapsed;
    }
    void RetryLoad(){
        if(!lost || done)return;
        ResetDrive();
        ResetMission();
        elapsed=loadingTime;
        locked=true;
        box.GlobalTransform=truck.GlobalTransform*departure;
        if(fastened)Tie(true);
        settled=1;
        player.Position=V(0,.03f,-2.8f);
        player.Velocity=Vector3.Zero;
        player.Rotation=Vector3.Zero;
        cam.Rotation=V(-.2f,0,0);
        resetTimer=0;
    }
    void ShowReceipt(){
        bill[0].Text=lost?"KOLİ DÜŞTÜ":condition==100?"KUSURSUZ TESLİMAT":condition==0?"YÜK KULLANILAMAZ":"HASARLI TESLİMAT";
        bill[1].Text=$"{Routes[(int)mission]}    /    {Count} × {Cargo.Name}    /    {LoadMass} kg";
        bill[2].Text=$"Yükleme {loadingTime:0.0} sn     •     Sürüş {driveTime:0.00} sn     •     Toplam {elapsed:0.0} sn";
        bill[3].Text=$"Sipariş bedeli     {GrossFee} TL";
        bill[4].Text=lost?$"Teslim edilemedi     −{GrossFee} TL":$"Hasar kesintisi     −{GrossFee-Payment()} TL     (%{condition} sağlam)";
        bill[5].Text=$"Görev primi     +{Bonus()} TL";
        bill[6].Text=$"Kazanç   +{Payment()+Bonus()} TL      /      Bakiye   {cash} TL";
        string reward="";
        if(done && condition==100){
            foreach(var paint in Finishes)
                if(paint.Needed==perfect)reward="   •   Yeni renk   "+paint.Name;
        }
        bill[7].Text=lost?"Yükleme noktasında kayışı kontrol edip yeniden dene.":
            (newBest?"Yeni sürüş rekoru!":$"{perfect} kusursuz teslimat")+reward;
        bill[8].Visible=saveFailed;
        bill[8].Text="İlerleme kaydedilemedi.";
        again.Visible=lost;
        again.Text=usingPad?"Y    Yükü geri getir":"R    Yükü geri getir";
        choose.Text=usingPad?"A    Görev seç":"Enter    Görev seç";
        if(testing)return;
        receipt.Visible=true;
        hud.Visible=false;
        Input.MouseMode=Input.MouseModeEnum.Visible;
    }
    void ReceiptKey(Key key){
        if(key==Key.R && lost){
            receipt.Visible=false;
            RetryLoad();
            ResumeGame();
        }else if(key==Key.Enter || key==Key.Escape){
            receipt.Visible=false;
            Reset();
            OpenMenu(true);
        }
    }
}
