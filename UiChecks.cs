using Godot;
using System.Threading.Tasks;

public partial class Main
{
    // Feed the same viewport event path used by native input and GUI buttons.
    async Task UiTick(){
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    }
    async Task SendUi(InputEvent input){
        if(input is InputEventMouse)GetViewport().PushInput(input,true);
        else Input.ParseInputEvent(input);
        Input.FlushBufferedEvents();
        await UiTick();
    }
    async Task Tap(Key key){
        await SendUi(new InputEventKey{Keycode=key,Pressed=true});
        await SendUi(new InputEventKey{Keycode=key});
    }
    async Task Tap(JoyButton button){
        await SendUi(new InputEventJoypadButton{ButtonIndex=button,Pressed=true});
        await SendUi(new InputEventJoypadButton{ButtonIndex=button});
    }
    async Task ClickUi(Button button){
        var point=button.GetGlobalRect().GetCenter();
        await SendUi(new InputEventMouseMotion{Position=point,GlobalPosition=point});
        await SendUi(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true});
        await SendUi(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left});
    }
    async void RunUiChecks(){
        void Expect(bool ok,string description){
            if(!ok)throw new System.InvalidOperationException(description);
        }
        bool Dispatch()=>menu.Visible && briefing && dispatchView.Current && previewLoad.Visible && !hud.Visible;
        try{
            await UiTick();
            Expect(SavePath==null && Dispatch() && box.Freeze,"isolated dispatch");
            await ClickUi(choices[ColdId]);
            Expect(job==ColdId && coldMarks[5].Visible,"chilled preview");
            await Tap(Key.Key1);
            await ClickUi(choices[^1]);
            Expect(Market && !ReadyToLeave && displayBoxes[2].GetParent<Node3D>().Visible,"preview three-stop route");
            await Tap(Key.Right);
            await Tap(Key.Right);
            Expect(mission==(Mission)1 && Dispatch(),"select route");
            await Tap(JoyButton.RightShoulder);
            Expect(usingPad && job==1,"controller cargo");
            await Tap(JoyButton.X);
            Expect(garage.Visible && showcase.Current && !previewLoad.Visible,"garage camera");
            cash=700;
            await Tap(JoyButton.Y);
            await Tap(JoyButton.DpadRight);
            await Tap(JoyButton.A);
            Expect(workshop && confirmPart && cash==700 && !brakes,"purchase confirmation");
            await Tap(JoyButton.B);
            Expect(!confirmPart && garage.Visible && !brakes,"cancel purchase");
            await ClickUi(applyPaint);
            await ClickUi(applyPaint);
            Expect(brakes && brakeTrim.Visible && cash==100 && applyPaint.Disabled,"buy brakes via mouse");
            await Tap(JoyButton.A);
            await Tap(JoyButton.DpadRight);
            await Tap(JoyButton.A);
            Expect(cash==100 && !dampers && !confirmPart,"duplicate and unaffordable upgrades");
            await Tap(JoyButton.Y);
            await Tap(JoyButton.DpadRight);
            await Tap(JoyButton.B);
            Expect(Dispatch() && !garage.Visible && paintIndex==0,"cancel paint");
            await Tap(Key.F2);
            Expect(options.Visible && !usingPad,"settings");
            await Tap(Key.F4);
            await Tap(Key.Enter);
            await Tap(Key.U);
            Expect(picking && draft[0]==Key.W,"reserved key");
            await Tap(Key.S);
            Expect(!picking && draft[0]==Key.S && draft[1]==Key.W,"swap duplicate");
            await Tap(Key.Escape);
            Expect(options.Visible && Bound(Key.W)==Key.W,"discard remap");
            await Tap(Key.F4);
            await ClickUi(bindingButtons[4]);
            await Tap(Key.Z);
            await Tap(Key.F4);
            Expect(options.Visible && Bound(Key.E)==Key.Z && Shortcut(Key.E)=="Z","apply binding");
            await Tap(JoyButton.DpadUp);
            await Tap(JoyButton.DpadRight);
            Expect(english,"language");
            await Tap(Key.Up);
            await Tap(Key.Up);
            await Tap(Key.Up);
            await Tap(Key.Left);
            Expect(quality==0 && !sun.ShadowEnabled,"low graphics");
            await Tap(Key.Left);
            Expect(quality==2 && sun.ShadowEnabled && sun.DirectionalShadowMaxDistance==100,"high graphics");
            await Tap(Key.Left);
            Expect(quality==1 && sun.ShadowEnabled,"balanced graphics");
            await Tap(JoyButton.B);
            Expect(Dispatch() && !options.Visible,"return from options");
            await Tap(Key.F3);
            Expect(!english && Dispatch(),"language shortcut");
            await Tap(JoyButton.RightStick);
            Expect(onShift && Dispatch(),"shift");
            await Tap(Key.V);
            await Tap(Key.T);
            Expect(rain && !onShift && Dispatch(),"weather");
            await ClickUi(play);
            Expect(!Paused && !box.Freeze && hud.Visible && cam.Current && !previewLoad.Visible && !held,$"mouse start {Paused} {box.Freeze} {hud.Visible} {cam.Current} {previewLoad.Visible} {held} {play.GetGlobalRect()}");
            await Tap(JoyButton.Start);
            Expect(Paused && !briefing && box.Freeze && cam.Current,"pause");
            float stoppedAt=elapsed;
            await Tap(JoyButton.DpadUp);
            Expect(book.Visible,"career");
            await Tap(JoyButton.B);
            Expect(menu.Visible && !briefing && !book.Visible && elapsed==stoppedAt,"return to pause");
            await SendUi(new InputEventJoypadButton{ButtonIndex=JoyButton.B,Pressed=true});
            for(int i=0;i<32;i++)await UiTick();
            Expect(elapsed>stoppedAt+1 && resetTimer==0 && Pressed(JoyButton.B),"held cancel must not reset");
            await SendUi(new InputEventJoypadButton{ButtonIndex=JoyButton.B});
            Expect(!Paused && cam.Current && elapsed>stoppedAt,"resume on foot");
            box.Position=truck.Position+V(0,1.16f,.8f);
            locked=true;
            Tie(true);
            settled=1;
            await Tap(Key.Key3);
            Expect(nextJob==2 && job!=2,"select extra heavy without changing loaded cargo");
            await Tap(JoyButton.DpadRight);
            Expect(nextJob==ColdId,"controller cycle extra cargo");
            await Tap(Key.Key3);
            await Tap(JoyButton.Y);
            Expect(Count==2 && job==2 && Mixed && !tied,"request selected box");
            player.Position=V(0,.03f,-2.8f);
            await Tap(JoyButton.RightStick);
            for(int i=0;i<20;i++)await UiTick();
            Expect(!turning && compass.Visible && Mathf.Abs(bearing)<.01f,"turn toward the door");
            async Task Walk(int ticks){
                await SendUi(new InputEventKey{Keycode=Key.W,PhysicalKeycode=Key.W,Pressed=true});
                for(int i=0;i<ticks;i++)await UiTick();
                await SendUi(new InputEventKey{Keycode=Key.W,PhysicalKeycode=Key.W});
            }
            await Walk(31);
            await Tap(Key.F);
            for(int i=0;i<10;i++)await UiTick();
            await Tap(Key.E);
            Expect(!held,"old grab key inactive");
            await Tap(Key.Z);
            Expect(held,"collect second box from the depot");
            await Tap(Key.F);
            for(int i=0;i<30;i++)await UiTick();
            Expect(held && !turning && Mathf.Abs(bearing)<.02f,"turn carrying cargo");
            await Walk(49);
            Expect(held && footprint.Visible,$"load second box {player.Position} {box.Position}");
            await Tap(Key.Z);
            for(int i=0;i<40;i++)await UiTick();
            await Tap(Key.Q);
            Expect(tied && settled>.65f,$"strap second box {box.Position}");
            await Tap(Key.Z);
            Expect(driving && guidance.Text=="","enter truck clears loading prompt");
            await Tap(Key.F1);
            float stopTime=driveTime;
            Expect(Paused && manual.Visible && page==2 && chase.Current,"driving handbook");
            await Tap(JoyButton.RightShoulder);
            Expect(page==3 && driveTime==stopTime,"page while paused");
            await Tap(JoyButton.B);
            Expect(driving && !Paused && driveTime>stopTime && chase.Current,"resume from help");
            await Tap(JoyButton.DpadDown);
            Expect(!showPace && showMap,"hide best pace");
            await Tap(Key.H);
            Expect(showPace,"restore best pace");
            await Tap(Key.Escape);
            Expect(Paused && chase.Current,"pause driving");
            await ClickUi(play);
            Expect(!Paused && driving && chase.Current && hud.Visible,"resume driving");
            await Tap(JoyButton.Start);
            await Tap(JoyButton.Y);
            Expect(confirm.Visible && !closing && driving,"abandon warning");
            await Tap(JoyButton.B);
            Expect(menu.Visible && !briefing && driving && chase.Current,"cancel abandon");
            await Tap(Key.B);
            await ClickUi(accept);
            Expect(Dispatch() && !driving,"return to dispatch");
            await Tap(JoyButton.B);
            Expect(confirm.Visible && closing,"controller quit warning");
            await Tap(Key.Escape);
            Expect(Dispatch() && !confirm.Visible,"cancel quit");
            await Tap(Key.F4);
            await Tap(Key.Backspace);
            await Tap(Key.F4);
            Expect(Dispatch() && Bound(Key.E)==Key.E,"restore defaults");
            await Tap(JoyButton.DpadDown);
            Expect(profiles.Visible && selectedSlot==0,"profile list");
            await Tap(JoyButton.DpadUp);
            Expect(selectedSlot==2,"profile wrap");
            await Tap(JoyButton.B);
            Expect(Dispatch() && activeSlot==0 && brakes,"cancel slot change");
            await Tap(Key.P);
            await ClickUi(slotButtons[1]);
            Expect(Dispatch() && activeSlot==1 && SavePath==null && cash==0 && !brakes && !rain && !onShift,"new career");
            await ClickUi(helpButton);
            await Tap(Key.Left);
            Expect(page==Pages-1 && manual.Visible,"handbook wrap");
            await Tap(Key.Escape);
            Expect(Dispatch(),"dispatch after help");
            await ClickUi(dailyButton);
            var task=Challenge(Today);
            Expect(daily && mission==task.Trip && job==task.CargoId && Needed==task.Quantity && weatherButton.Disabled,"open daily");
            await Tap(Key.V);await Tap(Key.T);await Tap(Key.Right);await Tap(Key.Key3);
            Expect(daily && mission==task.Trip && job==task.CargoId && rain==DailyWet && !onShift,"daily locked");
            await Tap(Key.J);
            Expect(!daily && !onShift && !rain && !weatherButton.Disabled && mission==Mission.Local,"return to free play");
            int initialJob=job;
            await SendUi(new InputEventJoypadButton{ButtonIndex=JoyButton.LeftShoulder,Pressed=true});
            await Tap(JoyButton.Y);
            await SendUi(new InputEventJoypadButton{ButtonIndex=JoyButton.LeftShoulder});
            Expect(daily && previousJob==initialJob,"daily chord keeps original box");
            await Tap(Key.J);
            await Tap(JoyButton.LeftShoulder);
            Expect(!daily && job==(initialJob+Jobs.Length-1)%Jobs.Length,"shoulder released alone");
            GD.Print("UI TESTS PASSED");
            GetTree().Quit();
        }catch(System.Exception ex){
            GD.PrintErr("UI FAIL ",ex);
            GetTree().Quit(1);
        }
    }
}
