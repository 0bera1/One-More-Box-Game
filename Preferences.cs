using Godot;

public partial class Main
{
    readonly CanvasLayer options=new(){Layer=7};
    static readonly string[] Settings={"Ses","Bakış hassasiyeti","Yaya görüş açısı","Dikey bakış","Ekran","Kare sınırı","Grafik kalitesi","Titreşim","Çubuk ölü bölgesi","Dil / Language"};
    static readonly int[] FrameCaps={60,90,120,144,165,240,0};
    readonly Label[] values=new Label[Settings.Length];
    int option,sensitivity=100,viewAngle=74,cap=2,quality=1;
    bool fullscreen,inverted;
    float LookScale=>sensitivity*.01f;
    int Vertical=>inverted?-1:1;
    Button settingsButton;
    void BuildSettings(){
        AddChild(options);
        options.Visible=false;
        var shade=new ColorRect{Color=new Color("081a2bb0")};
        options.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        options.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(650,0)};
        center.AddChild(panel);
        var skin=new StyleBoxFlat{BgColor=new Color("102f42fa")};
        skin.SetCornerRadiusAll(14);skin.SetContentMarginAll(22);
        panel.AddThemeStyleboxOverride("panel",skin);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",6);
        panel.AddChild(stack);
        var label=new Label{Text="AYARLAR"};
        label.AddThemeFontSizeOverride("font_size",30);
        label.AddThemeColorOverride("font_color",amber);
        stack.AddChild(label);
        Localize(()=>label.Text=L("AYARLAR","SETTINGS"));
        for(int i=0;i<Settings.Length;i++){
            int index=i;
            var row=new HBoxContainer();
            stack.AddChild(row);
            values[i]=new Label{CustomMinimumSize=new Vector2(420,44),VerticalAlignment=VerticalAlignment.Center};
            values[i].AddThemeFontSizeOverride("font_size",19);
            row.AddChild(values[i]);
            foreach(int dir in new[]{-1,1}){
                var button=ActionButton(row,dir<0?"–":"+",dir<0?Key.Left:Key.Right);
                button.ButtonDown+=()=>option=index;
            }
        }
        var help=new Label();
        stack.AddChild(help);
        Localize(()=>help.Text=L("Yön tuşlarıyla seç ve değiştir   •   Enter ile kaydet","Use the arrow keys to adjust   •   Enter to save"));
        var rowButtons=new HBoxContainer();
        stack.AddChild(rowButtons);
        var controls=ActionButton(rowButtons,"",Key.F4);
        Localize(()=>controls.Text=L("F4   Tuşları değiştir","F4   Rebind keys"));
        var ok=ActionButton(rowButtons,"",Key.Enter);
        Localize(()=>ok.Text=L("Kaydet ve dön","Save and return"));
    }
    void ApplyPreferences(){
        cam.Fov=viewAngle;
        sun.ShadowEnabled=quality>0;
        sun.DirectionalShadowMode=quality==2?DirectionalLight3D.ShadowMode.Parallel4Splits:DirectionalLight3D.ShadowMode.Parallel2Splits;
        sun.DirectionalShadowMaxDistance=quality==2?100:64;
        if(!testing && !uiTesting)GetViewport().Msaa3D=quality switch{
            0=>Viewport.Msaa.Disabled,1=>Viewport.Msaa.Msaa2X,_=>Viewport.Msaa.Msaa4X
        };
        ApplyVolume();
        if(testing || uiTesting || IsPreview)return;
        Engine.MaxFps=FrameCaps[cap];
        var window=GetWindow();
        var mode=fullscreen?Window.ModeEnum.Fullscreen:Window.ModeEnum.Windowed;
        if(window.Mode!=mode && (fullscreen || window.Mode==Window.ModeEnum.Fullscreen))window.Mode=mode;
    }
    void ShowOptions(){
        options.Visible=true;
        menu.Visible=false;
        for(int i=0;i<values.Length;i++){
            string value=i switch{
                0=>L($"%{volume}",$"{volume}%"),1=>L($"%{sensitivity}",$"{sensitivity}%"),2=>$"{viewAngle}°",
                3=>inverted?L("Ters","Inverted"):"Normal",4=>fullscreen?L("Tam ekran","Fullscreen"):L("Pencere","Windowed"),
                6=>quality switch{0=>L("Düşük","Low"),1=>L("Dengeli","Balanced"),_=>L("Yüksek","High")},
                7=>vibration==0?L("Kapalı","Off"):L($"%{vibration}",$"{vibration}%"),
                8=>L($"%{deadPercent}",$"{deadPercent}%"),
                9=>L("Türkçe","English"),
                _=>FrameCaps[cap]==0?L("Sınırsız","Unlimited"):$"{FrameCaps[cap]} FPS"
            };
            values[i].Text=(option==i?"›  ":"    ")+L(Settings[i],EnglishSettings[i])+"     "+value;
            values[i].Modulate=i==option?mint:Colors.White;
        }
    }
    void SettingsKey(Key key){
        int dir=key==Key.Right?1:key==Key.Left?-1:0;
        if(key==Key.Up || key==Key.Down)option=(option+values.Length+(key==Key.Up?-1:1))%values.Length;
        if(dir!=0){
            switch(option){
                case 0:volume=Mathf.Clamp(volume+10*dir,0,100);break;
                case 1:sensitivity=Mathf.Clamp(sensitivity+10*dir,30,220);break;
                case 2:viewAngle=Mathf.Clamp(viewAngle+2*dir,60,100);break;
                case 3:inverted=!inverted;break;
                case 4:fullscreen=!fullscreen;break;
                case 6:quality=(quality+3+dir)%3;break;
                case 7:vibration=Mathf.Clamp(vibration+dir*25,0,100);Vibrate(Effect.Buckle);break;
                case 8:deadPercent=Mathf.Clamp(deadPercent+dir*2,6,40);break;
                case 9:english=!english;UpdateLanguage();break;
                case 5:cap=(cap+FrameCaps.Length+dir)%FrameCaps.Length;break;
            }
            ApplyPreferences();
            Play(Effect.Click);
        }
        if(key==Key.Enter || key==Key.Escape || key==Key.F2){
            SaveCareer();
            options.Visible=false;
            menu.Visible=true;
            RefreshMenu();
        }else ShowOptions();
    }
    void ReadPreferences(ConfigFile cfg){
        int Read(string name,int fallback,int min,int max){
            var v=cfg.GetValue("settings",name,fallback);
            return v.VariantType==Variant.Type.Int && v.AsInt64()>=min && v.AsInt64()<=max?v.AsInt32():fallback;
        }
        ReadBindings(cfg);
        sensitivity=Read("look",100,30,220);
        viewAngle=Read("fov",74,60,100);
        vibration=Read("rumble",50,0,100);
        deadPercent=Read("dead_zone",18,6,40);
        quality=Read("quality",1,0,2);
        cap=Read("fps",2,0,FrameCaps.Length-1);
        english=cfg.GetValue("settings","english",false).AsBool();
        showPace=cfg.GetValue("settings","pace",true).AsBool();
        showMap=cfg.GetValue("settings","map",true).AsBool();
        inverted=cfg.GetValue("settings","invert",false).AsBool();
        fullscreen=cfg.GetValue("settings","fullscreen",false).AsBool();
    }
    void WritePreferences(ConfigFile cfg){
        WriteBindings(cfg);
        cfg.SetValue("settings","english",english);
        cfg.SetValue("settings","map",showMap);
        cfg.SetValue("settings","pace",showPace);
        cfg.SetValue("settings","look",sensitivity);
        cfg.SetValue("settings","fov",viewAngle);
        cfg.SetValue("settings","fps",cap);
        cfg.SetValue("settings","quality",quality);
        cfg.SetValue("settings","rumble",vibration);
        cfg.SetValue("settings","dead_zone",deadPercent);
        cfg.SetValue("settings","invert",inverted);
        cfg.SetValue("settings","fullscreen",fullscreen);
    }
}
