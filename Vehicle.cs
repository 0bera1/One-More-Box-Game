using Godot;

public partial class Main
{
    readonly Node3D[] axles=new Node3D[4],wheels=new Node3D[4];
    readonly StandardMaterial3D brakeLight=Paint("a91a23");
    readonly StandardMaterial3D reverseLight=Paint("8294a0");
    float roll;

    void DetailTruck(){
        const string metal="30485c",rubber="15202a",steel="9eb3bb",trim="ffd078";
        Block(truck,V(0,.43f,2.43f),V(2.52f,.13f,.16f),metal);
        Block(truck,V(0,.665f,2.415f),V(.77f,.24f,.04f),"fff5d3");
        Sign(truck,"OMB  01",V(0,.67f,2.449f),.0024f,"202e40");
        Block(truck,V(0,2.265f,-1.65f),V(2.41f,.08f,1.52f),trim);
        Block(truck,V(0,1.77f,-2.39f),V(2.09f,.72f,.035f),"21415a");
        for(int j=-2;j<=2;j++)Block(truck,V(.36f*j,2.32f,-1.68f),V(.065f,.045f,1.13f),"eb8a14");
        for(int side=-1;side<=1;side+=2){
            Block(truck,V(side*1.14f,1.32f,.76f),V(.15f,.055f,3.29f),metal);
            Block(truck,V(side*1.19f,1.77f,-1.65f),V(.04f,.69f,1.08f),"23445c");
            Block(truck,V(side*1.3f,1.67f,-2.07f),V(.27f,.065f,.08f),metal);
            Block(truck,V(side*1.46f,1.78f,-2.07f),V(.21f,.35f,.13f),rubber);
            Block(truck,V(side*1.46f,1.78f,-1.997f),V(.16f,.27f,.026f),"94c7d8");
            Block(truck,V(side*.93f,.66f,2.42f),V(.47f,.23f,.06f),rubber);
            Block(truck,V(side*.99f,.66f,2.46f),V(.26f,.16f,.044f),"a91a23").MaterialOverride=brakeLight;
            Block(truck,V(side*.79f,.66f,2.46f),V(.09f,.16f,.044f),"8294a0").MaterialOverride=reverseLight;
            Block(truck,V(side*.9f,.71f,-2.42f),V(.43f,.2f,.07f),"ffedbf");
            Block(truck,V(side*1.05f,.3f,1.995f),V(.32f,.4f,.04f),rubber);
            for(int axle=0;axle<2;axle++){
                int n=(side+1)+axle;
                axles[n]=new Node3D{Position=V(side*1.04f,.43f,axle==0?-1.56f:1.56f)};
                truck.AddChild(axles[n]);
                var wheel=wheels[n]=new Node3D();
                axles[n].AddChild(wheel);
                void Disc(float x,float radius,float width,string color){
                    wheel.AddChild(new MeshInstance3D{Position=V(side*x,0,0),RotationDegrees=V(0,0,90),
                        Mesh=new CylinderMesh{Height=width,TopRadius=radius,BottomRadius=radius,
                            RadialSegments=20,Material=Paint(color)}});
                }
                Disc(0,.43f,.39f,rubber);
                Disc(.2f,.27f,.045f,steel);
                Disc(.23f,.1f,.04f,metal);
                for(int j=0;j<5;j++){
                    float a=Mathf.Tau*j/5;
                    Block(wheel,V(side*.228f,.175f*Mathf.Sin(a),.175f*Mathf.Cos(a)),V(.022f,.06f,.06f),metal);
                }
            }
        }
    }
    void AnimateTruck(float dt,float steer,bool brake){
        roll=Mathf.Wrap(roll-speed*dt/.43f,-Mathf.Pi,Mathf.Pi);
        for(int i=0;i<wheels.Length;i++){
            wheels[i].Rotation=V(roll,0,0);
            if(i%2==0)axles[i].Rotation=V(0,steer*.42f,0);
        }
        brakeLight.AlbedoColor=new Color(brake?"ff2828":"a91a23");
        reverseLight.AlbedoColor=new Color(speed<-.05f?"fffbe8":"8294a0");
    }
}
