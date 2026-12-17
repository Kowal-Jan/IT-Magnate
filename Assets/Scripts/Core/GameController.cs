using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using System.Runtime.InteropServices;
using static UnityEngine.Mathf;

public class GameController:MonoBehaviour{
#if UNITY_WEBGL && !UNITY_EDITOR
 [DllImport("__Internal")] static extern void NeonEvent(int code);
#else
 void NeonEvent(int code){}
#endif
 Progress p;
 Texture2D tutorial,levels,hud,skyline;
 RoomView view;
 void OnDestroy(){view?.Dispose();}
 Font font;
 GUIStyle style;
 AudioSource sound;
 AudioClip tick,bell;
 string panel="",message="",platform="",user="",adKind="";
 bool playing,paused,blur,ad,passive,second,active;
 double offline;
 float toast,saveTimer,bonusTimer=35,bonus,sim,hit;
 Vector2 point;
 string gain;
 int stage;
 static readonly string[] titles={"Стажёр","Джуниор","Сеньор","Директор","IT-Магнат"};
 static readonly int[] goals=Progress.Goals;
 static readonly Color pink=new Color32(255,60,180,255),berry=new Color32(130,12,95,255);
 float nextBreak;
 bool Teaching=>!p.helpDone;
 void OpenShop(){
  panel="shop";
  float t=Time.realtimeSinceStartup;
  if(Teaching||platform==""||t<nextBreak)return;
  nextBreak=t+180;
  if(active){active=false;NeonEvent(2);}
  Advert("break");
 }
 static readonly Color ink=new Color32(16,16,51,255),violet=new Color32(163,123,246,255),mint=new Color32(56,240,208,255),gold=new Color32(255,215,95,255),dim=new Color32(53,50,100,255),white=Color.white;
 AudioClip Tone(int f){
  var c=AudioClip.Create("key",3300,1,22050,false);var a=new float[3300];
  for(int i=0;i<a.Length;i++)a[i]=.15f*Sin(2*PI*i*f/22050)*Exp(-i/700f);
  c.SetData(a,0);return c;
 }
 void Awake(){
  nextBreak=Time.realtimeSinceStartup+300;
  DontDestroyOnLoad(gameObject);gameObject.AddComponent<AudioListener>();sound=gameObject.AddComponent<AudioSource>();tick=Tone(550);bell=Tone(880);
  p=Progress.Load();p.mute=PlayerPrefs.GetInt("mute",p.mute?1:0)>0;stage=p.Stage;
  if(p.last>0&&Progress.Now-p.last>=60)offline=Math.Floor(p.Auto*.5*Math.Min(14400,Progress.Now-p.last));
  view=new RoomView();skyline=Resources.Load<Texture2D>("skyline");
  tutorial=Resources.Load<Texture2D>("tutorial");levels=Resources.Load<Texture2D>("levels");hud=Resources.Load<Texture2D>("hud");
  font=Resources.Load<Font>("pixel");Application.targetFrameRate=60;
  SceneManager.LoadScene("MainMenu");
#if !UNITY_WEBGL || UNITY_EDITOR
  platform="demo";
#endif
 }
 void Start(){NeonEvent(0);}
 void ResetProgress(){
  p=new Progress{mute=p.mute};
  p.Roll();
  p.Save();
  stage=0;
  offline=0;
  toast=hit=bonus=0;
  saveTimer=5;
  bonusTimer=35;
  passive=second=false;
  panel="";
 }
 void Play(bool start){
  playing=start;panel="";SceneManager.LoadScene(start?"Gameplay":"MainMenu");
  if(start&&offline>0){panel="offline";p.Earn(offline);p.Save();}
  if(!start)p.Save();
 }
 [Preserve]public void Platform(string value){platform=value;}
 [Preserve]public void UserName(string value){user=value.Length>15?value.Substring(0,15):value;}
 [Preserve]public void Suspend(string value){paused=value=="1";UpdatePause();}
 void OnApplicationFocus(bool value){blur=!value;UpdatePause();if(!value&&playing)p.Save();}
 void OnApplicationPause(bool value){if(value&&playing)p.Save();}
 void OnApplicationQuit(){if(playing)p.Save();}
 void UpdatePause(){AudioListener.pause=paused||blur||ad;}
 void Notice(string text){message=text;toast=2.3f;if(!p.mute)sound.PlayOneShot(bell);}
 void Advert(string kind){
  if(platform==""){Notice("Видео пока недоступно");return;}
  ad=true;adKind=kind;p.Save();UpdatePause();
  if(platform=="demo")sim=3;else NeonEvent(kind=="break"?4:3);
 }
 [Preserve]public void AdResult(string value){
  if(!ad)return;ad=false;UpdatePause();
  if(adKind=="break")return;
  if(value=="1"){
   if(adKind=="boost"){p.boost=300;Notice("Клик х3 на 5 минут");}
   else{double n=adKind=="offline"?offline:p.Prize*(p.streak%7+1);p.Earn(n);Notice("Бонус +"+N(n)+" $");}
   if(adKind=="daily")Daily();
   if(adKind=="offline"){offline=0;panel="";}
   p.Save();
  }else Notice("Просмотр не завершён");
 }
 void Daily(){p.Earn(p.Prize*(p.streak%7+1));p.streak++;p.daily=Progress.Day;p.Save();panel="";Notice("Подарок получен!");}
 void Update(){
  bool run=playing&&!paused&&!blur&&!ad&&panel=="";
  if(run!=active){active=run;NeonEvent(run?1:2);}
  if(paused||blur)return;
  float dt=Time.unscaledDeltaTime;
  if(ad){if(platform=="demo"&&(sim-=dt)<=0)AdResult("1");return;}
  toast-=dt;hit-=dt;
  if(!playing)return;
  p.Roll();
  
  if(stage!=p.Stage){stage=p.Stage;Notice(stage==4?"Престиж доступен!":"Новый этап: "+titles[stage]);p.Save();}
  if((saveTimer-=dt)<=0){p.Save();saveTimer=5;}
  if(panel=="settings"||panel=="reset"||panel=="erase")return;
  p.Earn(p.Auto*dt);p.boost=Max(0,p.boost-dt);
  if(run&&!Teaching){bonus-=dt;if((bonusTimer-=dt)<0){bonusTimer=65;bonus=12;}}
 }
 static string N(double n)=>n>=1000000000?(n/1e9).ToString("0.#")+"B":n>=1000000?(n/1e6).ToString("0.#")+"M":n>=10000?(n/1e3).ToString("0.#")+"K":Math.Floor(n).ToString();
 void Fill(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=white;}
 void Box(Rect r,Color edge,Color bg){
  Fill(new Rect(r.x+5,r.y,r.width-10,r.height),edge);Fill(new Rect(r.x,r.y+5,r.width,r.height-10),edge);
  Fill(new Rect(r.x+6,r.y+2,r.width-12,r.height-4),bg);Fill(new Rect(r.x+2,r.y+6,r.width-4,r.height-12),bg);
 }
 void Text(Rect r,string s,int size,Color color){
  style.fontSize=size;style.normal.textColor=color;GUI.Label(r,s,style);
 }
 bool Press(Rect r){
  var e=Event.current;
  if(e.type!=EventType.MouseDown||e.button!=0||!r.Contains(e.mousePosition)||ad||paused||blur)return false;
  e.Use();if(!p.mute)sound.PlayOneShot(tick);return true;
 }
 bool Btn(Rect r,string s,bool bright=false,int size=13){
  Box(r,bright?white:violet,bright?mint:dim);Text(r,s,size,bright?ink:white);return Press(r);
 }
 void Sprite(Rect r,float x,float y,float w,float h){GUI.DrawTextureWithTexCoords(r,hud,new Rect(x/1024,1-(y+h)/1536,w/1024,h/1536));}

