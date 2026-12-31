using Godot;

public partial class Main
{
    const int Pages=5;
    readonly CanvasLayer manual=new(){Layer=8};
    readonly Label chapter=new(),pageNumber=new();
    readonly Label[] topic=new Label[5],lesson=new Label[5];
    Button helpButton,manualClose;
    int page;
    bool directHelp;
    void BuildHandbook(){
        AddChild(manual);
        manual.Visible=false;
        var shade=new ColorRect{Color=new Color("081a2bc4")};
        manual.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        manual.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(940,0)};
        var style=new StyleBoxFlat{BgColor=new Color("102f42fc"),BorderColor=amber,BorderWidthTop=6};
        style.SetCornerRadiusAll(15);style.SetContentMarginAll(30);
        panel.AddThemeStyleboxOverride("panel",style);
        center.AddChild(panel);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",12);
        panel.AddChild(stack);
        var head=new HBoxContainer();
        stack.AddChild(head);
        head.AddChild(chapter);
        chapter.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
        chapter.AddThemeFontSizeOverride("font_size",29);
        chapter.Modulate=amber;
        head.AddChild(pageNumber);
        pageNumber.Modulate=mint;
        pageNumber.VerticalAlignment=VerticalAlignment.Center;
        for(int i=0;i<topic.Length;i++){
            stack.AddChild(new HSeparator());
            var row=new HBoxContainer();
            stack.AddChild(row);
            var key=topic[i]=new Label{CustomMinimumSize=new Vector2(210,0),Modulate=mint};
            key.AddThemeFontSizeOverride("font_size",18);
            row.AddChild(key);
            var description=lesson[i]=new Label{
                CustomMinimumSize=new Vector2(640,52),AutowrapMode=TextServer.AutowrapMode.WordSmart,
                VerticalAlignment=VerticalAlignment.Center};
            description.AddThemeFontSizeOverride("font_size",18);
            row.AddChild(description);
        }
        var buttons=new HBoxContainer();
        stack.AddChild(buttons);
        buttons.AddThemeConstantOverride("separation",10);
        var prev=ActionButton(buttons,"",Key.Left);
        var next=ActionButton(buttons,"",Key.Right);
        manualClose=ActionButton(buttons,"",Key.Enter);
        Localize(()=>{
            prev.Text=L("←   Önceki","←   Previous");
            next.Text=L("Sonraki   →","Next   →");
        });
    }
    void OpenHandbook(){
        directHelp=!Paused;
        if(directHelp)OpenMenu(false);
        manual.Visible=true;
        menu.Visible=false;
        page=driving?2:settled>.65f?1:0;
        ShowPage();
    }
    void ShowPage(){
        string K(Key key,string padName)=>usingPad?padName:Shortcut(key);
        void Row(int i,string key,string tr,string en){
            topic[i].Text=key;
            lesson[i].Text=L(tr,en);
        }
        pageNumber.Text=$"0{page+1}   /   0{Pages}";
        manualClose.Text=(usingPad?"A":"Enter")+"   "+(directHelp?L("Devam et","Resume"):L("Geri","Return"));
        switch(page){
        case 0:
            chapter.Text=L("İlk kolini yükle","Load your first box");
            Row(0,usingPad?"LS   /   RS":MoveKeys+"   /   "+L("Fare","Mouse"),"Kolinin yanına yürü. Ortadaki nokta yeşile dönünce alabilirsin.","Walk up to a box. When the dot turns green, you can pick it up.");
            Row(1,K(Key.E,"A"),"Bir kez basıp koliyi al. Başını kaldır, kapının ortasından düz geç.","Press once to pick up. Look up and walk straight through the center of the doorway.");
            Row(2,K(Key.F,"RS"),"Kapıya, koliye ya da kamyonete dön. Oku takip et. Yürümeyi sen kontrol edersin.","Turn toward the doorway, box or truck. Follow the arrow and walk forward yourself.");
            Row(3,usingPad?"LB / RB   •   X + RS":L("Tekerlek / Sağ tuş","Wheel / Right drag"),"Koliyi yaklaştır veya uzaklaştır. Döndürmek için sağ tuşla sürükle ya da X ile sağ çubuğu kullan.","Adjust reach. Rotate by dragging with the right mouse button or holding X and moving the right stick.");
            Row(4,K(Key.E,"A"),"Kasadaki çerçeve yeşil olunca bırak. Koli durana kadar bekle.","Release when the outline on the truck bed turns green. Wait for the box to settle.");
            break;
        case 1:
            chapter.Text=L("Kayış ve ek yük","Straps and extra cargo");
            Row(0,K(Key.Q,"X"),"Kayışı tak veya çıkar. Serbest koli tümseklerde daha fazla hasar alır ve düşebilir.","Toggle the strap. A loose box takes more damage on bumps and can fall off.");
            Row(1,usingPad?"←   →":"1   2   3   4","Serbest oyunda kayışı bağlayınca sıradaki koli türünü seç. Kırılabilir koli tüm yükü hassaslaştırır.","Once strapped in free play, choose the next box type. Fragile cargo doubles damage to the load.");
            Row(2,K(Key.G,"Y"),"Depodan ek koli iste. Soğuk koliyi süre dolmadan en az %80 sağlam teslim et ve 100 TL prim al.","Request an extra box. Deliver chilled boxes at least 80% intact before the timer expires for 100 TL each.");
            Row(3,K(Key.E,"A"),"Gerekli yük hazırsa kamyonetin yanından sürüşe geç. Ekspres süresi şimdi başlar.","When the load is ready, stand near the truck and start driving. The Express timer starts here.");
            Row(4,L("Garaj","Garage"),"Ağır yük kayışı daha hızlı aşındırır. Atölyede güçlü kayış, fren kiti ve amortisör alabilirsin.","Heavier loads wear straps faster. Buy the reinforced strap, brakes and shocks in the workshop.");
            break;
        case 2:
            chapter.Text=L("Sürüş ve park","Driving and parking");
            Row(0,usingPad?"RT / LT   •   LS":MoveKeys,"İleri veya geri giderken yön ver. Direksiyonu bıraktığında kamyonet baktığı yöne gider.","Steer while moving forward or backward. The truck keeps its heading when you release steering.");
            Row(1,K(Key.Shift,"LB"),"Tümseklerden önce yavaşla. Hızı 15 km/sa altında tut. Ağır yükle kayışın gücünü izle.","Slow down before bumps. Stay below 15 km/h. Watch strap strength with heavy loads.");
            Row(2,K(Key.Space,"A"),"Yağmurda erken frenle. Kamyonetin tamamı son yeşil alandayken 0,8 saniye dur.","Brake early in rain. Stop for 0.8 seconds with the entire truck inside the final green bay.");
            Row(3,K(Key.C,"Y"),"Takip ve kaput kamerası arasında geç. Kaput kamerası geri viteste arkayı gösterir.","Switch chase and hood views. Hood view looks back when reversing.");
            Row(4,K(Key.Tab,"↑")+"   /   "+K(Key.H,"↓"),"Haritayı ve rekor takibini açıp kapat. Mor halka en iyi sürüşündeki konumunu gösterir.","Toggle the map and pace display. The purple ring shows your position on your best drive.");
            break;
        case 3:
            chapter.Text=L("Rota primleri   /   Hasarsız teslim et","Route bonuses   /   Deliver intact");
            Row(0,L("Ekspres • 90 TL","Express • 90 TL"),"Park dahil 14 saniyede bitir. Mahallede zaman sınırı yok.","Finish including parking within 14 seconds. Local has no time limit.");
            Row(1,"Slalom • 45 TL","Sol, sağ, sol sırasıyla her kapının ortasından geç. Her doğru kapı ayrı prim verir.","Drive through the center of each gate, left, right, left. Each correct gate earns a bonus.");
            Row(2,L("Sahil • 170 TL","Coast • 170 TL"),"Turuncu gümrük alanında bir saniye dur. Sonra deniz fenerine doğru sür.","Stop in the orange customs zone for one second. Continue toward the lighthouse.");
            Row(3,L("Liman / Orman","Port / Forest"),"Limanda forkliftlere yol ver (210 TL). Ormanda virajları takip et (240 TL).","Yield to forklifts in the port (210 TL). Follow the winding forest road (240 TL).");
            Row(4,L("Pazar • 270 TL","Market • 270 TL"),"Üç koli yükle. Solda ve sağda turuncu alanlarda birer saniye dur. Son koliyi yeşil alana götür.","Load three boxes. Stop for one second in each orange bay, left then right. Finish in the green bay.");
            break;
        default:
            chapter.Text=L("İşler ve kariyer","Jobs and career");
            Row(0,L("Vardiya","Shift"),"Üç sabit siparişi en az %80 sağlamlıkla tamamla ve 300 TL ek prim al.","Finish three fixed orders at 80% condition or better to earn an extra 300 TL.");
            Row(1,DailyName,"Günlük hedefleri hasarsız tamamla. Her UTC gününde bir kez 250 TL kazan. Yağmur primi 60 TL.","Meet every daily goal without damage. Earn 250 TL once per UTC day. Rain adds 60 TL for intact deliveries.");
            Row(2,L("Ödeme","Payment"),"Ücret sağlamlığa göre azalır. Pazar’da her koli indiği andaki değerini korur. Ödeme son duraktadır.","Damage lowers pay. At the market, boxes keep their value when unloaded. Payment comes at the last stop.");
            Row(3,K(Key.R,"B"),"Basılı tutarak işi baştan başlat. Koli düşerse sonuç ekranından yükü geri getirip sürüşü tekrarlayabilirsin.","Hold to restart. After a loss, restore the load from the results screen to retry the drive.");
            Row(4,L("Profiller","Profiles"),"Ana menüde üç ayrı kariyerden birini seç. Teslimatlar otomatik kaydedilir. Yarım kalan sürüş kaydedilmez.","Choose one of three careers from the main menu. Completed jobs save automatically. Current drives do not.");
            break;
        }
    }
    void ManualKey(Key k){
        if(k==Key.Left || k==Key.Right){
            page=(page+Pages+(k==Key.Left?-1:1))%Pages;
            ShowPage();
        }else if(k is Key.Enter or Key.Escape or Key.F1){
            manual.Visible=false;
            if(directHelp)ResumeGame();
            else{menu.Visible=true;RefreshMenu();}
        }
    }
}
