using System;
using UnityEngine;

public sealed class EcoPatrol : MonoBehaviour
{
    const string Seen = "eco.tutorial.v1", Unlock = "eco.unlock.v1";
    const string Version = "1.0.0";
    string screen = "menu"; int level=1, score, lives, step, target;
    Vector2 player; float shield, opened; bool safe, won;
    float volume=1; string notice="";
    readonly Vector2[] packs = {new(200,170),new(480,100),new(720,270),new(970,135),new(400,360),new(800,400),new(1050,350)};
    readonly Vector2[] batteries = {new(350,170),new(620,210),new(870,110),new(560,370),new(1000,280)};
    bool[] collected; Texture2D pixel; GUIStyle text, button; Matrix4x4 original;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){ if(FindFirstObjectByType<EcoPatrol>()==null) new GameObject("EcoPatrol").AddComponent<EcoPatrol>(); }
    void Awake(){ if(Camera.main==null){var cam=new GameObject("Main Camera");cam.tag="MainCamera";var c=cam.AddComponent<Camera>();c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.04f,.13f,.11f);c.orthographic=true;cam.transform.position=new Vector3(0,0,-10);} pixel=new Texture2D(1,1); pixel.SetPixel(0,0,Color.white); pixel.Apply(); volume=PlayerPrefs.GetFloat("eco.volume",1); safe=PlayerPrefs.GetInt("eco.safe",0)==1; Open(PlayerPrefs.GetInt(Seen,0)==0?"tutorial":"menu"); }
    void Open(string s){screen=s;opened=Time.unscaledTime;Time.timeScale=s=="pause"?0:1;}
    void CloseTutorial(){PlayerPrefs.SetInt(Seen,1);PlayerPrefs.Save();Open("menu");}
    void StartLevel(int n){level=n;target=2*n+1;score=0;lives=3;shield=0;player=new Vector2(90,390);collected=new bool[target];notice="Соберите упаковки";Open("play");}
    void Update(){ if(Input.GetKeyDown(KeyCode.F12)){string dir=System.IO.Path.Combine(Application.persistentDataPath,"screenshots");System.IO.Directory.CreateDirectory(dir);ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir,DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png"));} if(screen=="play"){
        if(Input.GetKeyDown(KeyCode.Escape)){Open("pause");return;}
        Vector2 d=new((Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0),(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)?1:0)-(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)?1:0));
        player+=d.normalized*260*Time.deltaTime;player.x=Mathf.Clamp(player.x,25,1095);player.y=Mathf.Clamp(player.y,25,435);shield=Mathf.Max(0,shield-Time.deltaTime);
        for(int i=0;i<target;i++)if(!collected[i]&&Vector2.Distance(player,packs[i])<35){collected[i]=true;score++;notice="Упаковка +1";}
        for(int i=0;i<level+2;i++)if(shield<=0&&Vector2.Distance(player,batteries[i])<38){lives--;shield=1.2f;notice="Батарейка: потеря жизни";}
        if(lives<=0){won=false;Open("result");}else if(score==target){won=true;PlayerPrefs.SetInt(Unlock,Mathf.Max(PlayerPrefs.GetInt(Unlock,1),Mathf.Min(3,level+1)));PlayerPrefs.SetInt("eco.best."+level,Mathf.Max(score,PlayerPrefs.GetInt("eco.best."+level,0)));PlayerPrefs.Save();Open("result");}
    }else if(screen=="pause"&&Input.GetKeyDown(KeyCode.Escape))Open("play");
    }
    Color C(string h){ColorUtility.TryParseHtmlString(h,out var c);return c;}
    void Fill(Rect r,string c){var old=GUI.color;var tint=C(c);tint.a*=old.a;GUI.color=tint;GUI.DrawTexture(r,pixel);GUI.color=old;}
    void Label(string s,float x,float y,float w,float h,int size=24,bool center=false){text.fontSize=size;text.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;GUI.Label(new Rect(x,y,w,h),s,text);}
    void Btn(string s,float x,float y,float w,float h,Action action,bool enable=true){bool old=GUI.enabled;GUI.enabled=enable&&Time.unscaledTime-opened>=.20f;if(GUI.Button(new Rect(x,y,w,h),s,button))action();GUI.enabled=old;}
    void OnGUI(){
        if(text==null){text=new GUIStyle(GUI.skin.label){wordWrap=true,normal={textColor=Color.white}};button=new GUIStyle(GUI.skin.button){fontSize=22,wordWrap=true};}
        var a=Screen.safeArea;if(safe){a.xMin+=Screen.width*.06f;a.xMax-=Screen.width*.06f;a.yMin+=Screen.height*.06f;a.yMax-=Screen.height*.06f;}
        float k=Mathf.Min(a.width/1200,a.height/675);original=GUI.matrix;GUI.matrix=Matrix4x4.TRS(new Vector3(a.x+(a.width-1200*k)/2,Screen.height-a.yMax+(a.height-675*k)/2,0),Quaternion.identity,new Vector3(k,k,1));
        Fill(new Rect(0,0,1200,675),"#102C29");Label("ЭКОПАТРУЛЬ  /  ЭКОЛОГИЧЕСКИЙ ПАТРУЛЬ",40,15,1000,42,25);Label("v"+Version,1080,15,100,42,20);Fill(new Rect(40,65,1120,2),"#5D8D79");
        if(screen=="play"||screen=="pause"||screen=="result")DrawField();
        if(screen!="play"){
            float t=Mathf.Clamp01((Time.unscaledTime-opened)/.20f);var old=GUI.color;GUI.color=new Color(1,1,1,t);Fill(new Rect(260,95,680,525),"#183D36");
            if(screen=="menu"){
                Label("Экологический патруль",290,120,620,70,42,true);Label("Собирайте упаковку. Избегайте батареек.",300,190,600,60,24,true);
                for(int i=1;i<=3;i++){int n=i;Btn("Уровень "+i+"  /  "+(i<=PlayerPrefs.GetInt(Unlock,1)?"открыт":"закрыт"),400,255+(i-1)*55,400,45,()=>StartLevel(n),i<=PlayerPrefs.GetInt(Unlock,1));}
                Btn("Как играть",320,435,270,55,()=>{step=0;Open("tutorial");});Btn("Настройки",610,435,270,55,()=>Open("settings"));Btn("Об игре",400,505,400,50,()=>Open("about"));
            }else if(screen=="tutorial"){
                Label("Как играть  •  "+(step+1)+" / 3",300,125,600,60,36,true);
                string[] hints={"Двигайтесь стрелками или WASD. Соберите все зелёные упаковки на поле.","Зелёная упаковка +1 очко. Красная батарейка −1 жизнь. После удара действует защита 1,2 секунды.","Соберите все упаковки, чтобы открыть следующий уровень. Потеря трёх жизней завершает попытку. Esc – пауза."};
                Label(hints[step],320,240,560,175,30,true);Btn("Пропустить",320,500,260,55,CloseTutorial);Btn(step==2?"В меню":"Далее",620,500,260,55,()=>{if(step==2)CloseTutorial();else step++;});
            }else if(screen=="pause"){
                Label("Пауза",300,145,600,90,48,true);Btn("Продолжить",390,270,420,60,()=>Open("play"));Btn("Заново",390,350,420,60,()=>StartLevel(level));Btn("В меню",390,430,420,60,()=>Open("menu"));
            }else if(screen=="result"){
                Label(won?"Уровень пройден":"Попытка завершена",290,145,620,90,42,true);Label("Упаковки: "+score+" / "+target+"   Жизни: "+lives,310,245,580,70,28,true);Btn("Повторить",390,350,420,60,()=>StartLevel(level));if(won&&level<3)Btn("Следующий уровень",390,420,420,60,()=>StartLevel(level+1));Btn("В меню",390,500,420,60,()=>Open("menu"));
            }else if(screen=="settings"){
                Label("Настройки",300,130,600,70,38,true);Btn(safe?"Имитация отступов: вкл.":"Имитация отступов: выкл.",320,260,560,60,()=>{safe=!safe;PlayerPrefs.SetInt("eco.safe",safe?1:0);PlayerPrefs.Save();});Label("Громкость (резерв настройки)",320,340,560,45);volume=GUI.HorizontalSlider(new Rect(320,400,560,30),volume,0,1);Btn("Сохранить и назад",390,500,420,60,()=>{PlayerPrefs.SetFloat("eco.volume",volume);PlayerPrefs.Save();Open("menu");});
            }else if(screen=="about"){
                Label("Об игре",300,130,600,70,38,true);Label("Экологический патруль\nВерсия "+Version+"\nУчебный проект ПП.ПМ.13, вариант 1\nГрафика: примитивы и системный шрифт Unity.\nСторонние ресурсы не используются.",320,220,560,240,26,true);Btn("В меню",390,500,420,60,()=>Open("menu"));
            }GUI.color=old;
        }GUI.matrix=original;
    }
    void DrawField(){Label("Уровень "+level+"    Упаковки "+score+" / "+target+"    Жизни "+lives,40,80,900,50,28);if(screen=="play")Btn("Пауза",1000,80,160,45,()=>Open("pause"));Fill(new Rect(40,140,1120,460),"#245044");for(int i=0;i<target;i++)if(!collected[i]){var p=packs[i];Fill(new Rect(40+p.x-20,140+p.y-18,40,36),"#75D47A");Label("+1",40+p.x-26,140+p.y-18,52,36,18,true);}for(int i=0;i<level+2;i++){var p=batteries[i];Fill(new Rect(40+p.x-17,140+p.y-21,34,42),"#C95549");Label("−1",40+p.x-25,140+p.y-21,50,42,18,true);}Fill(new Rect(40+player.x-18,140+player.y-18,36,36),shield>0?"#E8D27C":"#D7F1E8");Label(notice+"   |   Зелёная упаковка +1 • Батарейка −1 жизнь",40,610,1120,45,22);}
}
