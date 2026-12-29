using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class KOPGame : MonoBehaviour
{
    enum ScreenMode { Home, Modes, Match, Result }
    ScreenMode screen = ScreenMode.Home;
    enum MatchMode { Quick, Training, Cup }
    MatchMode matchMode = MatchMode.Quick;
    int matchLimit = 5;
    bool matchFinished;
    int cupRound, cupGoalsTotal;
    string[] difficultyNames = { "سهل", "متوسط", "صعب" };
    float keeperReactionDelay = .23f;
    float keeperSpeed = 2.9f;
    Vector3 keeperHome = new Vector3(0,1,9.45f);
    Transform ball, keeper;
    Renderer strikerRenderer;
    string[] teamNames = { "صقور العاصمة", "أسود البحر", "نجوم الصحراء", "فرسان النيل", "ذئاب الجبل", "ملوك الساحل" };
    Color[] teamColors = { new Color(.04f,.28f,.92f), new Color(.82f,.08f,.12f), new Color(.95f,.62f,.04f), new Color(.04f,.58f,.32f), new Color(.35f,.16f,.62f), new Color(.04f,.62f,.68f) };
    Rigidbody ballBody;
    Text title, subtitle, score, feedback, coins, career;
    Button shootButton, menuButton, retryButton;
    Vector3 ballStart = new Vector3(0, .23f, -8.6f);
    Vector3 target = new Vector3(0, 2.0f, 10f);
    bool inFlight, resolved, keeperMoved;
    float shotStart;
    int goalsThisSession, shotsThisSession;
    Camera cam;
    Canvas canvas;

    private static KOPGame instance;
    private string startupError;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureRuntimeGameExists()
    {
        if (UnityEngine.Object.FindObjectOfType<KOPGame>() == null)
        {
            var runtime = new GameObject("KOP Game Runtime (Auto)");
            runtime.AddComponent<KOPGame>();
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        try
        {
            KOPSave.Load();
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            BuildStadium();
            BuildCanvas();
            ShowHome();
            Debug.Log("KOP 13.12: Startup completed successfully.");
        }
        catch (Exception ex)
        {
            startupError = ex.ToString();
            Debug.LogException(ex);
        }
    }

    void OnGUI()
    {
        if (string.IsNullOrEmpty(startupError)) return;
        GUI.color = new Color(0.035f, 0.06f, 0.09f, 0.97f);
        GUI.Box(new Rect(12, 12, Screen.width - 24, Screen.height - 24), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(28, 30, Screen.width - 56, 60),
            "KING OF PENALTIES - STARTUP ERROR",
            new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleCenter });
        GUI.Label(new Rect(28, 100, Screen.width - 56, Screen.height - 130),
            startupError,
            new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = TextAnchor.UpperLeft });
    }

    void BuildStadium()
    {
        RenderSettings.ambientLight = new Color(.42f,.47f,.55f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.035f,.075f,.12f); RenderSettings.fogDensity = .006f;
        var sun = new GameObject("Stadium Key Light").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.15f; sun.transform.rotation = Quaternion.Euler(48,-28,0);
        Make("Pitch",PrimitiveType.Plane,new Vector3(0,0,0),new Vector3(2.1f,1,2.25f),new Color(.035f,.28f,.13f));
        Make("Penalty Spot",PrimitiveType.Cylinder,new Vector3(0,.018f,-8.6f),new Vector3(.18f,.02f,.18f),Color.white);
        Make("Goal Crossbar",PrimitiveType.Cube,new Vector3(0,3.05f,10),new Vector3(7.4f,.15f,.15f),Color.white);
        Make("Goal Left Post",PrimitiveType.Cube,new Vector3(-3.62f,1.52f,10),new Vector3(.15f,3.05f,.15f),Color.white);
        Make("Goal Right Post",PrimitiveType.Cube,new Vector3(3.62f,1.52f,10),new Vector3(.15f,3.05f,.15f),Color.white);
        var netBack=Make("Goal Net Back",PrimitiveType.Cube,new Vector3(0,1.55f,11.15f),new Vector3(7.2f,3.0f,.04f),new Color(.22f,.34f,.43f));
        Destroy(netBack.GetComponent<Collider>());
        for(int x=-3;x<=3;x++)
        {
            var nv=Make("Net Vertical",PrimitiveType.Cube,new Vector3(x,1.55f,11.08f),new Vector3(.025f,3.0f,.025f),new Color(.32f,.42f,.5f));
            Destroy(nv.GetComponent<Collider>());
        }
        for(int y=0;y<=6;y++)
        {
            var nh=Make("Net Horizontal",PrimitiveType.Cube,new Vector3(0,.12f+y*.48f,11.08f),new Vector3(7.2f,.025f,.025f),new Color(.32f,.42f,.5f));
            Destroy(nh.GetComponent<Collider>());
        }
        Make("Floodlight Left",PrimitiveType.Cube,new Vector3(-13,7,9),new Vector3(.3f,3.5f,.3f),new Color(.75f,.82f,1f));
        Make("Floodlight Right",PrimitiveType.Cube,new Vector3(13,7,9),new Vector3(.3f,3.5f,.3f),new Color(.75f,.82f,1f));
        for(int row=0;row<5;row++)
          for(int i=0;i<31;i++)
          {
            float x=-12.5f+i*.83f;
            var c=new Color(UnityEngine.Random.Range(.18f,.95f),UnityEngine.Random.Range(.18f,.95f),UnityEngine.Random.Range(.18f,.95f));
            Make("Crowd",PrimitiveType.Sphere,new Vector3(x,2.0f+row*.48f,13.1f+row*.12f),new Vector3(.19f,.24f,.19f),c);
          }
        Make("Stand",PrimitiveType.Cube,new Vector3(0,3.25f,14.2f),new Vector3(27,5.2f,1.1f),new Color(.055f,.075f,.12f));
        var striker=Make("Striker",PrimitiveType.Capsule,new Vector3(0,1,-9.4f),new Vector3(.65f,1,.65f),teamColors[KOPSave.Data.selectedTeam%teamColors.Length]);
        strikerRenderer=striker.GetComponent<Renderer>();
        keeper=Make("Goalkeeper",PrimitiveType.Capsule,new Vector3(0,1,9.45f),new Vector3(.75f,1,.75f),new Color(.96f,.36f,.035f)).transform;
        var b=Make("Match Ball",PrimitiveType.Sphere,ballStart,new Vector3(.44f,.44f,.44f),Color.white);
        ball=b.transform; ballBody=b.AddComponent<Rigidbody>(); ballBody.mass=.43f; ballBody.drag=.06f; ballBody.angularDrag=.05f;
        ballBody.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        var mat=new PhysicMaterial("BallGrip"); mat.bounciness=.42f; mat.dynamicFriction=.35f; mat.staticFriction=.35f;
        b.GetComponent<SphereCollider>().material=mat;
        cam=Camera.main;
        if(!cam) cam=new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.enabled = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.025f, .055f, .09f, 1f);
        cam.nearClipPlane = .1f;
        cam.farClipPlane = 250f;
        cam.cullingMask = ~0;
        cam.transform.position = new Vector3(0, 5.1f, -18.2f);
        cam.transform.rotation = Quaternion.Euler(12.5f, 0, 0);
        cam.fieldOfView = 52;
      }

    GameObject Make(string n,PrimitiveType type,Vector3 pos,Vector3 scale,Color color)
    {
        var go=GameObject.CreatePrimitive(type); go.name=n; go.transform.position=pos; go.transform.localScale=scale;
        var r = go.GetComponent<Renderer>();
        if (r)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader != null)
            {
                var m = new Material(shader);
                m.color = color;
                r.material = m;
            }
        }
        return go;
    }

    void BuildCanvas()
    {
        var cg=new GameObject("KOP UI",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas=cg.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=cg.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920);
        if(!FindObjectOfType<EventSystem>()){var es=new GameObject("EventSystem");es.AddComponent<EventSystem>();es.AddComponent<StandaloneInputModule>();}
        title=MakeText("KING OF PENALTIES",42,new Vector2(0,-60),new Vector2(950,100),TextAnchor.MiddleCenter);
        subtitle=MakeText("",26,new Vector2(0,-145),new Vector2(950,65),TextAnchor.MiddleCenter);
        score=MakeText("",28,new Vector2(0,-220),new Vector2(950,70),TextAnchor.MiddleCenter);
        feedback=MakeText("",30,new Vector2(0,-305),new Vector2(950,75),TextAnchor.MiddleCenter);
        coins=MakeText("",25,new Vector2(0,-390),new Vector2(950,60),TextAnchor.MiddleCenter);
        career=MakeText("",25,new Vector2(0,-455),new Vector2(950,60),TextAnchor.MiddleCenter);
    }

    Text MakeText(string value,int size,Vector2 pos,Vector2 dimensions,TextAnchor anchor)
    {
        var go=new GameObject("Label",typeof(RectTransform),typeof(Text));
        go.transform.SetParent(canvas.transform,false);
        var rt=go.GetComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.anchoredPosition=pos;rt.sizeDelta=dimensions;
        var t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.color=Color.white;t.alignment=anchor;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }

    Button MakeButton(string label,Vector2 pos,Vector2 size,UnityEngine.Events.UnityAction action)
    {
        var go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(canvas.transform,false);
        var rt=go.GetComponent<RectTransform>();rt.anchorMin=rt.anchorMax=new Vector2(.5f,1);rt.anchoredPosition=pos;rt.sizeDelta=size;
        var image=go.GetComponent<Image>();image.color=new Color(.035f,.42f,.24f,.96f);
        var btn=go.GetComponent<Button>();btn.onClick.AddListener(action);
        var tx=MakeText(label,30,Vector2.zero,size,TextAnchor.MiddleCenter);tx.transform.SetParent(go.transform,false);
        var tr=tx.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=Vector2.zero;tr.offsetMax=Vector2.zero;
        return btn;
    }

    void ClearButtons(){foreach(var b in canvas.GetComponentsInChildren<Button>())Destroy(b.gameObject);}
    void ShowHome()
    {
        screen=ScreenMode.Home;inFlight=false;matchFinished=false;ballBody.isKinematic=true;
        cam.transform.position=new Vector3(0,6.1f,-19.5f);cam.transform.rotation=Quaternion.Euler(15,0,0);
        title.text="KING OF PENALTIES 13.12";
        subtitle.text="UNITY 3D  •  ANDROID READY";
        score.text="مرحباً "+KOPSave.Data.playerName+"  |  المستوى "+KOPSave.Data.careerLevel;
        feedback.text="استعد لتحدي ركلات الترجيح";
        coins.text="🪙 العملات: "+KOPSave.Data.coins;
        career.text="الخبرة: "+KOPSave.Data.careerXP+" / "+KOPSave.XPForNextLevel()+"   |   أفضل سلسلة: "+KOPSave.Data.bestStreak;
        ClearButtons();
        MakeButton("⚽ أوضاع اللعب",new Vector2(0,-610),new Vector2(500,110),ShowModes);
        MakeButton("🏆 مركز المسيرة",new Vector2(0,-750),new Vector2(500,100),ShowCareer);
        MakeButton("📊 الإحصائيات",new Vector2(0,-880),new Vector2(500,90),ShowStats);
        MakeButton("🧤 صعوبة الحارس: "+difficultyNames[KOPSave.Data.goalkeeperDifficulty],new Vector2(0,-1000),new Vector2(650,85),CycleDifficulty);
        MakeButton("🏟️ اختيار الفريق والطقم",new Vector2(0,-1110),new Vector2(650,85),ShowTeams);
    }


    void ShowTeams()
    {
        title.text="TEAM & KIT SELECT";
        subtitle.text="اختار فريقك ولون الطقم قبل بداية المباراة";
        score.text="الفريق الحالي: "+teamNames[KOPSave.Data.selectedTeam%teamNames.Length];
        feedback.text="الطقم الحالي: "+(KOPSave.Data.selectedKit==0?"أساسي":"بديل");
        coins.text="اختياراتك محفوظة تلقائياً";career.text="";
        ClearButtons();
        MakeButton("◀ الفريق السابق",new Vector2(0,-590),new Vector2(650,95),()=>ChangeTeam(-1));
        MakeButton("الفريق التالي ▶",new Vector2(0,-710),new Vector2(650,95),()=>ChangeTeam(1));
        MakeButton("👕 تبديل الطقم",new Vector2(0,-830),new Vector2(650,95),CycleKit);
        MakeButton("▶ ابدأ اللعب",new Vector2(0,-960),new Vector2(500,100),()=>BeginMode(MatchMode.Quick));
        MakeButton("↩ الرئيسية",new Vector2(0,-1090),new Vector2(480,85),ShowHome);
    }

    void ChangeTeam(int direction)
    {
        int count=teamNames.Length;
        KOPSave.Data.selectedTeam=(KOPSave.Data.selectedTeam+direction+count)%count;
        KOPSave.Store();
        ApplyTeamLook();
        ShowTeams();
    }

    void CycleKit()
    {
        KOPSave.Data.selectedKit=(KOPSave.Data.selectedKit+1)%2;
        KOPSave.Store();
        ApplyTeamLook();
        ShowTeams();
    }

    void ApplyTeamLook()
    {
        if(strikerRenderer)
        {
            Color c=teamColors[KOPSave.Data.selectedTeam%teamColors.Length];
            if(KOPSave.Data.selectedKit==1) c=Color.Lerp(c,Color.white,.72f);
            strikerRenderer.material.color=c;
        }
    }

    void CycleDifficulty()
    {
        int next=(KOPSave.Data.goalkeeperDifficulty+1)%3;
        KOPSave.SetDifficulty(next);
        ShowHome();
        feedback.text="مستوى الحارس: "+difficultyNames[next];
    }

    void ShowModes()
    {
        screen=ScreenMode.Modes;
        title.text="GAME MODES";
        subtitle.text="اختار التحدي اللي يناسبك";
        score.text="رصيدك: "+KOPSave.Data.coins+" 🪙";
        feedback.text="كل وضع له طريقة لعب مختلفة";
        coins.text="مباراة سريعة: 5 ركلات";
        career.text="تدريب: بدون حد  |  كأس: 3 جولات";
        ClearButtons();
        MakeButton("⚽ مباراة سريعة – 5 ركلات",new Vector2(0,-610),new Vector2(760,105),()=>BeginMode(MatchMode.Quick));
        MakeButton("🎯 التدريب الحر – بلا حدود",new Vector2(0,-750),new Vector2(760,105),()=>BeginMode(MatchMode.Training));
        MakeButton("🏆 كأس ركلات الترجيح – 3 جولات",new Vector2(0,-890),new Vector2(760,105),()=>BeginMode(MatchMode.Cup));
        MakeButton("↩ الرئيسية",new Vector2(0,-1040),new Vector2(480,90),ShowHome);
    }

    void BeginMode(MatchMode mode)
    {
        matchMode=mode;
        cupRound=1;
        cupGoalsTotal=0;
        StartMatch();
    }

    void ShowCareer()
    {
        title.text="CAREER HUB";
        subtitle.text="رحلتك نحو لقب ملك ركلات الترجيح";
        score.text="المستوى "+KOPSave.Data.careerLevel+"  |  XP "+KOPSave.Data.careerXP+" / "+KOPSave.XPForNextLevel();
        feedback.text="كل هدف يمنحك 25 XP و15 عملة. طوّر مهاراتك لتصبح منفّذ الركلات الأفضل.";
        coins.text="رصيدك: "+KOPSave.Data.coins+" 🪙";
        career.text="إجمالي الأهداف: "+KOPSave.Data.totalGoals+" من "+KOPSave.Data.totalShots+" ركلة";
        ClearButtons();MakeButton("▶ العب الآن",new Vector2(0,-600),new Vector2(480,100),StartMatch);
        MakeButton("💪 تطوير قوة التسديد  |  "+KOPSave.Data.shotPowerLevel+"/10  |  "+KOPSave.UpgradeCost(KOPSave.Data.shotPowerLevel)+" 🪙",new Vector2(0,-725),new Vector2(760,90),()=>Upgrade("power"));
        MakeButton("🎯 تطوير الدقة  |  "+KOPSave.Data.shotAccuracyLevel+"/10  |  "+KOPSave.UpgradeCost(KOPSave.Data.shotAccuracyLevel)+" 🪙",new Vector2(0,-835),new Vector2(760,90),()=>Upgrade("accuracy"));
        MakeButton("🧠 تطوير الثبات  |  "+KOPSave.Data.composureLevel+"/10  |  "+KOPSave.UpgradeCost(KOPSave.Data.composureLevel)+" 🪙",new Vector2(0,-945),new Vector2(760,90),()=>Upgrade("composure"));
        MakeButton("↩ الرئيسية",new Vector2(0,-1060),new Vector2(480,85),ShowHome);
    }

    void Upgrade(string skill)
    {
        bool ok=KOPSave.UpgradeSkill(skill);
        if(ok) feedback.text="تم التطوير بنجاح! ارجع لمركز المسيرة لرؤية المستوى الجديد.";
        else feedback.text="العملات غير كافية أو وصلت المهارة للمستوى 10.";
        coins.text="رصيدك الحالي: "+KOPSave.Data.coins+" 🪙";
    }

    void ShowStats()
    {
        title.text="PLAYER STATISTICS";subtitle.text="ملف اللاعب";
        score.text="الأهداف: "+KOPSave.Data.totalGoals+"  |  التسديدات: "+KOPSave.Data.totalShots;
        feedback.text="نسبة التسجيل: "+(KOPSave.Data.totalShots==0?0:(100*KOPSave.Data.totalGoals/KOPSave.Data.totalShots))+"%";
        coins.text="أفضل سلسلة أهداف: "+KOPSave.Data.bestStreak;
        career.text="المستوى الحالي: "+KOPSave.Data.careerLevel;
        ClearButtons();MakeButton("↩ الرئيسية",new Vector2(0,-700),new Vector2(480,100),ShowHome);
    }

    void StartMatch()
    {
        screen=ScreenMode.Match;goalsThisSession=shotsThisSession=0;matchFinished=false;
        matchLimit=matchMode==MatchMode.Training?0:5;
        int difficulty=KOPSave.Data.goalkeeperDifficulty;
        keeperReactionDelay=difficulty==0?.34f:difficulty==1?.23f:.13f;
        keeperSpeed=difficulty==0?2.1f:difficulty==1?2.9f:4.0f;
        ResetBall();
        title.text=matchMode==MatchMode.Quick?"QUICK SHOOTOUT  •  13.12":matchMode==MatchMode.Cup?"PENALTY CUP  •  13.12":"FREE TRAINING  •  13.12";
        if(matchMode==MatchMode.Cup) subtitle.text="الجولة "+cupRound+" من 3";
        subtitle.text=matchMode==MatchMode.Training?"تدريب مفتوح – جرّب زوايا مختلفة":"اختر زاوية المرمى باللمس";
        score.text=matchMode==MatchMode.Training?"أهداف التدريب: 0":"أهداف المباراة 0 / 5";
        feedback.text="اختر اليسار أو المنتصف أو اليمين";
        coins.text="";career.text="";
        ClearButtons();
        shootButton=MakeButton("⚽ سدد",new Vector2(0,-650),new Vector2(500,115),Shoot);
        retryButton=MakeButton("↻ إعادة الركلة",new Vector2(0,-790),new Vector2(500,95),ResetBall);
        menuButton=MakeButton("⌂ القائمة",new Vector2(0,-910),new Vector2(500,85),ShowHome);
        ballBody.isKinematic=true;
    }

    void ShowResult()
    {
        screen=ScreenMode.Result;
        matchFinished=true;
        title.text=matchMode==MatchMode.Cup?"CUP ROUND COMPLETE":"MATCH COMPLETE";
        subtitle.text="انتهت ركلات الترجيح";
        score.text="نتيجتك: "+goalsThisSession+" هدف من "+shotsThisSession+" ركلات";
        feedback.text=goalsThisSession>=3?"أداء رائع! 🏆":"حاول مرة تانية وطور مهاراتك";
        coins.text="إجمالي أهدافك: "+KOPSave.Data.totalGoals+"  |  العملات: "+KOPSave.Data.coins;
        career.text="المستوى "+KOPSave.Data.careerLevel+"  |  الخبرة "+KOPSave.Data.careerXP;
        ClearButtons();
        if(matchMode==MatchMode.Cup && cupRound<3)
        {
            cupGoalsTotal+=goalsThisSession;
            MakeButton("▶ الجولة التالية",new Vector2(0,-650),new Vector2(600,110),()=>{cupRound++;StartMatch();});
        }
        else
        {
            bool win=matchMode==MatchMode.Cup && (cupGoalsTotal+goalsThisSession)>=9;
            KOPSave.AddMatchCompleted(win);
            if(matchMode==MatchMode.Cup)
                feedback.text="إجمالي أهداف الكأس: "+(cupGoalsTotal+goalsThisSession)+" من 15";
            MakeButton("🔁 العب من جديد",new Vector2(0,-650),new Vector2(600,110),()=>BeginMode(matchMode));
        }
        MakeButton("⌂ القائمة الرئيسية",new Vector2(0,-800),new Vector2(600,100),ShowHome);
    }

    void Update()
    {
        if(screen!=ScreenMode.Match || matchFinished)return;
        if(!inFlight && (Input.GetMouseButtonDown(0)||Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began))
        {
            // Do not interpret taps on Shoot/Retry/Menu buttons as aim selection.
            bool overUI = false;
            if (EventSystem.current != null)
            {
                if (Input.touchCount > 0) overUI = EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
                else overUI = EventSystem.current.IsPointerOverGameObject();
            }
            Vector2 p=Input.touchCount>0?Input.GetTouch(0).position:(Vector2)Input.mousePosition;
            if(!overUI && p.y>Screen.height*.30f && p.y<Screen.height*.88f)
            {
                float nx=(p.x/Screen.width-.5f)*2f;
                target=new Vector3(nx<-.25f?-2.45f:nx>.25f?2.45f:0,p.y>Screen.height*.65f?2.5f:1.35f,10f);
                feedback.text="تم اختيار "+(nx<-.25f?"الزاوية اليسرى":nx>.25f?"الزاوية اليمنى":"المنتصف");
            }
        }
        if(inFlight && !resolved)
        {
            if(Time.time-shotStart>keeperReactionDelay && !keeperMoved)
            {
                keeperMoved=true;
                Vector3 predicted=new Vector3(Mathf.Clamp(ball.position.x,-2.9f,2.9f),Mathf.Clamp(ball.position.y,1f,2.65f),9.4f);
                keeper.position=Vector3.MoveTowards(keeper.position,predicted,keeperSpeed*Time.deltaTime);
            }
            if(ball.position.z>10.7f||ball.position.y<-.2f||Time.time-shotStart>4.2f)Resolve();
        }
    }

    void Shoot()
    {
        if(inFlight)return;
        inFlight=true;resolved=false;keeperMoved=false;shotStart=Time.time;shotsThisSession++;
        ball.position=ballStart;ballBody.isKinematic=false;ballBody.velocity=Vector3.zero;ballBody.angularVelocity=Vector3.zero;
        Vector3 adjustedTarget=target;
        float powerBonus=1f+(KOPSave.Data.shotPowerLevel-1)*.045f;
        float accuracyBonus=(KOPSave.Data.shotAccuracyLevel-1)*.025f;
        adjustedTarget.x*=Mathf.Clamp(1f-accuracyBonus, .72f, 1f);
        Vector3 d=(adjustedTarget-ball.position).normalized;
        float composureBonus=1f+(KOPSave.Data.composureLevel-1)*.012f;
        ballBody.AddForce(d*(18.5f*powerBonus*composureBonus)+Vector3.up*1.8f,ForceMode.Impulse);
        feedback.text="التسديدة انطلقت!";
    }

    void Resolve()
    {
        resolved=true;inFlight=false;
        bool goal=ball.position.z>9.7f && Mathf.Abs(ball.position.x)<3.55f && ball.position.y<3.05f;
        if(goal){goalsThisSession++;feedback.text="GOOOAL! ⚽";}else feedback.text="تصدى الحارس! 🧤";
        KOPSave.AddShot(goal);
        if(matchMode==MatchMode.Training) KOPSave.AddTrainingShot();
        score.text=matchMode==MatchMode.Training?"أهداف التدريب "+goalsThisSession+" / "+shotsThisSession:"أهداف المباراة "+goalsThisSession+" / "+shotsThisSession+" / 5";
        coins.text="🪙 "+KOPSave.Data.coins+"   |   المستوى "+KOPSave.Data.careerLevel;
        if(matchMode!=MatchMode.Training && shotsThisSession>=matchLimit)
        {
            matchFinished=true;
            Invoke("ShowResult",1.0f);
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) KOPSave.Store();
    }

    void OnApplicationQuit()
    {
        KOPSave.Store();
    }

    void ResetBall()
    {
        inFlight=false;resolved=false;keeperMoved=false;
        ballBody.velocity=Vector3.zero;ballBody.angularVelocity=Vector3.zero;ballBody.isKinematic=true;
        ball.position=ballStart;keeper.position=keeperHome;
        target=new Vector3(0,2,10);feedback.text="اختر زاوية التسديد";
    }
}
