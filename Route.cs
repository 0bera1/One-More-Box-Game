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
    string walkKeys;
    static readonly float[] Humps={-24,-46};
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
        Sign(dock,"TESLİMAT   /   01",V(0,4,-67.8f),.009f);
        for(int j=0;j<5;j++)Block(dock,V(0,.018f,-55-j*.45f),V(5,.02f,.2f),"fff0cf");
    }
    void MarkBumps(Node3D world,float[] bumps){
        foreach(float z in bumps){
            for(int n=-5;n<=5;n++)Block(world,V(n,.035f,z),V(1,.07f,2.8f),n%2==0?"ffb429":"192331");
            Sign(world,"YAVAŞ",V(4.1f,1.55f,z+3),.006f,"ffdf68");
        }
    }
    void CreateStrap(){
        AddChild(strap);
        Block(strap,V(0,.32f,0),V(.7f,.04f,.11f),"ec3441");
        foreach(int side in new[]{-1,1})Block(strap,V(.335f*side,0,0),V(.04f,.65f,.11f),"ec3441");
    }
    void Tie(bool on){
        if(on)Play(Effect.Buckle);
        tied=strap.Visible=box.Freeze=on;
        if(on){mount=truck.GlobalTransform.AffineInverse()*box.GlobalTransform;strap.GlobalTransform=box.GlobalTransform;}
        else{box.Sleeping=false;box.LinearVelocity=box.AngularVelocity=Vector3.Zero;}
    }
    void ResetDrive(){
        reticle.Visible=true;
        condition=100;
        strapHealth=100;
        impactTime=0;
        walkKeys=string.IsNullOrEmpty(walkKeys)?keys.Text:walkKeys;
        driving=hood=lost=false;speed=yaw=parkTime=0;
        UpdateKeys();
        truck.Position=V(0,0,-6);truck.Rotation=Vector3.Zero;
        Tie(false);cam.Current=true;
    }
    void StartDrive(){
        reticle.Visible=false;
        driving=true;chase.Current=true;
        UpdateKeys();
        Follow();
    }
    void Follow(){
        chase.Position=truck.ToGlobal(hood?V(0,2.42f,-2.4f):V(0,4.3f,Mathf.Min(7.5f,-truck.Position.Z-.5f)));
        chase.LookAt(truck.ToGlobal(hood?V(0,1,-13):V(0,.8f,-2)),Vector3.Up);
    }
    void Drive(float dt){
        float gas=Mathf.Clamp(KeyDown(Key.W)-KeyDown(Key.S)+Axis(JoyAxis.TriggerRight)-Axis(JoyAxis.TriggerLeft),-1,1);
        float steer=Mathf.Clamp(KeyDown(Key.A)-KeyDown(Key.D)-Axis(JoyAxis.LeftX),-1,1);
        bool brake=KeyDown(Key.Space)>0 || Pressed(JoyButton.A);
        if(testing){
            gas=truck.Position.Z>(run==2?-62:-58)?1:0;
            if(run==3)gas=truck.Position.Z>(stamped?Destination+1:TollZ+1)?.25f:0;
            brake=gas==0;steer=0;
        }
        speed=Mathf.MoveToward(speed,brake?0:gas*(gas>0?12:5),dt*(brake?14:gas==0?2:4));
        if((testing && run==2) || KeyDown(Key.Shift)>0 || Pressed(JoyButton.LeftShoulder))speed=Mathf.MoveToward(speed,Mathf.Clamp(speed,-3,3),dt*10);
        float turn=Mathf.Clamp(yaw+steer*speed*.17f*dt,-1.32f,1.32f);
        var pos=truck.Position+new Basis(Vector3.Up,turn)*Vector3.Forward*speed*dt;
        float edge=5.8f-1.2f*Mathf.Cos(turn)-2.4f*Mathf.Abs(Mathf.Sin(turn));
        if(Mathf.Abs(pos.X)>edge || pos.Z<Destination-9 || pos.Z> -6){
            speed=0;
            turn=Mathf.MoveToward(yaw,0,dt*2);
            pos=truck.Position;
        }
        yaw=turn;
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
        Customs(pos,dt);
        TrackMission(truck.Position,pos,dt);
        truck.Rotation=V(0,yaw,0);truck.Position=pos;
        if(tied)box.GlobalTransform=strap.GlobalTransform=truck.GlobalTransform*mount;
        Follow();
        var cargo=truck.ToLocal(box.Position);
        if(cargo.Y<.68f || Mathf.Abs(cargo.X)>1.45f || cargo.Z>2.65f)lost=true;
        bool parked=Mathf.Abs(pos.X)<1.6f && Mathf.Abs(pos.Z-Destination)<2.7f && Mathf.Abs(speed)<.15f && !lost && cargo.Y<1.45f && cargo.Z<2.4f;
        parkTime=parked?parkTime+dt:0;
        title.Text=$"03   /   TESLİMAT     {Mathf.Abs(speed)*3.6f:0} km/sa    •    {pos.DistanceTo(V(0,0,Destination)):0} m    •    {(lost?"Kayıp":tied?"Bağlı":"Serbest")}    •    Sağlamlık %{condition}";
        hint.Text=lost?"Koli düştü!    R basılı tutarak tekrar dene":
            impactTime>0?impact:
            Seaside && !stamped && Mathf.Abs(pos.Z-TollZ)<10?"Turuncu alanda frenle ve 1 saniye bekle":
            pos.Z>Bumps[^1]?"Sarı tümseklerde Shift ile yavaşla   •   Sınır 15 km/sa":
            pos.Z<Destination-2.7f?"S ile geri gel":"Yeşil alanı ortala ve frenle";
        if(usingPad)hint.Text=hint.Text.Replace("Shift","LB").Replace("R basılı","B basılı").Replace("S ile","LT ile");
        if(parkTime>.8f){
            done=true;speed=0;
            string grade=condition==100?"KUSURSUZ":condition==0?"KULLANILAMAZ":"HASARLI";
            FinishMission();
            Play(Effect.Receipt);
            int earned=Payment()+Bonus();
            cash+=earned;
            SaveCareer();
            title.Text=$"TESLİM EDİLDİ    /    {grade}    /    %{condition} sağlam    /    +{earned} TL    /    {elapsed:0.0} sn";
        }
    }
}
