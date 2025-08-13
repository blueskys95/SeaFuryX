using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Managers : MonoBehaviour
{
    static Managers _instance;         // 유일성 보장
    static Managers Instance { get { Init(); return _instance; } }         // 유일한 매니저를 갖고온다

    GameManagerEx _game = new GameManagerEx();

    public static GameManagerEx Game { get { return Instance._game; } }  // 게임 매니저를 가져온다

    DataManager _data = new DataManager();                  // 데이터 매니저
    InputManager _input = new InputManager();
    PoolManager  _pool = new PoolManager();
    ResourceManager _resource = new ResourceManager();
    SceneManagerEX _scene = new SceneManagerEX();
    UIManager _ui = new UIManager();

    public static DataManager Data { get { return Instance._data; } }       
    public static InputManager Input { get { return Instance._input; } }
    public static PoolManager Pool { get { return Instance._pool; } }
    public static ResourceManager Resource { get { return Instance._resource; } }
    public static SceneManagerEX Scene { get { return Instance._scene; } }
    public static UIManager UI { get { return Instance._ui; } }
    void Start()
    {
        Init();
        _input.Init();
    }
    void Update()
    {
        _input.OnUpdate();
    }
    private void FixedUpdate()
    {
        _input.OnFixedUpdate();
    }
    static void Init()
    {
        if (_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if (_instance == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
            }

            DontDestroyOnLoad(go);         // 씬이 바뀌어도 파괴되지 않도록 한다
            _instance = go.GetComponent<Managers>();

            //_instance._data.Init();
            _instance._pool.Init();
            
        }
    }
    
    public static void Clear()
    {
        //Input.Clear();
        ////Scene.Clear();
        //UI.Clear();
        //Pool.Clear();
    }
}
