using Godot;

public partial class Main
{
    int pad=-1;
    bool usingPad;
    int deadPercent=18,vibration=50,shoulderDevice=-1;
    bool ShoulderShortcut(InputEventJoypadButton e){
        if(e.ButtonIndex==JoyButton.LeftShoulder){
            if(e.Pressed && menu.Visible && briefing){
                pad=shoulderDevice=e.Device;
                InputHints(true);
                return true;
            }
            if(!e.Pressed && shoulderDevice==e.Device){
                shoulderDevice=-1;
                if(menu.Visible && briefing)MenuKey(PadKey(JoyButton.LeftShoulder));
                return true;
            }
        }
        if(e.Pressed)shoulderDevice=-1;
        return false;
    }
    void Vibrate(Effect effect){
        if(!usingPad || vibration<=0 || pad<0 || testing || uiTesting || IsPreview)return;
        (float weak,float strong,float seconds)=effect switch{
            Effect.Buckle=>(.35f,.08f,.085f),
            Effect.Bump=>(.22f,Mathf.Clamp(Mathf.Abs(speed)*.08f,.12f,.9f),.14f),
            Effect.Snap=>(.95f,.85f,.32f),
            _=>(0f,0f,0f)
        };
        if(seconds>0)Input.StartJoyVibration(pad,weak*vibration*.01f,strong*vibration*.01f,seconds);
    }
    float DeadZone(float value,JoyAxis axis=JoyAxis.LeftX){
        float zone=axis is JoyAxis.TriggerLeft or JoyAxis.TriggerRight?.06f:deadPercent*.01f;
        float magnitude=Mathf.Clamp((Mathf.Abs(value)-zone)/(1-zone),0,1);
        return Mathf.Sign(value)*magnitude;
    }
    float Axis(JoyAxis axis)=>pad<0 || testing?0:DeadZone(Input.GetJoyAxis(pad,axis),axis);
    bool Pressed(JoyButton b)=>pad>=0 && !testing && Input.IsJoyButtonPressed(pad,b);
    void InputHints(bool controller){
        if(usingPad==controller)return;
        usingPad=controller;
        if(manual.Visible)ShowPage();
        else if(confirm.Visible)ConfirmHints();
        else if(receipt.Visible)ReceiptHints();
        else if(profiles.Visible)RefreshSlots();
        else if(garage.Visible)RefreshPaint();
        else if(Paused)RefreshMenu();
        UpdateKeys();
    }
    void UpdateKeys(){
        keys.Text=usingPad?
            driving?L("RT / LT  Gaz ve geri     LS  Yön     LB  Yavaş     A  Fren     Y  Kamera     B  Sıfırla","RT / LT  Drive / Reverse     LS  Steer     LB  Slow     A  Brake     Y  Camera     B  Reset"):
            L("LS  Yürü     RS  Bak     A  Al / Bırak     LB / RB  Mesafe     X + RS  Döndür     B  Sıfırla     Start  Mola","LS  Walk     RS  Look     A  Grab / Drop     LB / RB  Reach     X + RS  Rotate     B  Reset     Start  Pause"):
            driving?L($"{Shortcut(Key.W)} {Shortcut(Key.S)}  Gaz • Geri     {Shortcut(Key.A)} {Shortcut(Key.D)}  Yön     {Shortcut(Key.Shift)}  Yavaş     {Shortcut(Key.Space)}  Fren     {Shortcut(Key.C)}  Kamera     {Shortcut(Key.R)}  Sıfırla",
                $"{Shortcut(Key.W)} {Shortcut(Key.S)}  Drive / Reverse     {Shortcut(Key.A)} {Shortcut(Key.D)}  Steer     {Shortcut(Key.Shift)}  Slow     {Shortcut(Key.Space)}  Brake     {Shortcut(Key.C)}  Camera     {Shortcut(Key.R)}  Reset"):
            L($"{MoveKeys}  Yürü     {Shortcut(Key.E)} / Sol tık  Al • Bırak     Sağ tuş + fare  Döndür     Tekerlek  Mesafe     {Shortcut(Key.R)}  Sıfırla     Esc  Mola",
                $"{MoveKeys}  Walk     {Shortcut(Key.E)} / Left click  Grab • Drop     Right drag  Rotate     Wheel  Reach     Hold {Shortcut(Key.R)}  Reset     Esc  Pause");
    }
    void PadConnection(long device,bool connected){
        if(connected || device!=pad)return;
        shoulderDevice=pad=-1;
        if(usingPad && !Paused)OpenMenu(false);
        InputHints(false);
    }
    Key PadKey(JoyButton b){
        if(Paused){
            if(manual.Visible)return b switch{
                JoyButton.B or JoyButton.Back=>Key.Escape,JoyButton.A=>Key.Enter,
                JoyButton.DpadLeft or JoyButton.LeftShoulder=>Key.Left,
                JoyButton.DpadRight or JoyButton.RightShoulder=>Key.Right,_=>Key.None
            };
            if(confirm.Visible)return b switch{JoyButton.B=>Key.Escape,JoyButton.A=>Key.Enter,_=>Key.None};
            return b switch{
                JoyButton.DpadUp when profiles.Visible=>Key.Up,
                JoyButton.DpadDown when profiles.Visible=>Key.Down,
                JoyButton.B when profiles.Visible=>Key.Escape,
                JoyButton.DpadDown when menu.Visible && briefing=>Key.P,
                JoyButton.B when keyboard.Visible=>Key.Escape,
                JoyButton.Y when garage.Visible=>Key.Tab,
                JoyButton.B when book.Visible=>Key.Escape,
                JoyButton.DpadUp when !options.Visible=>Key.Tab,
                JoyButton.Y when briefing && menu.Visible && Pressed(JoyButton.LeftShoulder)=>Key.J,
                JoyButton.Y when receipt.Visible=>Key.R,
                JoyButton.B when receipt.Visible=>Key.Escape,
                JoyButton.Back=>Key.F2,
                JoyButton.RightStick when briefing=>Key.V,
                JoyButton.LeftStick when briefing=>Key.T,
                JoyButton.DpadUp when options.Visible=>Key.Up,
                JoyButton.DpadDown when options.Visible=>Key.Down,
                JoyButton.B when options.Visible=>Key.Escape,
                JoyButton.X when briefing=>Key.G,
                JoyButton.X when menu.Visible=>Key.F1,
                JoyButton.B when garage.Visible=>Key.Escape,
                JoyButton.A or JoyButton.Start=>Key.Enter,
                JoyButton.B=>Key.Escape,
                JoyButton.Y when !briefing=>Key.B,
                JoyButton.Y=>Key.U,
                JoyButton.DpadLeft=>Key.Left,
                JoyButton.DpadRight=>Key.Right,
                JoyButton.LeftShoulder=>(Key)((long)Key.Key1+(job+Jobs.Length-1)%Jobs.Length),
                JoyButton.RightShoulder or JoyButton.DpadDown=>(Key)((long)Key.Key1+(job+1)%Jobs.Length),
                _=>Key.None
            };
        }
        return b switch{
            JoyButton.Start=>Key.Escape,
            JoyButton.Back=>Key.F1,
            JoyButton.RightStick when !driving=>Key.F,
            JoyButton.DpadUp when driving=>Key.Tab,
            JoyButton.DpadDown when driving=>Key.H,
            JoyButton.DpadLeft when CanAdd=>Key.Left,
            JoyButton.DpadRight when CanAdd=>Key.Right,
            JoyButton.A when done=>Key.Enter,
            JoyButton.A when !driving=>Key.E,
            JoyButton.X when !held=>Key.Q,
            JoyButton.Y=>driving?Key.C:Key.G,
            _=>Key.None
        };
    }
    void PadLook(float dt){
        float x=Axis(JoyAxis.RightX),y=Axis(JoyAxis.RightY);
        if(x!=0 || y!=0)turning=false;
        if(held && Pressed(JoyButton.X))box.AngularVelocity=Vector3.Up*(-4*x);
        else{
            player.RotateY(-x*dt*2.65f*LookScale);
            cam.Rotation=V(Mathf.Clamp(cam.Rotation.X-y*dt*2*LookScale*Vertical,-1.5f,1.45f),0,0);
        }
        float adjust=(Pressed(JoyButton.RightShoulder)?1:0)-(Pressed(JoyButton.LeftShoulder)?1:0);
        reach=Mathf.Clamp(reach+adjust*dt,.85f,2.4f);
    }
}
