using Godot;
using System.Collections.Generic;

public partial class Main
{
    static Vector3 V(float x,float y,float z)=>new(x,y,z);
    static StandardMaterial3D Paint(string color)=>new(){AlbedoColor=new Color(color),Roughness=.83f};
    // Only share immutable primitives. Lamps and vehicle paint use per-instance overrides.
    readonly Dictionary<(Vector3 Size,string Color),BoxMesh> meshes=new();
    readonly Dictionary<string,StandardMaterial3D> paints=new();
    readonly Dictionary<Vector3,BoxShape3D> shapes=new();
    int blockCount;
    MeshInstance3D Block(Node3D parent,Vector3 p,Vector3 size,string color,bool solid=false)
    {
        blockCount++;
        if(!meshes.TryGetValue((size,color),out var mesh)){
            if(!paints.TryGetValue(color,out var paint))paints[color]=paint=Paint(color);
            meshes[(size,color)]=mesh=new BoxMesh{Size=size,Material=paint};
        }
        var m=new MeshInstance3D{Mesh=mesh,Position=p};
        parent.AddChild(m);
        if(solid){
            if(!shapes.TryGetValue(size,out var shape))shapes[size]=shape=new BoxShape3D{Size=size};
            parent.AddChild(new CollisionShape3D{Shape=shape,Position=p});
        }
        return m;
    }
    Label3D Sign(Node3D parent,string words,Vector3 pos,float scale,string ink="ffffff")
    {
        var sign=new Label3D{Text=words,Position=pos,FontSize=64,PixelSize=scale,OutlineSize=0,Modulate=new Color(ink)};
        parent.AddChild(sign);
        Localize(()=>sign.Text=L(words,EnglishSign(words)));
        return sign;
    }
    StaticBody3D depot;
    void Yard()
    {
        var world=depot=new StaticBody3D{Name="Garage"};
        AddChild(world);
        void Wall(Vector3 p,Vector3 size,string c)=>Block(world,p,size,c,true);
        const string teal="126566", cream="ffe5ae", ink="23344a",gold="ffad26";
        sky.BackgroundMode=Godot.Environment.BGMode.Color;
        sky.AmbientLightSource=Godot.Environment.AmbientSource.Color;
        AddChild(new WorldEnvironment{Environment=sky});
        sun.RotationDegrees=V(-48,-32,0);sun.ShadowEnabled=true;
        AddChild(sun);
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
            for(int line=0;line<6;line++){
                Block(world,V(i*1.52f,.016f,-1-line*1.4f),V(.09f,.02f,.85f),cream);
                Block(world,V(i*3.89f,2,1+line*1.15f),V(.05f,3.95f,.09f),teal);
            }
            for(int j=0;j<6;j++){
                if(i==-1 && j>=2 && j<=4)continue;
                float h=4+(j*7+(i+1))%5;
                Block(world,V((j-3)*5,h/2,i*15),V(4.95f,h,4),j%2==0?"dda07a":"94b2ba");
                for(int k=0;k<3;k++)Block(world,V((j-3)*5+k*1.4f-1.4f,3,i*12.98f),V(.86f,1,.05f),ink);
                Block(world,V((j-3)*5,h+.06f,i*15),V(5,.18f,4.2f),ink);
                Block(world,V((j-3)*5,1.06f,i*12.98f),V(3.4f,2.1f,.08f),teal);
                Block(world,V((j-3)*5,2.22f,i*12.68f),V(3.65f,.13f,.7f),gold);
            }
            for(int j=0;j<3;j++){
                Wall(V(i*3,.5f,2+j*1.15f),V(1,1,1),"995334");
                Block(world,V(i*3,1,2+j*1.15f),V(1.02f,.05f,.22f),cream);
            }
        }
        for(int j=0;j<9;j++)Wall(V(3+j*.5f,.065f,-3),V(.5f,.13f,.5f),j%2==0?gold:ink);
        for(int j=0;j<4;j++)Block(world,V(0,.023f,1+j*.78f),V(.11f,.01f,.4f),cream);
        DecorateYard(world);
        BuildRoute();
        truck=new AnimatableBody3D{Name="Truck",Position=V(0,0,-6),SyncToPhysics=false};
        AddChild(truck);
        void Part(Vector3 p,Vector3 size,string c){
            var mesh=Block(truck,p,size,c,true);
            if(c==gold)mesh.MaterialOverride=enamel;
        }
        Part(V(0,.64f,0),V(2.4f,.42f,4.8f),ink);
        Part(V(0,1.55f,-1.65f),V(2.36f,1.4f,1.45f),gold);
        Block(truck,V(0,1.77f,-.91f),V(1.86f,.65f,.05f),ink);
        Sign(truck,"ONE MORE BOX!",V(0,1.77f,-.87f),.0033f);
        Block(truck,V(0,.855f,.76f),V(2.14f,.01f,3.2f),"52edb3");
        
        for(int i=-1;i<=1;i+=2){
            Part(V(i*1.14f,1.08f,.76f),V(.12f,.46f,3.28f),gold);
        }
        DetailTruck();
        BuildPort();
        box=new RigidBody3D{Name="Cargo",Mass=6,ContinuousCd=true,CollisionLayer=2,CollisionMask=1,AngularDamp=3};
        AddChild(box);
        carton=Block(box,Vector3.Zero,V(.64f,.6f,.58f),"e58739",true);
        Block(box,Vector3.Zero,V(.105f,.608f,.588f),"ffe09e");
        Block(box,V(-.161f,.04f,.296f),V(.21f,.18f,.008f),"ffefca");
        Sign(box,"↑↑",V(-.161f,.04f,.304f),.002f,ink);
    }
}
