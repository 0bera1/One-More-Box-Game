using Godot;

public partial class Main
{
    readonly CanvasLayer menu=new(){Layer=5};
    readonly CanvasLayer hud=new(){Name="HUD"};
    readonly Button[] choices=new Button[Jobs.Length+Routes.Length];
    readonly HBoxContainer[] rows=new HBoxContainer[2];
    Button play,shop,back,quit;
    readonly Camera3D dispatchView=new(){Fov=57};
    readonly ColorRect shade=new();
    readonly CenterContainer center=new();
    readonly Node3D previewLoad=new();
    readonly MeshInstance3D[] displayBoxes=new MeshInstance3D[3];
    void DispatchView(){
        shade.Color=new Color(briefing?"081a2b12":"081a2bdc");
        center.AnchorRight=briefing?0:1;
        center.OffsetRight=briefing?834:0;
        if(!briefing || testing || !menu.Visible)return;
        dispatchView.Current=true;
        var target=truck.Position+V(0,1.1f,0);
        dispatchView.Position=target+V(-3.1f,4.6f,9.8f);
        dispatchView.LookAt(target,Vector3.Up);
        dispatchView.TranslateObjectLocal(V(-6.52f,0,0));
        previewLoad.Visible=true;
        for(int i=0;i<3;i++){
            coldMarks[5+i].Visible=job==ColdId;
            displayBoxes[i].MaterialOverride=carton.MaterialOverride;
            displayBoxes[i].GetParent<Node3D>().Visible=i<Needed;
        }
    }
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
                if(n<Jobs.Length)SelectJob(n);
                else{mission=(Mission)(n-Jobs.Length);ResetMission();}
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
        AddChild(dispatchView);
        truck.AddChild(previewLoad);
        previewLoad.Visible=false;
        for(int i=0;i<3;i++){
            var crate=new Node3D{Position=i==0?V(0,1.16f,1.15f):V(i==1?-.5f:.5f,1.16f,-.2f)};
            previewLoad.AddChild(crate);
            displayBoxes[i]=Block(crate,Vector3.Zero,V(.64f,.6f,.58f),"e58739");
            Block(crate,Vector3.Zero,V(.105f,.608f,.588f),"ffe09e");
            Block(crate,V(0,.32f,0),V(.7f,.04f,.11f),"ec3441");
            foreach(int side in new[]{-1,1})Block(crate,V(.335f*side,0,0),V(.04f,.65f,.11f),"ec3441");
        }
        menu.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        menu.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var languageRow=new VBoxContainer();
        menu.AddChild(languageRow);
        languageRow.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopRight);
        languageRow.OffsetLeft=-186;
        languageRow.OffsetRight=-24;
        languageRow.OffsetTop=22;
        var languageButton=ActionButton(languageRow,"",Key.F3);
        profileButton=ActionButton(languageRow,"",Key.P);
        dailyButton=ActionButton(languageRow,"",Key.J);
        helpButton=ActionButton(languageRow,"",Key.F1);
        Localize(()=>languageButton.Text=L("F3    English","F3    Türkçe"));
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(780,0)};
        center.AddChild(panel);
        var skin=new StyleBoxFlat{BgColor=new Color("102f42f9"),BorderColor=new Color("ffbc49"),BorderWidthTop=6};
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
                for(int j=0;j<(r==0?Jobs.Length:Routes.Length);j++)
                    choices[r*Jobs.Length+j]=ActionButton(row,r==0?$"{j+1}   {Jobs[j].Name}":Routes[j],Key.None);
            }
            if(i==7){
                weatherButton=ActionButton(stack,"",Key.T);
                var tools=new HBoxContainer();
                stack.AddChild(tools);
                garageButton=ActionButton(tools,"G    Garaj",Key.G);
                shiftButton=ActionButton(tools,"",Key.V);
                logButton=ActionButton(tools,"",Key.Tab);
                settingsButton=ActionButton(tools,L("F2    Ayarlar","F2    Settings"),Key.F2);
                var actions=new HBoxContainer();
                actions.AddThemeConstantOverride("separation",10);
                stack.AddChild(actions);
                play=ActionButton(actions,L("ENTER    Başla","ENTER    Start"),Key.Enter);
                ((StyleBoxFlat)play.GetThemeStylebox("normal")).BgColor=new Color("ffbf50");
                play.AddThemeColorOverride("font_color",new Color("102f42"));
                shop=ActionButton(actions,L("U    Güçlü kayış • 350 TL","U    Strap • 350 TL"),Key.U);
                back=ActionButton(actions,L("B    Görev seç","B    Jobs"),Key.B);
                volumeButton=ActionButton(actions,"",Key.M);
                quit=ActionButton(actions,"",Key.F10);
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
        if(start && daily && dailyDay!=Today){
            dailyDay=Today;
            Reset();
        }
        hud.Visible=false;
        menu.Visible=true;
        Input.MouseMode=Input.MouseModeEnum.Visible;
        turning=false;
        resetTimer=0;
        toggle=false;
        RefreshMenu();
    }
    void RefreshMenu(){
        helpButton.Text=(usingPad && !briefing?"X":"F1")+L("   Rehber","   Guide");
        quit.Text=(usingPad && briefing?"B":"F10")+L("    Çıkış","    Quit");
        profileButton.Visible=briefing;
        profileButton.Text=(usingPad?"↓":"P")+L($"   Profil {activeSlot+1}",$"   Profile {activeSlot+1}");
        logButton.Text=(usingPad?"↑":"Tab")+L("   Kariyer","   Career");
        garageButton.Visible=briefing;
        settingsButton.Text=(usingPad?"Back":"F2")+L("   Ayarlar","   Settings");
        garageButton.Text=(usingPad?"X":"G")+L("   Garaj","   Garage");
        garageButton.TooltipText=L(Finishes[paintIndex].Name,FinishNames[paintIndex]);
        foreach(var row in rows)row.Visible=briefing;
        lines[2].Visible=lines[4].Visible=!briefing;
        lines[7].Visible=false;
        shop.Visible=briefing && !reinforced;
        shop.Disabled=saveFailed || cash<UpgradePrice;
        back.Visible=!briefing;
        play.Text=briefing?L("ENTER    Başla","ENTER    Start"):L("ESC    Devam et","ESC    Resume");
        for(int i=0;i<choices.Length;i++){
            bool selected=i==job || i==Jobs.Length+(int)mission;
            var skin=(StyleBoxFlat)choices[i].GetThemeStylebox("normal");
            skin.BgColor=new Color(selected?"097566":"1d465e");
            skin.BorderWidthBottom=selected?3:0;
            skin.BorderColor=new Color("75f6d1");
        }
        lines[0].Text=briefing?"ONE MORE BOX!":L("MOLA","PAUSED");
        lines[1].Text=L($"{cash} TL     /     {deliveries} teslimat     /     {perfect} kusursuz",$"{cash} TL     /     Deliveries {deliveries}     /     Perfect {perfect}")+(saveFailed?L("    •    Kayıt kapalı","    •    Saving disabled"):recovered?L("    •    Kayıt kurtarıldı","    •    Save recovered"):"");
        lines[2].Text=briefing?"1   Standart         2   Kırılabilir         3   Ağır":L($"{MoveKeys}   Hareket     •     {Shortcut(Key.E)}   Al ve bırak     •     {Shortcut(Key.Q)}   Kayış",$"{MoveKeys}   Move     •     {Shortcut(Key.E)}   Grab / Drop     •     {Shortcut(Key.Q)}   Strap");
        lines[3].Text=briefing?$"{JobName}    /    {Cargo.Mass} kg    /    {Cargo.Fee} TL":RouteName+"   /   "+LoadTitle;
        if(briefing && Market)lines[3].Text=L($"İlk koli    /    {JobName}    /    {Cargo.Mass} kg    /    {Cargo.Fee} TL",$"First box    /    {JobName}    /    {Cargo.Mass} kg    /    {Cargo.Fee} TL");
        lines[4].Text=briefing?"←   "+RouteName+"   →          Sol ve sağ oklarla görev seç":L($"{Shortcut(Key.Shift)}   Yavaş sür     •     {Shortcut(Key.Space)}   Fren     •     {Shortcut(Key.C)}   Kamera",$"{Shortcut(Key.Shift)}   Slow     •     {Shortcut(Key.Space)}   Brake     •     {Shortcut(Key.C)}   Camera");
        lines[5].Text=done?objective.Text:GoalText();
        int best=bestMs[RecordId];
        lines[6].Text=briefing?(best==0?L("Henüz rekor yok","No record yet"):L($"En iyi sürüş {best/1000f:0.00} sn",$"Best drive {best/1000f:0.00} s"))+"     /     "+
            (reinforced?L("Güçlü kayış takılı","Heavy-duty strap equipped"):cash>=UpgradePrice?L("U   Güçlü kayış al (350 TL)","U   Reinforce strap (350 TL)"):L($"Güçlü kayış için {UpgradePrice-cash} TL eksik",$"Earn {UpgradePrice-cash} TL to reinforce strap")):
            L("B   İşi bırak ve görev seçimine dön","B   Abandon job and return to dispatch");
        lines[8].Text=briefing?L("←  →    Görev seç       •       F11   Tam ekran","←  →    Choose job       •       F11   Fullscreen"):L("F11   Tam ekran","F11   Fullscreen");
        if(usingPad){
            play.Text=briefing?L("A    Başla","A    Start"):L("A    Devam et","A    Resume");
            if(!briefing){
                lines[2].Text=L("LS   Hareket     •     A   Al ve bırak     •     X   Kayış","LS   Move     •     A   Grab / Drop     •     X   Strap");
                lines[4].Text=L("LB   Yavaş sür     •     A   Fren     •     Y   Kamera","LB   Slow     •     A   Brake     •     Y   Camera");
                lines[6].Text=L("Y   İşi bırak ve görev seçimine dön","Y   Abandon job and return to dispatch");
            }
            lines[8].Text=briefing?L("LB / RB   Koli     •     Yön tuşları   Görev     •     Y   Kayış al","LB / RB   Cargo     •     D-pad   Job     •     Y   Upgrade strap"):L("Start   Devam et","Start   Resume");
        }
        shop.Text=usingPad?L("Y    Güçlü kayış • 350 TL","Y    Strap • 350 TL"):L("U    Güçlü kayış • 350 TL","U    Strap • 350 TL");
        back.Text=usingPad?L("Y    Görev seç","Y    Jobs"):L("B    Görev seç","B    Jobs");
        ShowShift();
        WeatherChoice();
        ShowDaily();
        if(briefing && job==ColdId)lines[6].Text=ColdTerms(0);
        DispatchView();
    }
    void ResumeGame(){
        resetBlocked=true;
        previewLoad.Visible=false;
        if(dispatchView.Current)cam.Current=true;
        menu.Visible=false;
        hud.Visible=true;
        Input.MouseMode=Input.MouseModeEnum.Captured;
    }
    void MenuKey(Key key){
        if(manual.Visible){ManualKey(key);return;}
        if(key==Key.F1 && menu.Visible){OpenHandbook();return;}
        if(confirm.Visible){ConfirmKey(key);return;}
        if(profiles.Visible){ProfileKey(key);return;}
        if(keyboard.Visible){BindingKey(key);return;}
        if(key==Key.F4 && (options.Visible || menu.Visible)){OpenKeyboard();return;}
        if(book.Visible){LogbookKey(key);return;}
        if(receipt.Visible){ReceiptKey(key);return;}
        if(options.Visible){SettingsKey(key);return;}
        if(garage.Visible){GarageKey(key);return;}
        if(key==Key.Tab){OpenLogbook();return;}
        if(key==Key.F2){ShowOptions();return;}
        if(key==Key.F3){
            english=!english;
            UpdateLanguage();
            SaveCareer();
            RefreshMenu();
            Play(Effect.Click);
            return;
        }
        if(key==Key.M){
            volume=(volume+20)%120;
            ApplyVolume();
            SaveCareer();
            Play(Effect.Click);
            RefreshMenu();
            return;
        }
        if(key!=Key.None)Play(Effect.Click);
        if(key==Key.F10 || briefing && key==Key.Escape){ConfirmExit(true);return;}
        if(!briefing){
            if(key==Key.Escape || key==Key.Enter)ResumeGame();
            if(key==Key.B)ConfirmExit(false);
            return;
        }
        if(key==Key.P){OpenProfiles();return;}
        if(key==Key.J){ToggleDaily();return;}
        if(daily && key is Key.V or Key.T)return;
        if(key==Key.V){SwitchMode();return;}
        if(key==Key.T){rain=!rain;ResetMission();SaveCareer();RefreshMenu();return;}
        if(FixedJob && key is Key.Left or Key.Right or Key.Key1 or Key.Key2 or Key.Key3 or Key.Key4)return;
        switch(key){
            case Key.G:EnterGarage();return;
            case Key.Left:case Key.Right:
                mission=(Mission)(((int)mission+(key==Key.Right?1:Routes.Length-1))%Routes.Length);
                ResetMission();break;
            case Key.Key1:SelectJob(0);break;
            case Key.Key2:SelectJob(1);break;
            case Key.Key3:SelectJob(2);break;
            case Key.Key4:SelectJob(3);break;
            case Key.U:Upgrade();break;
            case Key.Enter:ResumeGame();return;
        }
        RefreshMenu();
    }
    public override void _Notification(int what){
        if(what==NotificationApplicationFocusOut && IsNodeReady() && !uiTesting && !IsPreview && !Paused)OpenMenu(false);
    }
}
