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
    int TotalEarned=>Payment()+Bonus()+shiftPay+RainPay+dailyPay+ColdPay;
    void ShowReceipt(){
        bill[0].Text=lost?L("KOLİ DÜŞTÜ","CARGO LOST"):condition==100?L("KUSURSUZ TESLİMAT","PERFECT DELIVERY"):condition==0?L("YÜK KULLANILAMAZ","CARGO RUINED"):L("HASARLI TESLİMAT","DAMAGED DELIVERY");
        bill[1].Text=$"{RouteName}    /    {Manifest()}    /    {LoadMass} kg";
        bill[2].Text=L($"Yükleme {loadingTime:0.0} sn     •     Sürüş {driveTime:0.00} sn     •     Toplam {elapsed:0.0} sn",$"Loading {loadingTime:0.0} s     •     Driving {driveTime:0.00} s     •     Total {elapsed:0.0} s");
        if(done && previousBest>0 && showPace){
            float delta=(Mathf.RoundToInt(driveTime*1000)-previousBest)/1000f;
            bill[2].Text+=L($"    •    Rekora göre {delta:+0.00;-0.00;0.00} sn",$"    •    vs best {delta:+0.00;-0.00;0.00} s");
        }
        bill[3].Text=L($"Sipariş bedeli     {GrossFee} TL",$"Order value     {GrossFee} TL");
        bill[4].Text=lost?L($"Teslim edilemedi     −{GrossFee} TL",$"Undelivered     −{GrossFee} TL"):L($"Hasar kesintisi     −{GrossFee-Payment()} TL     (%{condition} sağlam)",$"Damage deduction     −{GrossFee-Payment()} TL     ({condition}% intact)");
        if(Market && !lost)bill[4].Text=L($"Hasar kesintisi   −{GrossFee-Payment()} TL   /   Duraklar   %{deliveredAt[0]}   •   %{deliveredAt[1]}   •   %{condition}",$"Damage   −{GrossFee-Payment()} TL   /   Stops   {deliveredAt[0]}%   •   {deliveredAt[1]}%   •   {condition}%");
        bill[5].Text=L($"Görev primi     +{Bonus()} TL",$"Job bonus     +{Bonus()} TL");
        if(ColdCount>0)bill[3].Text+=L($"   /   Soğuk primi +{ColdPay} TL",$"   /   Cold bonus +{ColdPay} TL");
        if(rain)bill[5].Text+=L($"    /    Yağmur +{RainPay} TL",$"    /    Rain +{RainPay} TL");
        int total=TotalEarned;
        bill[6].Text=L($"Kazanç   +{total} TL      /      Bakiye   {cash} TL",$"Earned   +{total} TL      /      Balance   {cash} TL");
        string reward="";
        if(done && condition==100){
            foreach(var paint in Finishes)
                if(paint.Needed==perfect)reward=L("   •   Yeni renk   "+paint.Name,"   •   New paint   "+FinishNames[System.Array.IndexOf(Finishes,paint)]);
        }
        bill[7].Text=lost?L("Yükleme noktasında kayışı kontrol edip yeniden dene.","Check the strap at the loading bay and try again."):
            (newBest?L("Yeni sürüş rekoru!","New personal best!"):L($"{perfect} kusursuz teslimat",$"Perfect deliveries    {perfect}"))+reward;
        bill[8].Visible=saveFailed;
        OrderReceipt();
        DailyReceipt();
        if(newBadges>0)bill[7].Text+=L($"   •   {newBadges} yeni başarım",$"   •   New badges {newBadges}");
        bill[8].Text=L("İlerleme kaydedilemedi.","Could not save progress.");
        ReceiptHints();
        if(testing)return;
        receipt.Visible=true;
        hud.Visible=false;
        Input.MouseMode=Input.MouseModeEnum.Visible;
    }
    void ReceiptHints(){
        again.Visible=lost;
        again.Text=usingPad?L("Y    Yükü geri getir","Y    Restore load"):L("R    Yükü geri getir","R    Restore load");
        choose.Text=usingPad?L("A    Görev seç","A    Choose job"):L("Enter    Görev seç","Enter    Choose job");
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
