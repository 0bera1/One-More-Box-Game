using Godot;

public partial class Main
{
    readonly CanvasLayer menu=new(){Layer=5};
    readonly CanvasLayer hud=new(){Name="HUD"};
    readonly Button[] choices=new Button[3+Routes.Length];
    readonly HBoxContainer[] rows=new HBoxContainer[2];
    Button play,shop,back;
    Button ActionButton(Container parent,string caption,Key key){
        var b=new Button{Text=caption,FocusMode=Control.FocusModeEnum.None,
            SizeFlagsHorizontal=Control.SizeFlags.ExpandFill,CustomMinimumSize=new Vector2(0,44),
            MouseDefaultCursorShape=Control.CursorShape.PointingHand};
        b.AddThemeFontSizeOverride("font_size",18);
        b.AddThemeColorOverride("font_color",new Color("ffefcb"));
        foreach(string state in new[]{"normal","hover","pressed","disabled"}){
            var style=new StyleBoxFlat{BgColor=new Color(state switch{
                "hover"=>"276275","pressed"=>"136458","disabled"=>"102f42",_=>"1d465e"})};
            style.SetCornerRadiusAll(7);
            b.AddThemeStyleboxOverride(state,style);
        }
        b.Pressed+=()=>{
            if(!Paused)return;
            if(key==Key.None){
                int n=System.Array.IndexOf(choices,b);
                if(n<3)SelectJob(n);
                else{mission=(Mission)(n-3);ResetMission();}
                Play(Effect.Click);
                RefreshMenu();
            }else MenuKey(key);
        };
        parent.AddChild(b);
        return b;
    }
    readonly Label[] lines=new Label[9];
    bool briefing;
    void BuildMenu(){
        AddChild(menu);
        var shade=new ColorRect{Color=new Color("081a2bdc")};
        menu.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        menu.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(780,0)};
        center.AddChild(panel);
        var skin=new StyleBoxFlat{BgColor=new Color("102f42"),BorderColor=new Color("ffbc49"),BorderWidthTop=6};
        skin.SetCornerRadiusAll(14);
        skin.SetContentMarginAll(32);
        panel.AddThemeStyleboxOverride("panel",skin);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",14);
        panel.AddChild(stack);
        for(int i=0;i<lines.Length;i++){
            if(i==2 || i==4){
                int r=i==2?0:1;
                var row=rows[r]=new HBoxContainer();
                row.AddThemeConstantOverride("separation",10);
                stack.AddChild(row);
                for(int j=0;j<(r==0?3:Routes.Length);j++)
                    choices[r*3+j]=ActionButton(row,r==0?$"{j+1}   {Jobs[j].Name}":Routes[j],Key.None);
            }
            if(i==7){
                var tools=new HBoxContainer();
                stack.AddChild(tools);
                garageButton=ActionButton(tools,"G    Garaj",Key.G);
                settingsButton=ActionButton(tools,"F2    Ayarlar",Key.F2);
                var actions=new HBoxContainer();
                actions.AddThemeConstantOverride("separation",10);
                stack.AddChild(actions);
                play=ActionButton(actions,"ENTER    Başla",Key.Enter);
                shop=ActionButton(actions,"U    Güçlü kayış • 350 TL",Key.U);
                back=ActionButton(actions,"B    Görev seç",Key.B);
                volumeButton=ActionButton(actions,"",Key.M);
                ActionButton(actions,"F10    Çıkış",Key.F10);
            }
            var line=lines[i]=new Label();
            line.AddThemeFontSizeOverride("font_size",i==0?38:i==3?25:19);
            line.AddThemeColorOverride("font_color",new Color(i==0 || i==7?"ffca67":i==3 || i==5?"7debd3":"e1ecff"));
            stack.AddChild(line);
        }
        menu.Visible=false;
    }
    void OpenMenu(bool start){
        if(testing)return;
        briefing=start;
        hud.Visible=false;
        menu.Visible=true;
        Input.MouseMode=Input.MouseModeEnum.Visible;
        toggle=false;
        RefreshMenu();
    }
    void RefreshMenu(){
        garageButton.Visible=briefing;
        settingsButton.Text=usingPad?"Back    Ayarlar":"F2    Ayarlar";
        garageButton.Text=(usingPad?"X":"G")+"    Garaj    •    "+Finishes[paintIndex].Name;
        foreach(var row in rows)row.Visible=briefing;
        lines[2].Visible=lines[4].Visible=!briefing;
        lines[7].Visible=false;
        shop.Visible=briefing && !reinforced;
        shop.Disabled=saveFailed || cash<UpgradePrice;
        back.Visible=!briefing;
        play.Text=briefing?"ENTER    Başla":"ESC    Devam et";
        for(int i=0;i<choices.Length;i++){
            bool selected=i==job || i==3+(int)mission;
            var skin=(StyleBoxFlat)choices[i].GetThemeStylebox("normal");
            skin.BgColor=new Color(selected?"097566":"1d465e");
            skin.BorderWidthBottom=selected?3:0;
            skin.BorderColor=new Color("75f6d1");
        }
        lines[0].Text=briefing?"ONE MORE BOX!":"MOLA";
        lines[1].Text=$"{cash} TL     /     {deliveries} teslimat     /     {perfect} kusursuz"+(saveFailed?"    •    Kayıt kapalı":recovered?"    •    Kayıt kurtarıldı":"");
        lines[2].Text=briefing?"1   Standart         2   Kırılabilir         3   Ağır":"WASD   Hareket     •     E   Al ve bırak     •     Q   Kayış";
        lines[3].Text=briefing?$"{Cargo.Name}    /    {Cargo.Mass} kg    /    {Cargo.Fee} TL":Routes[(int)mission]+"   /   "+Cargo.Name;
        lines[4].Text=briefing?"←   "+Routes[(int)mission]+"   →          Sol ve sağ oklarla görev seç":"Shift   Yavaş sür     •     Boşluk   Fren     •     C   Kamera";
        lines[5].Text=done?objective.Text:GoalText();
        int best=bestMs[(int)mission];
        lines[6].Text=briefing?(best==0?"Henüz rekor yok":$"En iyi sürüş {best/1000f:0.00} sn")+"     /     "+
            (reinforced?"Güçlü kayış takılı":cash>=UpgradePrice?"U   Güçlü kayış al (350 TL)":$"Güçlü kayış için {UpgradePrice-cash} TL eksik"):
            "B   İşi bırak ve görev seçimine dön";
        lines[8].Text=briefing?"←  →    Görev seç       •       F11   Tam ekran":"F11   Tam ekran";
        if(usingPad){
            play.Text=briefing?"A    Başla":"A    Devam et";
            if(!briefing){
                lines[2].Text="LS   Hareket     •     A   Al ve bırak     •     X   Kayış";
                lines[4].Text="LB   Yavaş sür     •     A   Fren     •     Y   Kamera";
                lines[6].Text="Y   İşi bırak ve görev seçimine dön";
            }
            lines[8].Text=briefing?"LB / RB   Koli     •     Yön tuşları   Görev     •     Y   Kayış al":"Start   Devam et";
        }
        shop.Text=usingPad?"Y    Güçlü kayış • 350 TL":"U    Güçlü kayış • 350 TL";
        back.Text=usingPad?"Y    Görev seç":"B    Görev seç";
    }
    void ResumeGame(){
        menu.Visible=false;
        hud.Visible=true;
        Input.MouseMode=Input.MouseModeEnum.Captured;
    }
    void MenuKey(Key key){
        if(receipt.Visible){ReceiptKey(key);return;}
        if(options.Visible){SettingsKey(key);return;}
        if(garage.Visible){GarageKey(key);return;}
        if(key==Key.F2){ShowOptions();return;}
        if(key==Key.M){
            volume=(volume+20)%120;
            ApplyVolume();
            SaveCareer();
            Play(Effect.Click);
            RefreshMenu();
            return;
        }
        if(key!=Key.None)Play(Effect.Click);
        if(key==Key.F10){GetTree().Quit();return;}
        if(!briefing){
            if(key==Key.Escape || key==Key.Enter)ResumeGame();
            if(key==Key.B){Reset();OpenMenu(true);}
            return;
        }
        switch(key){
            case Key.G:EnterGarage();return;
            case Key.Left:case Key.Right:
                mission=(Mission)(((int)mission+(key==Key.Right?1:Routes.Length-1))%Routes.Length);
                ResetMission();break;
            case Key.Key1:SelectJob(0);break;
            case Key.Key2:SelectJob(1);break;
            case Key.Key3:SelectJob(2);break;
            case Key.U:Upgrade();break;
            case Key.Enter:ResumeGame();return;
        }
        RefreshMenu();
    }
    public override void _Notification(int what){
        if(what==NotificationApplicationFocusOut && IsNodeReady() && !Paused)OpenMenu(false);
    }
}
