using Godot;

public partial class Main
{
    static Vector3 V(float x,float y,float z)=>new(x,y,z);
    static StandardMaterial3D Paint(string color)=>new(){AlbedoColor=new Color(color),Roughness=.83f};
    MeshInstance3D Block(Node3D parent,Vector3 p,Vector3 size,string color,bool solid=false)
    {
        var m=new MeshInstance3D{Mesh=new BoxMesh{Size=size,Material=Paint(color)},Position=p};
        parent.AddChild(m);
        if(solid) parent.AddChild(new CollisionShape3D{Shape=new BoxShape3D{Size=size},Position=p});
        return m;
    }
    void Sign(Node3D parent,string words,Vector3 pos,float scale,string ink="ffffff")
    {
        parent.AddChild(new Label3D{Text=words,Position=pos,FontSize=64,PixelSize=scale,OutlineSize=0,Modulate=new Color(ink)});
    }
    void Yard()
    {
        var world=new StaticBody3D{Name="Garage"};
        AddChild(world);
        void Wall(Vector3 p,Vector3 size,string c)=>Block(world,p,size,c,true);
        const string teal="126566", cream="ffe5ae", ink="23344a",gold="ffad26";
        AddChild(new WorldEnvironment{Environment=new Godot.Environment{
            BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new Color("99d5ed"),
            AmbientLightSource=Godot.Environment.AmbientSource.Color,AmbientLightColor=new Color("fff3e8"),AmbientLightEnergy=.56f}});
        AddChild(new DirectionalLight3D{RotationDegrees=V(-48,-32,0),ShadowEnabled=true,LightEnergy=1.05f});
        Wall(V(0,-.15f,0),V(24,.3f,24),"788692");
        Wall(V(0,-.09f,4),V(8,.2f,8),"c29a77");
        Wall(V(0,2,8),V(8,4,.2f),cream);
        Wall(V(0,3.2f,0),V(8,1.6f,.22f),teal);
        Sign(world,"01   /   YÜKLEME",V(0,3,.12f),.006f);
        for(int i=-1;i<=1;i+=2){
            Wall(V(i*4,2,4),V(.2f,4,8),cream);
            Wall(V(i*2.25f,1.2f,0),V(3.5f,2.4f,.22f),cream);
            Wall(V(i*.475f,1.2f,0),V(.05f,2.4f,.28f),teal);
            Block(world,V(i*2.25f,.37f,.12f),V(3.5f,.74f,.03f),teal);
            Wall(V(i*12,1,0),V(.3f,2,24),teal);
            if(i==1)Wall(V(0,1,i*12),V(24,2,.3f),teal);
            for(int j=0;j<6;j++){
                if(i==-1 && j>=2 && j<=4)continue;
                float h=4+(j*7+(i+1))%5;
                Block(world,V((j-3)*5,h/2,i*15),V(4.95f,h,4),j%2==0?"dda07a":"94b2ba");
                for(int k=0;k<3;k++)Block(world,V((j-3)*5+k*1.4f-1.4f,3,i*12.98f),V(.86f,1,.05f),ink);
                Block(world,V(i*1.45f,.016f,-1-j*1.4f),V(.09f,.02f,.85f),cream);
                Block(world,V(i*3.89f,2,1+j*1.2f),V(.05f,3.95f,.09f),teal);
            }
            for(int j=0;j<3;j++){
                Wall(V(i*3,.5f,2+j*1.15f),V(1,1,1),"995334");
                Block(world,V(i*3,1,2+j*1.15f),V(1.02f,.05f,.22f),cream);
            }
        }
        for(int j=0;j<9;j++)Wall(V(3+j*.5f,.065f,-3),V(.5f,.13f,.5f),j%2==0?gold:ink);
        for(int j=0;j<4;j++)Block(world,V(0,.023f,1+j*.78f),V(.11f,.01f,.4f),cream);
        BuildRoute(world);
        truck=new AnimatableBody3D{Name="Truck",Position=V(0,0,-6),SyncToPhysics=false};
        AddChild(truck);
        void Part(Vector3 p,Vector3 size,string c)=>Block(truck,p,size,c,true);
        Part(V(0,.64f,0),V(2.4f,.42f,4.8f),ink);
        Part(V(0,1.55f,-1.65f),V(2.36f,1.4f,1.45f),gold);
        Block(truck,V(0,1.77f,-.91f),V(1.86f,.65f,.05f),ink);
        Sign(truck,"ONE MORE BOX!",V(0,1.77f,-.87f),.0033f);
        Block(truck,V(0,.855f,.76f),V(2.14f,.01f,3.2f),"52edb3");
        
        for(int i=-1;i<=1;i+=2){
            Part(V(i*1.14f,1.08f,.76f),V(.12f,.46f,3.28f),gold);
            Block(truck,V(i*.94f,.65f,2.41f),V(.33f,.18f,.04f),"ff373a");
            for(int j=-1;j<=1;j+=2)
                truck.AddChild(new MeshInstance3D{Position=V(i*1.04f,.43f,j*1.56f),RotationDegrees=V(0,0,90),
                    Mesh=new CylinderMesh{Height=.39f,TopRadius=.43f,BottomRadius=.43f,Material=Paint("192331")}});
        }
        box=new RigidBody3D{Name="Cargo",Mass=6,ContinuousCd=true,CollisionLayer=2,CollisionMask=1,AngularDamp=3};
        AddChild(box);
        Block(box,Vector3.Zero,V(.64f,.6f,.58f),"e58739",true);
        Block(box,Vector3.Zero,V(.105f,.608f,.588f),"ffe09e");
        Block(box,V(-.161f,.04f,.296f),V(.21f,.18f,.008f),"ffefca");
        Sign(box,"↑↑",V(-.161f,.04f,.304f),.002f,ink);
        Sign(box,"01",V(.17f,-.1f,.296f),.002f,ink);
    }
}
