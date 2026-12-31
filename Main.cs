using Godot;

public partial class Main : Node3D
{
    RigidBody3D box;
    readonly CharacterBody3D player=new(){Name="Player",CollisionLayer=4,CollisionMask=1};
    readonly Camera3D cam=new(){Position=new(0,1.56f,0),Fov=74};
    readonly Label hint=new(), title=new();
    bool held,done,toggle,testing,resetBlocked;
    float reach=1.65f,resetTimer,settled,elapsed;
    int frame;
    bool IsPreview,uiTesting;
    public override void _Ready(){
        Yard();
        BuildRacks();
        BuildGuide();
        BuildGates();
        BuildWeather();
        BuildForest();
        BuildMarket();
        BuildMenu();
        BuildGarage();
        BuildSettings();
        BuildKeyboard();
        BuildProfiles();
        BuildConfirmation();
        BuildHandbook();
        BuildReceipt();
        BuildLogbook();
        AddChild(player);
        player.AddChild(new CollisionShape3D{Shape=new CapsuleShape3D{Radius=.28f,Height=1.76f},Position=V(0,.88f,0)});
        player.AddChild(cam);
        AddChild(hud);
        BuildDashboard();
        BuildChilled();
        BuildMap();
        BuildPace();
        BuildCompass();
        void Text(Label l,float y,int font,string msg,string color){
            hud.AddChild(l);
            l.AnchorLeft=l.AnchorRight=.5f; l.AnchorTop=l.AnchorBottom=y;
            l.OffsetLeft=-450;l.OffsetRight=450;l.OffsetTop=-22;l.OffsetBottom=22;
            l.HorizontalAlignment=HorizontalAlignment.Center;l.VerticalAlignment=VerticalAlignment.Center;
            l.Text=msg;l.AddThemeColorOverride("font_color",new Color(color));l.AddThemeFontSizeOverride("font_size",font);
            l.AddThemeColorOverride("font_outline_color",new Color("132536"));l.AddThemeConstantOverride("outline_size",6);
        }
        Text(title,.065f,24,"","ffdc73");
        Text(status,.13f,17,"","ffffff");
        Text(objective,.185f,18,"","7debd3");
        Text(reticle,.5f,24,"•","ffffff");
        Text(hint,.84f,24,"","ffffff");
        Text(guidance,.25f,18,"","7debd3");
        Text(keys,.94f,17,"WASD  Yürü      E / Sol tık  Al • Bırak      Sağ tuş + fare  Döndür      Tekerlek  Mesafe      R  Basılı tut • Sıfırla      Esc  Duraklat","ffffff");
        testing=System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--test");
        uiTesting=System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--ui-test");
        IsPreview=System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a.StartsWith("--preview"));
        if(!(IsPreview && System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--unbatched"))){
            BatchScenery(town);
            BatchScenery(market);
            BatchScenery(terminal);
            BatchScenery(coast);
            BatchScenery(forest);
            BatchScenery(depot);
        }
        Input.MouseMode=Input.MouseModeEnum.Captured;
        activeSlot=ReadActive();
        LoadCareer();
        RefreshShortcuts();
        if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--rain"))rain=true;
        if(IsPreview)onShift=false;
        enamel.AlbedoColor=new Color(Finishes[paintIndex].Color);
        BuildSounds();
        if(IsPreview && System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--low"))quality=0;
        if(IsPreview && System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--high"))quality=2;
        ApplyPreferences();
        Reset();
        if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--english"))english=true;
        UpdateLanguage();
        OpenMenu(true);
        Input.JoyConnectionChanged+=PadConnection;
        var devices=Input.GetConnectedJoypads();
        if(uiTesting){RunUiChecks();return;}
        if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-profile")){ProfileScenery();return;}
        if(devices.Count>0 && !testing){pad=devices[0];InputHints(true);}
        if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-book")){
            OpenLogbook();CapturePreview("book");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-daily")){
            ToggleDaily();CapturePreview("daily");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-shift")){
            completedOrders=2;
            SwitchMode();CapturePreview("shift");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-help")){
            OpenHandbook();CapturePreview("help");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-confirm")){
            ConfirmExit(true);CapturePreview("confirm");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-profiles")){
            OpenProfiles();CapturePreview("profiles");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-keys")){
            OpenKeyboard();CapturePreview("keys");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-settings")){
            ShowOptions();CapturePreview("settings");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-receipt")){
            ResumeGame();
            loadingTime=12;driveTime=11.38f;elapsed=23.38f;condition=85;done=true;
            cash+=Payment();
            ShowReceipt();CapturePreview("receipt");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-load")){
            ResumeGame();
            player.Position=V(0,.03f,-2.8f);
            cam.Rotation=Vector3.Zero;
            box.Position=V(0,1.59f,-4.45f);
            Grip(true);
            CapturePreview("load");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-workshop")){
            cash=1280;
            EnterGarage();part=PartId.Brakes;
            GarageKey(Key.Tab);
            CapturePreview("workshop");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-garage")){
            EnterGarage();
            CapturePreview("garage");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-cold")){
            mission=Mission.Market;
            Reset();
            ResumeGame();
            SampleMixedLoad(true);
            truck.Position=V(-1.5f,0,-24);
            driveTime=6;
            StartDrive();
            CapturePreview("cold");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-market")){
            mission=Mission.Market;
            Reset();
            ResumeGame();
            SampleMixedLoad();
            truck.Position=V(-1.5f,0,-24);
            StartDrive();
            CapturePreview("market");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-return")){
            ResumeGame();
            player.Position=V(0,.03f,-2.8f);
            cam.Rotation=V(-.23f,0,0);
            box.Position=truck.Position+V(0,1.16f,1);
            locked=true;
            settled=1;
            Tie(true);
            ChooseNext(Key.Key2);
            RequestNext();
            CapturePreview("return");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-pace")){
            ResumeGame();
            SampleMixedLoad();
            truck.Position=V(0,0,-22);
            showPace=showMap=true;
            bestMs[RecordId]=12000;
            ghosts[RecordId]=new Vector2[61];
            for(int i=0;i<=60;i++)ghosts[RecordId][i]=new Vector2(0,-6-Mathf.Min(57,i));
            driveTime=5;
            StartDrive();
            CapturePreview("pace");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-mixed")){
            ResumeGame();
            SampleMixedLoad();
            StartDrive();
            CapturePreview("mixed");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-park")){
            ResumeGame();
            truck.Position=V(1.95f,0,Destination+4);
            yaw=.32f;
            truck.Rotation=V(0,yaw,0);
            box.Position=truck.ToGlobal(V(0,1.16f,.8f));
            Tie(true);
            StartDrive();
            CapturePreview("park");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-coast" || a=="--preview-port" || a=="--preview-forest")){
            mission=System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-port")?Mission.Port:Mission.Coast;
            if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview-forest"))mission=Mission.Forest;
            Reset();
            locked=true;
            ResumeGame();
            truck.Position=V(0,0,Woodland?-21:Night?-29:-39);
            if(Night)cycles[0]=6.6f;
            box.Position=truck.Position+V(0,1.16f,.8f);
            Tie(true);
            StartDrive();
            CapturePreview(Woodland?"forest":Night?"port":"coast");
        }else if(System.Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--preview"))CapturePreview("menu");
    }
    async void CapturePreview(string name){
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"user://{name}-preview.png");
        GetTree().Quit();
    }
    void Reset(){
        savedSpeed=savedSpin=Vector3.Zero;
        compass.Visible=turning=false;
        footprint.Visible=false;guidance.Text="";
        ClearRacks();
        dailyPay=shiftPay=newBadges=0;orderAccepted=false;
        PrepareOrder();
        ResetDrive();
        ResetMission();
        locked=false;
        SelectJob(job);
        done=held=toggle=false; elapsed=settled=resetTimer=0;reach=1.65f;
        player.Position=V(0,.03f,5);player.Rotation=player.Velocity=Vector3.Zero;
        cam.Rotation=V(-.53f,0,0);
        box.Position=V(0,.33f,3.25f);box.Rotation=box.LinearVelocity=box.AngularVelocity=Vector3.Zero;
        box.Sleeping=false;box.GravityScale=1;
    }
    bool Paused=>manual.Visible || confirm.Visible || profiles.Visible || keyboard.Visible || menu.Visible || garage.Visible || options.Visible || receipt.Visible || book.Visible;
    public override void _ExitTree()=>Input.JoyConnectionChanged-=PadConnection;
    public override void _Input(InputEvent e){
        if(testing)return;
        if(e is InputEventJoypadButton shoulder && ShoulderShortcut(shoulder))return;
        bool controllerEvent=e is InputEventJoypadButton;
        if(e is InputEventJoypadButton button && button.Pressed){
            if(Paused && button.ButtonIndex==JoyButton.B)resetBlocked=true;
            pad=button.Device;
            InputHints(true);
            e=new InputEventKey{Pressed=true,Keycode=PadKey(button.ButtonIndex)};
        }else if(e is InputEventJoypadMotion axis && DeadZone(axis.AxisValue,axis.Axis)!=0){
            pad=axis.Device;
            InputHints(true);
        }else if(e is InputEventKey || e is InputEventMouseButton || e is InputEventMouseMotion mouse && mouse.Relative.Length()>2)
            InputHints(false);
        if(e is InputEventKey k && k.Pressed && !k.Echo){
            if(keyboard.Visible){
                if(!controllerEvent)BindingKey(picking?Physical(k):k.Keycode);
                else if(k.Keycode==Key.Escape)BindingKey(Key.Escape);
                return;
            }
            if(k.Keycode==Key.F11){
                fullscreen=!fullscreen;
                ApplyPreferences();
                SaveCareer();
                if(options.Visible)ShowOptions();
                return;
            }
            if(Paused){
                if(k.Keycode==Key.R)resetBlocked=true;
                MenuKey(k.Keycode);return;
            }
            if(k.Keycode==Key.Escape){OpenMenu(false);return;}
            if(k.Keycode==Key.F1){OpenHandbook();return;}
            var command=controllerEvent?k.Keycode:GameplayKey(k);
            if(!Paused && !done){
                if(!locked && !FixedJob){
                    if(command==Key.Key1)SelectJob(0);
                    if(command==Key.Key2)SelectJob(1);
                    if(command==Key.Key3)SelectJob(2);
                    if(command==Key.Key4)SelectJob(3);
                    if(command==Key.U)Upgrade();
                }
                ChooseNext(command);
                if(command==Key.F && !driving)turning=!turning;
                if(command==Key.G)RequestNext();
                if(command==Key.C && driving) hood=!hood;
                if(command==Key.Tab && driving)SwitchMap();
                if(command==Key.H && driving)SwitchPace();
                if(command==Key.Q && !driving && settled>.65f) Tie(!tied);
                if(command==Key.E && !driving)toggle=true;
            }
            if(command==Key.Enter && done){Reset();OpenMenu(true);}
        }
        if(driving || done || Paused)return;
        if(e is InputEventMouseButton b && b.Pressed){
            if(b.ButtonIndex==MouseButton.Left)toggle=true;
            if(b.ButtonIndex==MouseButton.WheelUp)reach=Mathf.Min(2.4f,reach+.13f);
            if(b.ButtonIndex==MouseButton.WheelDown)reach=Mathf.Max(.85f,reach-.13f);
        }
        if(!Paused && e is InputEventMouseMotion m){
            if(m.Relative.Length()>1)turning=false;
            if(held && Input.IsMouseButtonPressed(MouseButton.Right)){
                box.AngularVelocity=Vector3.Up*Mathf.Clamp(-m.Relative.X*.45f,-5,5);return;
            }
            player.RotateY(-m.Relative.X*.0026f*LookScale);
            cam.Rotation=V(Mathf.Clamp(cam.Rotation.X-m.Relative.Y*.0026f*LookScale*Vertical,-1.5f,1.45f),0,0);
        }
    }
    readonly PhysicsRayQueryParameters3D aimRay=new();
    Godot.Collections.Dictionary Ray(Vector3 origin,Vector3 end,uint mask){
        aimRay.From=origin;
        aimRay.To=end;
        aimRay.CollisionMask=mask;
        return GetWorld3D().DirectSpaceState.IntersectRay(aimRay);
    }
    bool Target(){
        using var hit=Ray(cam.GlobalPosition,cam.GlobalPosition-cam.GlobalBasis.Z*3,3);
        return hit.Count>0 && hit["collider"].AsGodotObject()==box;
    }
    void Grip(bool take){
        Play(Effect.Cardboard);
        if(take)locked=true;
        turning=false;
        held=take;box.Sleeping=false;box.GravityScale=held?0:1;
        box.LinearVelocity=box.AngularVelocity=Vector3.Zero;
    }
    void Carry(){
        var origin=cam.GlobalPosition;
        var dir=-cam.GlobalBasis.Z;
        using var hit=Ray(origin,origin+dir*(reach+.45f),1);
        float available=hit.Count==0?reach:origin.DistanceTo(hit["position"].AsVector3())-.43f;
        var destination=origin+dir*Mathf.Max(.04f,available);
        // Keep movement in the physics solver, including while the player turns.
        box.LinearVelocity=((destination-box.Position)*14).LimitLength(7);
        if(origin.DistanceTo(box.Position)>3.3f)Grip(false);
    }
    int KeyDown(Key k)=>!testing && Input.IsPhysicalKeyPressed(Bound(k))?1:0;
    public override void _PhysicsProcess(double delta){
        EngineSound();
        float dt=(float)delta;
        if(Paused){if(!box.Freeze){savedSpeed=box.LinearVelocity;savedSpin=box.AngularVelocity;box.Freeze=true;}return;}
        if(box.Freeze && !tied){box.Freeze=false;box.LinearVelocity=savedSpeed;box.AngularVelocity=savedSpin;}
        bool resetting=KeyDown(Key.R)>0 || Pressed(JoyButton.B);
        if(!resetting)resetBlocked=false;
        resetTimer=resetting && !resetBlocked?resetTimer+dt:0;
        if(resetTimer>.8f || box.Position.Y < -4){
            resetBlocked=resetting;
            Reset();
        }
        if(testing)TestStep();
        if(done || lost)return;
        elapsed+=dt;
        if(driving){Drive(dt);return;}
        ShowContract();
        objective.Text=GoalText();
        if(pad>=0)PadLook(dt);
        FaceGoal(dt);
        var move=V(KeyDown(Key.D)-KeyDown(Key.A)+Axis(JoyAxis.LeftX),0,KeyDown(Key.S)-KeyDown(Key.W)+Axis(JoyAxis.LeftY));
        if(testing)move=TestMove();
        var vel=player.Basis*move.LimitLength(1)*(held?2.6f:4);
        vel.Y=player.IsOnFloor()?-.2f:player.Velocity.Y-18*dt;
        player.Velocity=vel;player.MoveAndSlide();
        bool focus=!held && Target();
        if(toggle){
            toggle=false;
            if(ReadyToLeave && settled>.65f && player.Position.DistanceTo(truck.Position)<4.6f){StartDrive();return;}
            if(!tied && (held||focus))Grip(!held);
        }
        if(held)Carry();
        bool loaded=OnBed();
        settled=loaded?settled+dt:0;
        title.Text=L($"ONE MORE BOX!     /     01     •     Koliyi kamyonete yükle     /     {elapsed:0.0} sn",$"ONE MORE BOX!     /     01     •     Load the truck     /     {elapsed:0.0} s");
        hint.Text=held?L("Kapıdan geç ve koliyi yeşil zemine bırak","Go through the doorway and drop the box onto the green bed"):focus?L("E   •   Koliyi al","E   •   Pick up"):L("Koliye yaklaş ve ortadaki noktayı üzerine getir","Move closer and aim the dot at the box");
        if(packed>0 && !held && !focus && box.Position.Z>0)
            hint.Text=L($"Depodan {Count}. koliyi getir   •   {packed} koli kasada",$"Collect box {Count} from the depot   •   Loaded {packed}");
        Guide(focus,loaded);
        UpdateCompass(focus,loaded);
        if(settled>.65f){
            title.Text=L($"02   /   {Count} koli yüklendi    •    ",$"02   /   Boxes loaded {Count}    •    ")+(tied?L("Kayış bağlı","Strapped"):L("Koli serbest","Loose"));
            hint.Text=player.Position.DistanceTo(truck.Position)<4.6f?L("Q   Kayış tak / çıkar       •       E   Direksiyona geç","Q   Toggle strap       •       E   Drive"):L("Kamyonete yaklaş","Move closer to the truck");
        }
        if(CanAdd && !FixedJob)guidance.Text=NextBoxHint();
        if(Market && !FixedJob){
            title.Text=L($"Pazar   /   {Count} • 3   /   {JobName}",$"Market   /   {Count} • 3   /   {JobName}");
            if(!ReadyToLeave && settled>.65f)hint.Text=tied?
                (usingPad?"Y":Shortcut(Key.G))+L("   •   Sıradaki koliyi iste","   •   Request the next box"):
                L("Q   •   Yeni koli için kayışı bağla","Q   •   Strap this box to request the next");
        }
        if(FixedJob){
            title.Text=$"{(daily?DailyName:ShiftNumber)}    /    {RouteName}    /    {Count} • {Needed}    /    {JobName}";
            if(!ReadyToLeave && settled>.65f)hint.Text=tied?
                (usingPad?"Y":Shortcut(Key.G))+L("   •   Sıradaki koliyi iste","   •   Request the next box"):
                L("Q   •   Yeni koli için önce kayışı bağla","Q   •   Strap this box before requesting the next");
        }
        if(resetTimer>0)hint.Text=L("Başa dönülüyor…","Resetting…");
        if(usingPad || Bound(Key.E)!=Key.E || Bound(Key.Q)!=Key.Q)
            hint.Text=hint.Text.Replace("E   ","{grab}   ").Replace("Q   ",(usingPad?"X":Shortcut(Key.Q))+"   ").Replace("{grab}",usingPad?"A":Shortcut(Key.E));
    }
}
