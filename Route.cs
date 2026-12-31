using Godot;

public partial class Main
{
    AnimatableBody3D truck;
    readonly Camera3D chase=new();
    readonly Label keys=new();
    readonly Label reticle=new();
    readonly Node3D strap=new();
    bool driving,hood,tied,lost;
    Vector3 savedSpeed,savedSpin;
    Transform3D mount;
    float speed,yaw,parkTime;
    int condition;
    float impactTime;
    string impact;
    static int Damage(float velocity,bool secured){
        int excess=Mathf.CeilToInt(Mathf.Abs(velocity)*3.6f-15);
        return Mathf.Max(0,excess)*(secured?1:2);
    }
    static readonly float[] Humps={-24,-46};
    Label3D dockSign;
    void UpdateDockSign()=>dockSign.Text=L("TESLİMAT","DELIVERY")+(Market?"   /   03":"   /   01");
    void BuildRoute(){
        AddChild(town);
        AddChild(dock);
        BuildCoast();
        var world=town;
        AddChild(chase);
        CreateStrap();
        Block(world,V(0,-.15f,-44),V(24,.3f,64),"485867",true);
        Block(world,V(0,1,-76),V(24,2,.3f),"176660",true);
        for(int side=-1;side<=1;side+=2){
            Block(world,V(side*6,.2f,-44),V(.4f,.4f,64),"f6dab3",true);
            Block(world,V(side*5.4f,.015f,-44),V(.12f,.02f,64),"fffbe2");
            for(int j=0;j<10;j++){
                float z=-17-6*j, h=3+(j*7+side+2)%5;
                Block(world,V(side*10,h/2,z),V(5,h,5.6f),j%2==0?"d97851":"73b7b3",true);
                Block(world,V(side*7.46f,1.6f,z),V(.14f,2.9f,3.8f),"243848");
                Block(world,V(side*7.25f,3.15f,z),V(.65f,.2f,4.1f),"ffbb41");
                Block(world,V(side*3,.012f,z),V(.12f,.018f,2.8f),"f9e2b4");
            }
            Block(dock,V(side*3.6f,2,-68),V(.28f,4,.28f),"164941");
        }
        MarkBumps(town,Humps);
        Block(dock,V(0,.018f,-63),V(6,.03f,8),"30be88");
        Block(dock,V(0,4,-68),V(7.5f,1,.35f),"164941");
        dockSign=Sign(dock,"TESLİMAT   /   01",V(0,4,-67.8f),.009f);
        Localize(UpdateDockSign);
        for(int j=0;j<5;j++)Block(dock,V(0,.018f,-55-j*.45f),V(5,.02f,.2f),"fff0cf");
    }
    void MarkBumps(Node3D world,float[] bumps){
        foreach(float z in bumps){
            float x=world==forest?Bend(z):0;
            for(int n=-5;n<=5;n++)Block(world,V(x+n,.035f,z),V(1,.07f,2.8f),n%2==0?"ffb429":"192331");
            float signX=world==forest?Bend(z+3):0;
            var post=V(signX+5.53f,1.56f,z+3);
            Block(world,post,V(1.59f,.7f,.09f),"183343");
            Block(world,post-V(0,.96f,0),V(.09f,1.25f,.09f),"25394a");
            Sign(world,"YAVAŞ",post+V(0,0,.06f),.006f,"ffdf68");
        }
    }
    void CreateStrap(){
        AddChild(strap);
        Block(strap,V(0,.32f,0),V(.7f,.04f,.11f),"ec3441");
        foreach(int side in new[]{-1,1})Block(strap,V(.335f*side,0,0),V(.04f,.65f,.11f),"ec3441");
    }
    void Tie(bool on){
        if(on){Play(Effect.Buckle);nextJob=job;}
        tied=strap.Visible=box.Freeze=on;
        if(on){mount=truck.GlobalTransform.AffineInverse()*box.GlobalTransform;strap.GlobalTransform=box.GlobalTransform;}
        else{box.Sleeping=false;box.LinearVelocity=box.AngularVelocity=Vector3.Zero;}
    }
    void ResetDrive(){
        ToggleDash(false);
        reticle.Visible=true;
        condition=100;
        strapHealth=100;
        impactTime=collisionCooldown=0;
        driving=hood=lost=false;speed=yaw=parkTime=0;
        UpdateKeys();
        truck.Position=V(0,0,-6);truck.Rotation=Vector3.Zero;
        Tie(false);cam.Current=true;
        roll=0;AnimateTruck(0,0,false);
    }
    void StartDrive(){
        compass.Visible=turning=false;
        guidance.Text="";
        RememberLoad();
        PlanMap();
        BeginPace();
        ToggleDash(true);
        reticle.Visible=false;
        driving=true;chase.Current=true;
        UpdateKeys();
        Follow();
    }
    void Follow(){
        if(hood && speed<-.05f){
            chase.Position=truck.ToGlobal(V(0,2.45f,-.8f));
            chase.LookAt(truck.ToGlobal(V(0,.4f,5)),Vector3.Up);
            return;
        }
        chase.Position=truck.ToGlobal(hood?V(0,2.42f,-2.4f):V(0,4.3f,Mathf.Min(7.5f,-truck.Position.Z-.5f)));
        float centerX=CenterAt(chase.Position.Z);
        chase.Position=V(Mathf.Clamp(chase.Position.X,centerX-5.55f,centerX+5.55f),chase.Position.Y,
            Mathf.Clamp(chase.Position.Z,Destination-11,-.5f));
        chase.LookAt(truck.ToGlobal(hood?V(0,1,-13):V(0,.8f,-2)),Vector3.Up);
    }
    float NextSpeed(float current,float gas,bool brake,bool slow,float dt){
        if(brake)return Mathf.MoveToward(current,0,dt*BrakeRate);
        float target=gas*(gas>0?12:5);
        if(slow)target=Mathf.Clamp(target,-3,3);
        float rate=slow && Mathf.Abs(current)>3?(rain?4:6):gas==0?2:4;
        return Mathf.MoveToward(current,target,dt*rate);
    }
    void Drive(float dt){
        float gas=Mathf.Clamp(KeyDown(Key.W)-KeyDown(Key.S)+Axis(JoyAxis.TriggerRight)-Axis(JoyAxis.TriggerLeft),-1,1);
        float steer=Mathf.Clamp(KeyDown(Key.A)-KeyDown(Key.D)-Axis(JoyAxis.LeftX),-1,1);
        bool brake=KeyDown(Key.Space)>0 || Pressed(JoyButton.A);
        if(testing){
            gas=truck.Position.Z>(run==2?-62:-58)?1:0;
            if(run==3)gas=truck.Position.Z>(stamped?Destination+1:TollZ+1)?.25f:0;
            if(run==6)gas=PortTestGas();
            if(run==7){
                gas=truck.Position.Z>Destination+1?.32f:0;
                steer=TestForestSteer();
            }else steer=0;
            brake=gas==0;
            if(run is 8 or 9)CityControls(out gas,out steer,out brake);
            if(run==10){
                var goal=Bay;
                float dz=truck.Position.Z-goal.Z;
                steer=Mathf.Clamp((Mathf.Atan2(truck.Position.X-goal.X,Mathf.Max(3,dz))-yaw)*7,-1,1);
                gas=1f/3;
                brake=dz<=StoppingDistance(0)+.25f || unloading>0;
            }
        }
        speed=NextSpeed(speed,gas,brake,(testing && run==2) || KeyDown(Key.Shift)>0 || Pressed(JoyButton.LeftShoulder),dt);
        var pos=Traffic(Advance(truck.Position,steer,dt),dt);
        impactTime-=dt;
        pos.Y=0;
        foreach(float z in Bumps){
            // Charge once when crossing the crest, including in reverse.
            if((truck.Position.Z>z)!=(pos.Z>z)){
                CrossBump(speed);
            }
            float dist=Mathf.Abs(pos.Z-z);
            if(dist<1.7f)pos.Y+=.17f*(1+Mathf.Cos(dist*Mathf.Pi/1.7f));
        }
        AnimateTruck(dt,steer,brake);
        Customs(pos,dt);
        TrackMission(truck.Position,pos,dt);
        SamplePace(truck.Position,pos,dt);
        truck.Rotation=V(0,yaw,0);truck.Position=pos;
        RainPosition();
        if(tied)box.GlobalTransform=strap.GlobalTransform=truck.GlobalTransform*mount;
        Follow();
        var cargo=truck.ToLocal(box.Position);
        if(cargo.Y<.68f || Mathf.Abs(cargo.X)>1.45f || cargo.Z>2.65f){
            lost=true;
            speed=0;
            ShowReceipt();
            return;
        }
        DropOff(pos,dt);
        bool parked=!HasStop && InsideBay(pos,yaw) && Mathf.Abs(speed)<.15f && !lost && cargo.Y<1.45f && cargo.Z<2.4f;
        parkTime=parked?parkTime+dt:0;
        Instruments(dt);
        hint.Text=impactTime>0?impact:
            HasStop && pos.Z-Stalls[unloaded].Z<14?MarketHint():
            Night && System.Array.Exists(Crossings,z=>pos.Z-z is >4.6f and <19f)?L("Kırmızıda dur   •   Forklift geçişi","Stop on red   •   Forklift crossing"):
            Seaside && !stamped && Mathf.Abs(pos.Z-TollZ)<10?L("Turuncu alanda frenle ve 1 saniye bekle","Brake inside the orange zone and stop for 1 second"):
            pos.Z>Bumps[^1]?L("Sarı tümseklerde Shift ile yavaşla   •   Sınır 15 km/sa","Shift to slow down at yellow bumps   •   Limit 15 km/h"):
            ParkingAdvice(pos);
        if(usingPad || Bound(Key.S)!=Key.S || Bound(Key.Shift)!=Key.Shift){
            string reverse=usingPad?"LT":Shortcut(Key.S);
            hint.Text=hint.Text.Replace("Shift","{slow}").Replace("S ile",reverse+" ile").Replace("S to reverse",reverse+" to reverse").Replace("{slow}",usingPad?"LB":Shortcut(Key.Shift));
        }
        if(parkTime>.8f){
            done=true;speed=0;
            ToggleDash(false);
            FinishMission();
            Play(Effect.Receipt);
            SettleOrder();
            SettleDaily();
            int earned=TotalEarned;
            cash+=earned;
            TrackCareer(earned);
            SaveCareer();
            ShowReceipt();
        }
    }
}
