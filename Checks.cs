using Godot;
public partial class Main
{
    Vector3 TestMove(){
        int step=run==4?(frame-5052)%370:frame-451;
        return step is >=9 and <188?Vector3.Forward:Vector3.Zero;
    }
    int run;
    long allocatedStart;
    ulong startedUs;
    void BenchStart(){
        allocatedStart=System.GC.GetAllocatedBytesForCurrentThread();
        startedUs=Time.GetTicksUsec();
    }
    void BenchEnd(){
        long bytes=System.GC.GetAllocatedBytesForCurrentThread()-allocatedStart;
        GD.Print($"PROFILE physics: {bytes} managed bytes, {(Time.GetTicksUsec()-startedUs)/1000} ms elapsed");
        GD.Print($"PROFILE {blockCount} blocks, {meshes.Count} shared meshes, {paints.Count} materials, {shapes.Count} shapes");
    }
    float TestForestSteer(){
        float desired=Mathf.Atan2(truck.Position.X-Bend(truck.Position.Z-5),5);
        return Mathf.Clamp((desired-yaw)*9,-1,1);
    }
    void SampleMixedLoad(bool chilled=false){
        SelectJob(chilled?ColdId:1);
        locked=true;
        for(int i=0;i<3;i++){
            box.Position=truck.Position+V(0,1.16f,1.15f);
            settled=1;
            Tie(true);
            if(i==2)break;
            ChooseNext(chilled?Key.Key4:i==0?Key.Key1:Key.Key3);
            RequestNext();
        }
    }
    int startingCash;
    void StartCityTest(Mission route,int id){
        startingCash=cash;
        mission=route;
        rain=route==Mission.Slalom;
        run=id;
        SelectJob(id==8?1:2);
        Reset();
        box.Position=truck.Position+V(0,1.16f,.8f);
        Tie(true);
        StartDrive();
    }
    void CityControls(out float gas,out float steer,out bool brake){
        Vector3 p=truck.Position;
        steer=0;
        float remaining=p.Z-Destination;
        brake=remaining<=StoppingDistance(0)+.25f;
        gas=1;
        if(run==8){
            foreach(float bump in Bumps){
                float d=p.Z-bump;
                if(d<=0)continue;
                if(d<StoppingDistance(4)+.35f && speed>4)brake=true;
                if(d<1)gas=1f/3;
            }
        }else{
            var target=nextGate<Gates.Length?Gates[nextGate]:V(0,0,Destination);
            float desired=Mathf.Atan2(p.X-target.X,Mathf.Max(2,p.Z-target.Z));
            steer=Mathf.Clamp((desired-yaw)*7,-1,1);
            gas=1f/3;
        }
    }
    void CheckCityRun(int bonus,System.Action<bool,string> check){
        GD.Print($"{mission}: {driveTime:0.00}s, {condition}%, {hits} gates, {truck.Position}, {Bonus()} TL bonus");
        check(done && !lost && condition==100 && Bonus()==bonus && bestMs[RecordId]>0,"intact city delivery");
        check(cash-startingCash==Payment()+bonus+RainPay,"city payment");
    }
    float PortTestGas(){
        if(truck.Position.Z<Destination+1)return 0;
        for(int i=0;i<2;i++){
            float d=truck.Position.Z-Crossings[i];
            if(d>4.6f && d<6.5f && cycles[i]%9>2)return 0;
        }
        return .25f;
    }
    void TestStep(){
        frame++;
        if(frame==1400 && run==0){
            if(!done || condition!=42 || cash!=50 || strapHealth!=12){GD.PrintErr($"FAIL tied {condition} {cash} {strapHealth}");GetTree().Quit(1);return;}
            GD.Print("PASS tied delivery ",truck.Position);
            Reset();run=1;frame=451;
        }
        void Check(bool ok,string label){
            if(!ok){GD.PrintErr($"FAIL {frame} {label} {box.Position} {player.Position}");GetTree().Quit(1);}
        }
        if(frame==1){
            BenchStart();
            Check(InsideBay(V(0,0,Destination),0) && !InsideBay(V(1,0,Destination),1),"parking corners");
            speed=10;yaw=-.8f;
            var slide=Advance(V(HalfRoad-HalfWidth(yaw),0,-20),0,1f/60);
            Check(condition<100 && slide.Z< -20 && speed>0 && slide.X+HalfWidth(yaw)<=HalfRoad+.001f,"barrier slide");
            int after=condition;
            HitBarrier(6);
            Check(condition==after,"impact cooldown");
            speed=-3;
            var reverse=Advance(slide,0,1f/60);
            Check(reverse.X<slide.X && reverse.Z>slide.Z,"reverse off rail");
            ResetDrive();
            var straight=Extent(Basis.Identity);
            var turned=Extent(new Basis(Vector3.Up,Mathf.Pi/4));
            Check(Fits(V(.7f,1.15f,1),straight) && !Fits(V(.7f,1.15f,1),turned),"rotated edge");
            Check(!Fits(V(0,1.15f,2.2f),straight),"rear overhang");
            speed=4;
            AnimateTruck(.1f,1,true);
            Check(roll<0 && axles[0].Rotation.Y>0 && axles[1].Rotation.Y==0,"front steering");
            Check(brakeLight.AlbedoColor.R>.99f,"brake lamps");
            speed=roll=0;AnimateTruck(0,0,false);
            foreach(var sound in sounds.Values){
                var wav=(AudioStreamWav)sound.Stream;
                Check(wav.GetLength()>.05f && System.Array.Exists(wav.Data,b=>b!=0),"sound data");
            }
            volume=100;MenuKey(Key.M);
            Check(volume==0 && sounds[Effect.Engine].VolumeDb<=-79,"mute");
            MenuKey(Key.M);
            Check(DeadZone(.17f)==0 && DeadZone(-1)==-1 && DeadZone(1)==1,"stick dead zone");
            Check(PadKey(JoyButton.A)==Key.E && PadKey(JoyButton.X)==Key.Q,"controller pickup and strap");
            menu.Visible=true;briefing=true;
            Check(PadKey(JoyButton.LeftShoulder)==Key.Key4 && PadKey(JoyButton.Start)==Key.Enter,"controller menu");
            menu.Visible=false;
            Check(Damage(3,false)==0,"safe speed");
            Check(Damage(-5,false)==6 && Damage(5,true)==3,"reverse and strap");
        }
        if(frame<=400){
            int step=frame%20;
            if(step==1){Check(Target(),"pick");toggle=true;}
            if(step==6)box.AngularVelocity=Vector3.Up*2;
            if(step==9){Check(held,"held");toggle=true;}
            if(step==19){Check(!held,"release");if(frame==19)Check(Mathf.Abs(box.Rotation.Y)>.01f,"rotation");}
        }
        if(frame==401){GD.Print("20 pickup/release cycles passed");Reset();}
        if(frame==405){
            player.Position=V(2,.02f,1.1f);cam.Rotation=Vector3.Zero;
            box.Position=V(2,1.56f,.6f);Grip(true);
        }
        if(frame>407 && frame<450)Check(box.Position.Z>.37f,"wall");
        if(frame==450){GD.Print("wall passed");Reset();}
        if(frame==455)toggle=true;
        if(frame==459)cam.Rotation=Vector3.Zero;
        if(frame==640){Check(held && box.Position.Z< -3.9f,"door");toggle=true;}
        if(frame==800){Check(settled>.65f,"load");if(run==0)Tie(true);toggle=true;}
        if(frame==810)Check(driving && dash.Visible && !reticle.Visible && PadKey(JoyButton.Y)==Key.C && PadKey(JoyButton.A)==Key.None,"start and controller driving");
        if(frame==1400 && run==1){
            Check(lost && !done && cash==50 && Payment()==0,"free load");
            GD.Print("Fast unstrapped load lost: ",lost);
            Check(again.Visible && bill[6].Text.Contains("+0 TL"),"failed receipt");
            RetryLoad();
            Check(!lost && !driving && !tied && OnBed() && cash==50,"cargo recovery");
            Reset();run=2;frame=451;
        }
        if(frame==2200){
            if(!done || lost || condition!=100 || cash!=170){
                GD.PrintErr("FAIL slow delivery or payment");GetTree().Quit(1);return;
            }
            GD.Print("Slow unstrapped delivery: ",done);
            Check(!again.Visible && bill[6].Text.Contains("+120 TL"),"paid receipt");
            RetryLoad();Check(done && cash==170,"cannot replay payment");
            Reset();Upgrade();
            Check(!reinforced && cash==170,"insufficient money");
            SelectJob(1);CrossBump(5);
            Check(condition==88 && Payment()==184,"fragile");
            Reset();SelectJob(2);Tie(true);CrossBump(12);CrossBump(12);
            Check(!tied && !box.Freeze && !strap.Visible && strapHealth==0,"strap break");
            Reset();cash=400;Upgrade();Upgrade();
            Check(cash==50 && reinforced,"upgrade once");
            Tie(true);CrossBump(12);CrossBump(12);
            Check(tied && strapHealth==12 && Payment()==75,"reinforced heavy");
        }
        if(frame==2201){
            GD.Print("PASS contracts, payments, strap break and upgrade");
            Check(deliveries==2 && perfect==1 && bestMs[0]>0,"career totals");
            Reset();
            briefing=true;
            MenuKey(Key.Right);
            Check(mission==Mission.Express && !arches.Visible,"express selection");
            driveTime=Deadline;
            Check(Bonus()==90,"exact deadline");
            driveTime+=.01f;
            Check(Bonus()==0,"late");
            MenuKey(Key.Right);
            Check(arches.Visible && driveTime==0,"slalom selection");
            foreach(var gate in Gates){
                TrackMission(gate+Vector3.Back,gate+Vector3.Forward,1);
                TrackMission(gate+Vector3.Forward,gate+Vector3.Back,1);
                TrackMission(gate+Vector3.Back,gate+Vector3.Forward,1);
            }
            Check(hits==3 && Bonus()==135,"no repeat gate bonus");
            FinishMission();
            Check(bestMs[2]==9000,"slalom record");
            condition=99;
            Check(Bonus()==0,"damage cancels bonus");
            ResetMission();
            TrackMission(V(0,0,-17),V(0,0,-19),1);
            Check(nextGate==1 && hits==0,"missed gate");
            testSave="user://check-"+System.Guid.NewGuid().ToString("N")+".cfg";
            MenuKey(Key.F2);
            Check(options.Visible && PadKey(JoyButton.DpadUp)==Key.Up,"options navigation");
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Left);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            MenuKey(Key.Down);MenuKey(Key.Right);
            Check(english && choices[Jobs.Length+(int)Mission.Coast].Text=="Coast" && JobName=="Heavy","English UI");
            MenuKey(Key.Enter);
            english=false;
            sensitivity=100;inverted=fullscreen=false;cap=2;viewAngle=74;quality=1;vibration=deadPercent=0;
            LoadCareer();
            Check(DeadZone(.12f,JoyAxis.TriggerRight)>0 && DeadZone(.12f)==0,"independent trigger input");
            Check(vibration==75 && deadPercent==20 && DeadZone(.19f)==0 && DeadZone(.21f)>0,"pad preferences");
            Check(!options.Visible && english && sensitivity==110 && viewAngle==72 && inverted && fullscreen && cap==3 && quality==2,"preferences reload");
            EnterGarage();
            GarageKey(Key.Left);GarageKey(Key.Enter);
            Check(garage.Visible && paintIndex==0 && trial==5,"locked finish");
            GarageKey(Key.Right);GarageKey(Key.Right);GarageKey(Key.Enter);
            Check(!garage.Visible && paintIndex==1,"finish unlock");
            menu.Visible=false;
            paintIndex=0;
            LoadCareer();
            Check(paintIndex==1,"paint reload");
            cash=71;SaveCareer();
            cash=0;bestMs[2]=0;volume=0;LoadCareer();
            Check(!saveFailed && cash==71 && bestMs[2]==9000 && volume==20,"save reload");
            var backup=new ConfigFile();
            Check(backup.Load(testSave+".bak")==Error.Ok && backup.GetValue("career","cash").AsInt32()==50,"previous save");
            var invalid=new ConfigFile();
            invalid.SetValue("career","cash",-1);
            invalid.Save(testSave);
            LoadCareer();
            Check(!saveFailed && recovered && cash==50 && FileAccess.FileExists(archived),"invalid career rescued");
            DirAccess.RemoveAbsolute(archived);
            cash=71;
            SaveCareer();
            DirAccess.RenameAbsolute(testSave,testSave+".tmp");
            cash=0;LoadCareer();
            Check(!saveFailed && cash==71 && FileAccess.FileExists(testSave),"interrupted write recovery");
            DirAccess.RemoveAbsolute(testSave+".tmp");
            invalid.SetValue("career","cash",91);
            invalid.SetValue("career","version",SaveVersion+1);
            invalid.Save(testSave);
            LoadCareer();SaveCareer();
            Check(saveFailed && backup.Load(testSave)==Error.Ok && backup.GetValue("career","cash").AsInt32()==91,"future save untouched");
            saveFailed=recovered=false;
            DirAccess.RemoveAbsolute(testSave);
            DirAccess.RemoveAbsolute(testSave+".bak");
            invalid.Clear();invalid.SetValue("career","cash",71);invalid.Save(testSave);
            LoadCareer();
            Check(!saveFailed && cash==71 && !reinforced && deliveries==0 && volume==60,"legacy career");
            Check(sensitivity==100 && viewAngle==74 && !fullscreen && !inverted,"legacy preferences");
            UpdateLanguage();
            Check(!english && choices[Jobs.Length+(int)Mission.Coast].Text=="Sahil","Turkish UI restored");
            DirAccess.RemoveAbsolute(testSave);
            testSave=null;
        }
        if(frame==2202){
            GD.Print("PASS mission rules, records, save reload and backup");
            MenuKey(Key.Right);
            Reset();
            Check(Seaside && coast.Visible && town.CollisionLayer==0 && Bonus()==0,"coast setup");
            speed=0;
            Customs(V(0,0,TollZ),.7f);
            Customs(V(0,0,TollZ+6),.5f);
            Check(!stamped && stopTime==0,"continuous stop required");
            box.Position=truck.Position+V(0,1.16f,.8f);
            Tie(true);
            run=3;
            StartDrive();
        }
        if(frame==5050){
            Check(done && !dash.Visible && title.Visible && stamped && Bonus()==170 && cash==421 && bestMs[3]>0,"coastal delivery");
            MenuKey(Key.Right);
            Check(Night && terminal.Visible && !coast.Visible,"night market");
            cycles[0]=6;
            truck.Position=V(0,0,-34.3f);speed=9;
            var blocked=Traffic(V(0,0,-34.45f),1f/60);
            Check(violations==1 && speed==0 && blocked.Z> -34.4f && condition<100 && Bonus()==0,"red signal");
            cycles[0]=2;speed=5;
            var open=Traffic(V(0,0,-34.45f),1f/60);
            Check(open.Z< -34.4f && speed==5,"green signal");
            MenuKey(Key.Right);
            Check(Woodland && forest.Visible && !terminal.Visible,"forest selection");
            MenuKey(Key.Right);
            Check(Market && market.Visible && town.CollisionLayer==0 && Needed==3,"market selection");
            MenuKey(Key.Right);
            Check(mission==Mission.Local && !coast.Visible && town.CollisionLayer==1,"town restored");
        }
        if(frame==5051){
            GD.Print("PASS coast drive, customs and payment");
            Reset();SelectJob(0);
            run=4;
        }
        if(run==4 && frame>=5052){
            int step=(frame-5052)%370;
            if(step==0){
                player.Position=V(0,.03f,5);
                player.Rotation=Vector3.Zero;
                cam.Rotation=V(-.53f,0,0);
            }
            if(step==4)toggle=true;
            if(step==8)cam.Rotation=Vector3.Zero;
            if(step==189 && frame<6162){Check(held && box.Position.Z< -3.9f,"extra carry");toggle=true;}
            if(step==349 && frame<6162){
                Check(settled>.65f,"extra settled");
                Tie(true);
                if(packed<2){
                    int old=packed;
                    RequestNext();RequestNext();
                    Check(packed==old+1 && !tied && !CanAdd && racks[old].Visible,"single stow");
                    Check(!Fits(racks[old].Position,Extent(Basis.Identity)),"rack occupancy");
                }else{
                    RequestNext();
                    Check(Count==3 && tied && Payment()==360 && LoadMass==18,"three boxes");
                    CrossBump(5);
                    Check(!reinforced && strapHealth==86 && Payment()==349,"standard bundle wear and fee");
                    reinforced=true;strapHealth=100;condition=100;
                    CrossBump(5);
                    Check(strapHealth==93 && Payment()==349,"upgraded bundle wear and fee");
                    lost=true;Check(Payment()==0,"bundle loss");
                    Reset();
                    Check(Count==1 && !racks[0].Visible && rackShapes[1].Disabled,"clear cargo");
                    run=5;
                }
            }
        }
        if(frame==6142 && run==5){
            GD.Print("PASS three physical pickups, stowage and risk");
            mission=Mission.Port;
            Reset();
            truck.Position=V(0,0,Crossings[0]);
            cycles[0]=4.2f;
            Traffic(truck.Position,.5f);
            Check(cycles[0]<4.5f,"forklift holds for truck");
            Reset();
            box.Position=truck.Position+V(0,1.16f,.8f);
            Tie(true);run=6;StartDrive();
        }
        if(frame==9360){
            Check(done && !lost && Bonus()==210 && cash==751 && bestMs[4]>0,"night delivery");
        }
        if(frame==9361){
            GD.Print("PASS night delivery, forklift priority and safe crossing bonus");
            testSave="user://shift-"+System.Guid.NewGuid().ToString("N")+".cfg";
            SwitchMode();
            Check(onShift && mission==Mission.Local && job==0 && Needed==1,"shift entry");
            condition=79;done=true;SettleOrder();
            Check(completedOrders==0,"shift minimum");
            condition=80;SettleOrder();SettleOrder();
            Check(completedOrders==1 && shiftPay==0,"shift once");
            Reset();Check(mission==Mission.Express && job==1,"shift second");
            done=true;SettleOrder();SaveCareer();
            onShift=false;completedOrders=0;LoadCareer();Reset();
            Check(onShift && Needed==2 && !ReadyToLeave && Seaside,"resume shift");
            done=true;SettleOrder();Check(completedOrders==2,"insufficient load");
            settled=1;Tie(true);RequestNext();SettleOrder();SettleOrder();
            Check(completedOrders==3 && shiftPay==300,"shift payout");
            SwitchMode();
            Check(!onShift && completedOrders==3 && shiftPay==0,"free mode");
            DirAccess.RemoveAbsolute(testSave);DirAccess.RemoveAbsolute(testSave+".bak");
            testSave=null;
        }
        if(frame==9362){
            GD.Print("PASS shift progression, resume and bonus");
            float BrakeDistance(){
                float v=12,d=0;
                for(int tick=0;tick<120 && v>0;tick++){
                    v=NextSpeed(v,1,true,false,1f/60);
                    d+=v/60;
                }
                return d;
            }
            float dry=BrakeDistance();
            int clearRecord=bestMs[RecordId];
            MenuKey(Key.T);
            float wet=BrakeDistance();
            GD.Print($"Brake distances at 12 m/s: dry {dry:0.00}, rain {wet:0.00}");
            Check(dry>5 && dry<5.1f && wet>7.8f && wet<8.1f,"weather braking");
            Check(rain && RainPay==60 && bestMs[RecordId]==0,"rain bonus and independent record");
            condition=99;Check(RainPay==0,"rain damage cancels bonus");
            MenuKey(Key.T);
            Check(!rain && bestMs[RecordId]==clearRecord,"clear restored");
        }
        if(frame==9363){
            mission=Mission.Forest;
            Reset();
            using(var inputConfig=new ConfigFile()){
                bindings[0]=Key.Up;
                WriteBindings(inputConfig);
                bindings[0]=Key.W;
                ReadBindings(inputConfig);
                Check(Bound(Key.W)==Key.Up,"key binding reload");
                inputConfig.SetValue("controls","S",(long)Key.Up);
                ReadBindings(inputConfig);
                Check(Bound(Key.W)==Key.W && Bound(Key.S)==Key.S,"reject duplicate bindings");
            }
            Check(batches>0 && instances>1000,"static scenery batching");
            Check(RecordId==10 && Bend(-50)>8 && Bend(-110)< -8,"forest geometry");
            rain=true;Check(RecordId==11,"wet forest slot");
            mission=Mission.Coast;Check(RecordId==8,"original wet coast slot");
            mission=Mission.Forest;rain=false;
            box.Position=truck.Position+V(0,1.16f,.8f);
            Tie(true);run=7;StartDrive();
        }
        if(frame==12200){
            Check(done && !lost && condition==100 && Bonus()==240 && bestMs[10]>0,"forest delivery");
            Check(ghosts[10]!=null && ghosts[10].Length>180 && ghosts[11]==null,"dry forest recording");
            Check(!ValidPace(new Vector2[]{new(0,-6),new(float.NaN,-7)},200),"reject invalid sample");
            Check(!ValidPace(new Vector2[]{new(0,-6),new(0,-13)},200),"reject recording jump");
        }
        if(frame==12201){
            Check(MapPoint(9,-50).X>120 && MapPoint(-9,-110).X<50,"map bend alignment");
            Check(MapPoint(0,Destination).Y<MapPoint(0,-6).Y,"map direction");
            SwitchMap();Check(!map.Visible,"hide map");SwitchMap();
            speed=12;float stopping=StoppingDistance(0);rain=true;
            Check(stopping<StoppingDistance(0) && StoppingDistance(0)>StoppingDistance(4),"braking warning");
            rain=false;speed=0;
            Check((badges & 53)==53 && boxesMoved==3 && grossIncome==350+330+420,"milestone counts");
            testSave="user://book-"+System.Guid.NewGuid().ToString("N")+".cfg";
            SaveCareer();badges=boxesMoved=0;grossIncome=0;ghosts[10]=null;LoadCareer();
            Check(ghosts[10]!=null && ghosts[11]==null && PacePosition().Y< -153,"forest recording reloaded");
            driveTime=.3f;
            var midpoint=ghosts[10][1].Lerp(ghosts[10][2],.5f);
            Check(PacePosition().DistanceTo(midpoint)<.001f,"pace interpolation");
            UpdatePace();
            SwitchPace();Check(!pacePanel.Visible,"hide pace");
            SwitchPace();Check(pacePanel.Visible,"show pace");
            DirAccess.RemoveAbsolute(testSave+".bak");
            Check(boxesMoved==3 && grossIncome==350+330+420 && (badges & 53)==53,"career reload");
            MenuKey(Key.Tab);
            Check(book.Visible && times[6,1].Text!="—" && times[6,2].Text=="—","record table");
            LogbookKey(Key.Enter);menu.Visible=false;
            DirAccess.RemoveAbsolute(testSave);testSave=null;
        }
        if(frame==12202){
            GD.Print("PASS forest curves and intact delivery");
            StartCityTest(Mission.Express,8);
        }
        if(frame==13100){
            CheckCityRun(90,Check);
            StartCityTest(Mission.Slalom,9);
        }
        if(frame==14400){
            CheckCityRun(135,Check);
            Check(ghosts[RecordId]!=null && ghosts[2]==null,"rainy slalom trace only");
            Check(hits==3 && nextGate==3 && RainPay==60,"wet slalom gates and rain");
            Check(ParkingView && ParkingPoint(V(0,0,Destination))==BayCenter,"parking coordinates");
            Check(InsideBay(truck.Position,yaw) && !InsideBay(V(1.8f,0,Destination),.3f),"rotated parking bounds");
            truck.Position=V(0,0,-17);speed=12;nextGate=0;
            UpdateMap();
            Check(!ParkingView && nextMarker.Modulate==danger,"braking warning beyond slalom gate");
            mission=Mission.Port;cycles[0]=6;
            truck.Position=V(0,0,Crossings[0]+8);
            UpdateMap();
            Check(nextMarker.Modulate==danger,"brake before red light");
            testSave="user://garage-"+System.Guid.NewGuid().ToString("N")+".cfg";
            Reset();cash=1500;rain=true;
            float stock=BrakeRate;
            Purchase(PartId.Brakes);
            Check(BrakeRate==stock*1.25f && cash==900,"wet upgraded braking");
            Purchase(PartId.Dampers);Purchase(PartId.Dampers);
            Check(cash==0 && dampers && damperTrim.Visible,"install dampers once");
            brakes=dampers=false;cash=10;LoadCareer();
            Check(cash==0 && brakes && dampers && brakeTrim.Visible,"restore upgrades");
            SelectJob(1);
            CrossBump(5.25f);
            Check(condition==88,"damped fragile cargo damage");
            DirAccess.RemoveAbsolute(testSave);
            DirAccess.RemoveAbsolute(testSave+".bak");testSave=null;
            GD.Print("PASS workshop purchases, braking, protection and save");
            mission=Mission.Local;rain=false;Reset();
            SampleMixedLoad();
            Check(Count==3 && Mixed && job==2 && rackJobs[0]==1 && rackJobs[1]==0,"order of mixed cargo");
            Check(LoadMass==22 && GrossFee==510 && LoadFragility==2 && box.Mass==12,"mixed totals");
            Check(Manifest().Contains(JobName) && wrapped[0].MaterialOverride!=carton.MaterialOverride,"manifest and color");
            ChooseNext(Key.Key2);RequestNext();
            Check(Count==3 && job==2,"full truck");
            StartDrive();
            CrossBump(5);
            Check(condition==95 && strapHealth==91 && Payment()==484,"fragile rack affects entire shipment");
            lost=true;
            RetryLoad();
            Check(Mixed && tied && LoadMass==22 && Payment()==510 && OnBed(),"mixed load retry");
            startingCash=cash;
            run=8;
            StartDrive();
        }
        if(frame==15300){
            Check(done && !lost && condition==100 && cash-startingCash==510 && bill[1].Text.Contains(Manifest()),"mixed delivery payment");
            Reset();
            Check(Count==1 && job==1 && !Mixed && GrossFee==210,"restore original contract");
            onShift=true;completedOrders=2;Reset();
            Tie(true);settled=1;
            ChooseNext(Key.Key2);RequestNext();
            Check(job==2 && !Mixed && Count==2 && LoadMass==24,"fixed shift cargo");
            GD.Print("PASS mixed cargo, risk, retry, payment and fixed shift order");
            onShift=false;mission=Mission.Market;Reset();
            Check(!ReadyToLeave && Needed==3 && RecordId==12 && !town.Visible,"market manifest requirement");
            SampleMixedLoad();
            startingCash=cash;
            StartDrive();
            DropOff(Stalls[1],1.1f);Check(unloaded==0,"no out-of-order drops");
            speed=1;DropOff(Stalls[0],1.1f);Check(unloaded==0,"no rolling delivery");
            speed=0;DropOff(Stalls[0],.6f);DropOff(Vector3.Zero,.01f);Check(unloading==0,"stop interrupted");
            DropOff(Stalls[0],1.1f);
            Check(unloaded==1 && RemainingMass==18 && LoadFragility==1 && !racks[0].Visible && received[0].Visible,"unloaded fragile parcel");
            condition=50;
            Check(Payment()==360 && cash==startingCash,"earlier parcel protected, no early payout");
            lost=true;RetryLoad();
            Check(unloaded==0 && racks[0].Visible && !rackShapes[0].Disabled && !received[0].Visible && Payment()==510,"restore partial market route");
            run=10;
            StartDrive();
        }
        if(frame==17400){
            GD.Print($"Market: {driveTime:0.00}s, {unloaded} stalls, {truck.Position}, {RemainingMass} kg final load");
            Check(done && !lost && unloaded==2 && RemainingMass==12 && Bonus()==270 && cash-startingCash==780,"three-stop delivery");
            Check(bestMs[12]>0 && ghosts[12]!=null,"market record");
            testSave="user://profiles-"+System.Guid.NewGuid().ToString("N")+".cfg";
            string first=testSave,second=SlotPath(1),third=SlotPath(2),index=IndexPath;
            int firstCash=cash;
            SaveCareer();
            Check(!saveFailed && ReadActive()==0 && SavePath==first,"legacy profile");
            Check(RememberSlot(1) && ReadActive()==1,"remember slot two");
            SelectSlot(1);
            Check(cash==0 && !brakes && !reinforced && !HasTime(6) && SavePath==second && completedOrders==0,"independent new slot");
            cash=950;SaveCareer();
            Purchase(PartId.Brakes);
            Check(brakes && cash==350 && !dampers,"profile two upgrades");
            SelectSlot(0);
            Check(cash==firstCash && dampers && HasTime(6) && ghosts[12]!=null,"profile one progress restored");
            SelectSlot(1);
            Check(cash==350 && brakes && !dampers && ghosts[12]==null,"profile two progress restored");
            using(var future=new ConfigFile()){
                future.SetValue("career","version",SaveVersion+1);
                future.SetValue("career","cash",9999);
                future.Save(third);
                SlotSummary(2,out bool available);
                Check(!available && cash==350,"future profile blocked");
            }
            foreach(var p in new[]{first,second,second+".bak",third,index})DirAccess.RemoveAbsolute(p);
            testSave=null;
            GD.Print("PASS independent career slots and protected future saves");
            testSave="user://daily-"+System.Guid.NewGuid().ToString("N")+".cfg";
            bool[] seen=new bool[Routes.Length];
            for(int day=21000;day<21007;day++){
                var order=Challenge(day);
                seen[(int)order.Trip]=true;
                Check(order.Quantity is >=1 and <=3 && (order.Trip!=Mission.Market || order.Quantity==3),"daily manifest");
            }
            Check(System.Array.TrueForAll(seen,x=>x),"all routes in weekly rotation");
            onShift=true;completedOrders=1;rain=true;
            ToggleDaily();
            dailyDay=21000;
            while(Challenge(dailyDay).Trip!=Mission.Express)dailyDay++;
            Reset();
            packed=Needed-1;
            if(packed==1)rackJobs[0]=job;
            done=true;driveTime=Deadline+1;
            SettleDaily();
            Check(dailyPay==0 && dailyWins==0,"daily missed deadline");
            driveTime=Deadline;condition=99;SettleDaily();
            Check(dailyPay==0,"daily damaged");
            condition=100;SettleOrder();SettleDaily();SettleDaily();
            Check(dailyPay==250 && dailyWins==1 && completedOrders==1 && shiftPay==0,"one daily reward, no shift credit");
            SaveCareer();
            dailyWins=lastClaimed=dailyPay=0;LoadCareer();ApplyDaily();SettleDaily();
            Check(dailyWins==1 && dailyPay==0 && lastClaimed==dailyDay,"daily duplicate after reload");
            ToggleDaily();
            Check(onShift && mission==Mission.Express && job==1 && rain && !daily,"restore shift and weather");
            DirAccess.RemoveAbsolute(SavePath);testSave=null;
            daily=true;
            dailyDay=21100;
            while(Challenge(dailyDay).Trip!=Mission.Express || !DailyWet || Challenge(dailyDay).Quantity!=2)dailyDay++;
            Reset();
            startingCash=cash;
            for(int i=0;i<2;i++){
                box.Position=truck.Position+V(0,1.16f,1);
                settled=1;
                Tie(true);
                if(i==0)RequestNext();
            }
            run=8;
            StartDrive();
        }
        if(frame==18300){
            GD.Print($"Daily wet express: {driveTime:0.00}s, {condition}%, {dailyPay} TL daily, {TotalEarned} TL total");
            Check(done && !lost && condition==100 && dailyPay==250 && cash-startingCash==GrossFee+90+60+250+ColdPay && dailyWins==2,"full daily route");
            GD.Print("PASS daily rotation, objectives, one-time credit and shift return");
            daily=onShift=rain=false;
            mission=Mission.Market;Reset();
            SampleMixedLoad(true);
            Check(ColdCount==3 && LoadMass==24 && GrossFee==450 && coldMarks[2].Visible,"cold cargo manifest");
            startingCash=cash;run=10;StartDrive();
        }
        if(frame==20400){
            GD.Print($"Chilled market: {deliveredTime[0]:0.00}s / {deliveredTime[1]:0.00}s / {driveTime:0.00}s, {ColdPay} TL cold, {TotalEarned} TL total");
            Check(done && !lost && ColdPay==300 && cash-startingCash==1020 && coldMarks[3].Visible,"three cold premiums");
            driveTime=36.01f;
            Check(ColdPay==200,"late final delivery keeps previous cold payouts");
            deliveredTime[0]=12.01f;
            Check(ColdPay==100,"cold stop deadline independent");
            deliveredAt[1]=79;Check(ColdPay==0,"under 80 percent");
            deliveredAt[1]=80;Check(ColdPay==100,"80 percent boundary");
            lost=true;Check(ColdPay==0,"no early cash on loss");
            BenchEnd();
            GD.Print("ALL TESTS PASSED");
            GetTree().Quit();
        }
    }
}