 void Room(Rect r){
  int id=playing&&Teaching?-1:stage;
  if(Event.current.type==EventType.Repaint)GUI.DrawTexture(r,view.Get(id,tutorial,hud,levels));
  if(id==0){
   float unit=r.width/1024f;
   Rect sign=new Rect(r.x+293*unit,r.y+342*unit,84*unit,50*unit);
   Box(sign,dim,ink);Text(sign,"</>",10,mint);
  }
 }
 void OnGUI(){
  if(style==null)style=new GUIStyle{font=font,alignment=TextAnchor.MiddleCenter,richText=false};
  var screen=new Rect(0,0,Screen.width,Screen.height);
  GUI.DrawTexture(screen,skyline,ScaleMode.ScaleAndCrop,false,1672f/941f);
  bool wide=Screen.width>=Screen.height*1.21f;
  float w=wide?1100:480,h=wide?620:800,k=Min(Screen.width/w,Screen.height/h);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-k*w)/2,(Screen.height-k*h)/2,0),Quaternion.identity,new Vector3(k,k,1));
  float x=wide?606:0,y=wide?72:0;
  Rect r=wide?new Rect(12,20,580,580):new Rect(0,134,480,480);
  if(wide&&playing)Box(new Rect(x-3,y-10,486,468),new Color32(86,69,150,240),new Color32(12,12,43,221));
  Room(r);
  if(playing && panel=="" && !Teaching && stage==0){
   float glow=.035f+.035f*Sin(Time.time*3);
   Fill(new Rect(r.x+r.width*.267f,r.y+r.height*.448f,r.width*.024f,r.height*.005f),new Color(.1f,1,1,glow*9));
   for(int i=0;i<3;i++){
    float phase=(Time.time*.36f+i/3f)%1;
    Text(new Rect(r.x+r.width*(.56f+phase*.064f),r.y+r.height*(.64f-phase*.085f),22,20),"z",10+i*2,new Color(.9f,.85f,1,Sin(phase*PI)*.85f));
   }
  }
  if(!playing){
   float m=wide?825:240;
   Box(new Rect(m-211,wide?110:14,422,100),violet,ink);
   Text(new Rect(m-210,wide?112:16,420,58),"IT-МАГНАТ",32,mint);
   Text(new Rect(m-210,wide?165:69,420,35),"От стажёра до директора",13,white);
   float b=wide?292:628;
   if(Btn(new Rect(m-174,b,348,64),p.clicks>0?"Продолжить":"Играть",true,19))Play(true);
   if(Btn(new Rect(m-174,b+76,348,48),p.mute?"Звук выкл":"Звук вкл")){p.mute=!p.mute;PlayerPrefs.SetInt("mute",p.mute?1:0);}
   Text(new Rect(m-220,b+130,440,34),user!=""?user:platform=="demo"?"Локальный деморежим":"",11,violet);return;
  }
  bool free=panel==""&&!ad;
  Box(new Rect(x+10,y+6,460,70),violet,ink);
  Sprite(new Rect(x+18,y+11,60,60),72,21,130,130);
  Text(new Rect(x+82,y+9,300,32),titles[stage]+(p.stars>0?" x"+(1+p.stars):""),17,white);
  Fill(new Rect(x+88,y+44,292,22),violet);Fill(new Rect(x+88,y+44,292*Clamp01((float)(p.total/p.Goal(stage))),22),mint);
  Text(new Rect(x+88,y+44,292,22),N(p.total)+" / "+N(p.Goal(stage)),11,ink);
  var gear=new Rect(x+405,y+16,50,50);Sprite(gear,854,30,99,98);
  if(free&&Press(gear)){toast=0;panel="settings";}
  Text(new Rect(x,y+78,255,52),N(p.money)+" $",21,gold);
  Text(new Rect(x+244,y+78,228,52),"+"+N(p.Auto)+" $/с",16,mint);
  float by=wide?y+292:620;
  bool daily=p.daily!=Progress.Day;
  Rect banner=new Rect(x+14,by,452,61);
  if(Teaching){
   bool ready=p.clicks>=3;
   Box(banner,mint,ink);
   Text(banner,ready?"Шаг 2. Открой улучшения":"Шаг 1. Нажми на комнату "+p.clicks+"/3",13,white);
   if(free&&Btn(new Rect(x+14,by+74,284,62),ready?"Улучшения":"Клик даёт 1 $",ready)&&ready&&free){passive=false;OpenShop();}
   if(free&&Btn(new Rect(x+310,by+74,156,62),"Пропустить",false,12)&&free){p.helpDone=true;p.Save();}
   if(free&&Press(r)){
    p.clicks++;p.taps++;p.Earn(1);hit=.65f;point=Event.current.mousePosition;gain="+1 $";
    if(p.clicks==3){p.Earn(15);Notice("Бонус на клавиатуру +15 $");}p.Save();
   }
   if(hit>0)Text(new Rect(point.x-60,point.y-80+hit*72,120,40),gain,17,gold);
  }else{
  Box(new Rect(banner.x-4,by-4,460,69),berry,berry);
  Box(banner,pink,berry);
  Sprite(new Rect(x+25,by+5,53,51),219,1261,96,79);
  Text(new Rect(x+76,by,374,60),daily?"Награда дня  >":p.boost>0?"Клик х3   "+CeilToInt(p.boost)+" с":"Клик х3 за видео >",14,white);
  if(free&&Press(banner)){toast=0;panel=daily?"daily":"boost";}
  for(int i=0;i<3;i++){
   Rect a=new Rect(x+7+i*157,by+75,151,78);
   bool pulse=i==1 && p.HasReward;
   if(pulse){
    float strength=.5f+.5f*Sin(Time.unscaledTime*4);
    Color light=Color.Lerp(violet,gold,strength);
    Box(new Rect(a.x-3,a.y-3,a.width+6,a.height+6),light,light);
    GUI.color=Color.Lerp(white,new Color(1,.79f,.42f),strength);
   }
   Sprite(a,36+320*i,1363,312,166);
   GUI.color=white;
   if(i==1&&!pulse)Sprite(new Rect(a.x+93,a.y+6,15,15),590,1381,30,30);
   if(free&&Press(a)){toast=0;if(i==0)OpenShop();else panel=i==1?"quest":"award";second=false;}
  }
  Rect prestige=wide?new Rect(x+15,y+148,450,49):new Rect(12,139,162,43);
  bool unlocked=stage==4;
  Box(prestige,gold,unlocked?gold:ink);
  Text(prestige,"Престиж "+p.stars+(unlocked?" !":""),wide?16:12,unlocked?ink:gold);
  if(free&&Press(prestige)){toast=0;panel="reset";}
  if(wide)Text(new Rect(x+8,y+210,464,48),"Всего: "+N(p.lifetime)+" $",13,violet);
  if(free&&bonus>0){
   if(Btn(new Rect(r.center.x-150,r.y+35,300,50),"Срочный заказ! "+CeilToInt(bonus)+" с",true)){bonus=0;p.Earn(p.Prize);Notice("Заказ выполнен!");}
  }
  if(free&&Press(r)){double n=p.Tap;p.Earn(n);p.clicks++;p.taps++;hit=.65f;point=Event.current.mousePosition;gain="+"+N(n)+" $";}
  if(hit>0)Text(new Rect(Clamp(point.x,80,w-80)-80,point.y-80+hit*72,160,40),gain,17,gold);
  }
  if(panel!=""){
   Fill(new Rect(-2000,-2000,5000,5000),new Color(0,0,.08f,.75f));
   GUI.BeginGroup(new Rect(w/2-232,h/2-296,464,592));Popup();GUI.EndGroup();
  }
  if(toast>0){Rect a=new Rect(w/2-222,panel==""?h/2-258:h/2-285,444,48);Box(a,mint,ink);Text(a,message,13,gold);}
  if(ad||paused||blur){Fill(new Rect(-2000,-2000,5000,5000),new Color(0,0,.08f,.9f));Text(new Rect(0,h/2-30,w,60),ad&&platform=="demo"?"Демо видео: "+CeilToInt(sim):"Пауза",19,white);}
 }

 void Header(string title){Text(new Rect(0,10,464,67),title,20,mint);}
 void Line(int y,string s){Text(new Rect(5,y,454,46),s,13,white);}
 bool ActionAt(int y,string s,bool bright=true)=>Btn(new Rect(24,y,416,54),s,bright);
 void Popup(){
  Box(new Rect(0,0,464,592),violet,ink);
  if(panel=="shop"){
   if(Teaching){
    Header("Первая покупка");
    Line(116,"Клавиатура удвоит доход");
    Line(162,"с каждого нажатия.");
    Line(233,"На счету "+N(p.money)+" $");
    if(ActionAt(316,"Купить клавиатуру за 15 $")&&p.Buy(0)){p.helpDone=true;panel="";p.Save();Notice("Готово! Клик стал сильнее");}
    if(ActionAt(514,"Назад",false))panel="";
    return;
   }
   Text(new Rect(0,10,464,61),passive?"Доход +"+N(p.Auto)+" $/с":"За клик +"+N(p.Tap)+" $",17,mint);
   if(Btn(new Rect(16,76,210,48),"Клик",!passive))passive=false;
   if(Btn(new Rect(237,76,210,48),"Доход / с",passive))passive=true;
   for(int j=0;j<4;j++){
    int i=j+(passive?4:0),y=140+91*j;
    Text(new Rect(10,y,254,36),Progress.Names[i]+" "+p.ranks[i],13,white);
    Text(new Rect(10,y+35,254,32),"+"+N(Progress.Power[i]*(1+p.stars))+(passive?" $/с":" $/клик"),12,mint);
    if(Btn(new Rect(266,y,180,66),N(p.Cost(i))+" $",p.money>=p.Cost(i))&&!p.Buy(i))Notice("Нужно больше денег");
   }
  }else if(panel=="quest"||panel=="award"){
   bool q=panel=="quest";Header(q?"Задания дня":"Достижения");
   string[] names=q?new[]{"Клики","Покупки","Доход за день"}:new[]{"Первый код","На потоке","Свой бизнес","Коллекционер","Прорыв","IT-Магнат"};
   double[] stats=q?new double[]{p.taps,p.buys,p.today}:new double[]{p.clicks,p.clicks,p.lifetime,p.purchases,p.lifetime,p.lifetime};
   int[] targets=q?Progress.DailyTargets:new[]{10,250,1000,15,goals[2],goals[3]};
   for(int j=0;j<3;j++){
    int i=j+(!q&&second?3:0),y=84+110*j,bit=1<<i;
    bool done=((q?p.quests:p.awards)&bit)!=0,ok=stats[i]>=targets[i];
    double amount=Math.Round(p.Prize*(i+1));
    Text(new Rect(10,y,252,42),names[i],14,white);
    Rect count=new Rect(27,y+42,218,40);
    Box(count,ok?mint:violet,ok?new Color32(14,77,80,255):dim);
    Text(count,N(Math.Min(stats[i],targets[i]))+" / "+N(targets[i]),14,white);
    if(Btn(new Rect(264,y+5,182,68),done?"Получено":"+"+N(amount)+" $",ok&&!done)&&!done&&ok){
     if(q)p.quests|=bit;else p.awards|=bit;
     p.Earn(amount);p.Save();Notice("Получено "+N(amount)+" $");
    }
   }
   if(q){
    Rect chest=new Rect(24,425,416,54);
    bool opened=p.quests==15,available=p.quests==7;
    Box(chest,opened?mint:gold,opened?new Color32(15,86,75,255):available?gold:new Color32(95,55,26,255));
    Text(chest,opened?"Сундук открыт":available?"Открыть сундук":"Сундук за 3 задания",15,available?ink:opened?mint:gold);
    if(available&&Press(chest)){
     p.quests=15;double n=p.Prize*UnityEngine.Random.Range(3,8);p.Earn(n);p.Save();Notice("В сундуке "+N(n)+" $");
    }
   }else if(ActionAt(425,second?"< Назад   2/2":"Далее   1/2 >",false))second=!second;
  }else if(panel=="settings"){
   Header("Настройки");
   Line(67,"Репутация: "+p.stars+"   Доход х"+(p.stars+1));
   if(ActionAt(119,p.mute?"Включить звук":"Выключить звук")){p.mute=!p.mute;PlayerPrefs.SetInt("mute",p.mute?1:0);p.Save();}
   if(ActionAt(185,"Как играть",false))panel="help";
   if(ActionAt(251,"Главное меню",false))Play(false);
   if(ActionAt(317,"Престиж",p.Stage==4))panel="reset";
   Rect resetButton=new Rect(24,383,416,54);
   Box(resetButton,pink,berry);Text(resetButton,"Сбросить прогресс",14,white);
   if(Press(resetButton))panel="erase";
   Line(450,platform=="demo"?"Реклама в деморежиме":platform=="online"?"Яндекс Игры":"Без связи с SDK");
  }else if(panel=="erase"){
   Header("Начать заново?");
   Line(103,"Сбросятся деньги, улучшения,");
   Line(147,"репутация, задания, подарки");
   Line(191,"и все достижения.");
   Line(257,"Игра начнётся с обучения.");
   Text(new Rect(0,312,464,48),"Отменить сброс нельзя",15,gold);
   if(ActionAt(383,"Отмена"))panel="settings";
   Rect confirm=new Rect(24,482,416,58);
   Box(confirm,pink,berry);Text(confirm,"Да, сбросить всё",14,white);
   if(Press(confirm))ResetProgress();
   return;
  }else if(panel=="reset"){
   Header("Престиж "+p.stars+" > "+(p.stars+1));
   Line(67,"Клик и доход   х"+(p.stars+1)+" > х"+(p.stars+2));
   for(int i=0;i<4;i++){
    Text(new Rect(9,115+39*i,160,38),titles[i+1],12,violet);
    Text(new Rect(172,115+39*i,278,38),N(p.Goal(i))+" > "+N(p.Goal(i,1))+" $",12,white);
   }
   Line(276,"Сбросятся баланс, комната,");
   Line(313,"покупки и усиление.");
   Line(350,"Награды и задания останутся.");
   if(p.Stage<4)Text(new Rect(5,409,454,60),"Нужно ещё "+Math.Ceiling(p.Goal(3)-p.total).ToString("0")+" $",14,gold);
   else if(ActionAt(416,"Продать компанию и начать заново")&&p.Prestige()){
    stage=0;bonus=hit=0;bonusTimer=35;passive=false;panel="";p.Save();Notice("Престиж "+p.stars+"! Доход х"+(p.stars+1));
   }
  }else if(panel=="help"){
   Header("Как играть");
   Line(98,"Нажимай на комнату.");
   Line(158,"Улучшай клик и доход в секунду.");
   Line(218,"Копи общий доход для переезда.");
   Line(278,"Траты не замедляют переезд.");
   Line(338,"Возвращайся за подарками!");
   Line(398,"Офлайн: 50% дохода до 4 часов.");
  }else{
   bool day=panel=="daily",off=panel=="offline";
   Header(day?"Подарок дня":off?"С возвращением!":"Ускорение");
   Sprite(new Rect(175,97,114,96),219,1261,96,79);
   Line(204,day?"День "+(p.streak%7+1)+" из 7":off?"Начислено за время отдыха":"Сила клика х3 на 5 минут");
   Line(263,day?"+"+N(p.Prize*(p.streak%7+1))+" $":off?"+"+N(offline)+" $":"Осталось: "+CeilToInt(p.boost)+" с");
   if(day&&ActionAt(330,"Забрать"))Daily();
   if((day||off||p.boost<=0)&&ActionAt(408,(platform=="demo"?"Демо: ":"")+(day||off?"Удвоить за видео":"Смотреть видео"),false))Advert(panel);
  }
  if(ActionAt(514,"Закрыть",false)){if(panel=="offline")offline=0;panel="";}
 }
}







