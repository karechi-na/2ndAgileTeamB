using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
public class F22 : MonoBehaviour
{
    [SerializeField] private Transform TFM = null;

    [SerializeField] private Transform Elevator = null; //昇降舵

    [SerializeField] private Transform ElevatorL = null; //昇降舵
    [SerializeField] private Transform Rudder = null; //方向舵
    [SerializeField] private Transform RudderL = null; //方向舵

    [SerializeField] private Transform Propella = null; //プロペラ
    [SerializeField] private Transform Propella2 = null; //プロペラ

    [SerializeField] private Transform Pilot = null; // 操縦席エンプティ

    private List<Transform> Taiyas = new List<Transform>(); //タイヤモデルのリスト

    private List<WheelCollider> Wcols = new List<WheelCollider>();  //wheelコライダーのリスト

    [SerializeField] public Rigidbody RBD = null;

    [SerializeField] public float MASS = 0.0f;//機体重量

    [SerializeField] private Transform MyCamPivot = null;//カメラピボット

    [SerializeField] private Transform MyCam = null;//カメラ本体

    [SerializeField] private bool FPS = false;

    [SerializeField] private float Roll = 0.0f;//機体の左右傾斜(Z軸)

    [SerializeField] private float Pitch;//機体の前後傾斜(X軸)

    [SerializeField] public float Accel = 0.0f;//エンジンのアクセル

    [SerializeField] public float maxPower = 0.0f;//エンジンの最大出力

    [SerializeField] private float Power = 0.0f;//現在のエンジンの出力

    [SerializeField] private Vector3 LiftForce = Vector3.zero;//揚力

    [SerializeField] private Vector3 GlidForce = Vector3.zero;//滑空力

    [SerializeField] private bool isGround = false;//接地状況

    [SerializeField] private Vector3 OldPos = Vector3.zero;//直前のフレームでの座標

    [SerializeField] private GameObject[] jetParticles = null;

    [SerializeField] private bool isCanControlle = false;
    private void Awake()
    {
        gameObject.tag = "Player";
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TFM = GetComponent<Transform>();
        RBD = gameObject.AddComponent<Rigidbody>();
        RBD.linearDamping = 2.0f;//空気抵抗
        RBD.angularDamping = 1.0f;//回転抵抗
        //
        foreach (Transform tfm in TFM.GetComponentsInChildren<Transform>())
        {
            if (tfm.name.Contains("Body"))
            {
                MeshCollider Mcol = tfm.gameObject.AddComponent<MeshCollider>();
                Mcol.convex = true;//メッシュコライダーを物理シムで動かすには非凹面処理
            }
            if (tfm.name.Contains("Wing"))
            {
                BoxCollider Bcol = tfm.gameObject.AddComponent<BoxCollider>();
            }
            if (tfm.name.Contains("FElevator.R"))
            {
                Elevator = tfm;
            }
            if (tfm.name.Contains("FElevator.L"))
            {
                ElevatorL = tfm;
            }
            if (tfm.name.Contains("Rudder.R"))
            {
                Rudder = tfm;
            }
            if (tfm.name.Contains("Rudder.L"))
            {
                RudderL = tfm;
            }
            
            if (tfm.name.Contains("Pilot"))
            {
                Pilot = tfm;
            }
            //
            if (tfm.name.Contains("Taiya"))
            {
                SphereCollider Scol = tfm.gameObject.AddComponent<SphereCollider>();//サイズ取得用のスフィアコライダー
                GameObject empty = new GameObject();//wheelコライダーをアタッチするエンプティ
                empty.transform.parent = TFM;
                empty.transform.position = tfm.position;
                empty.transform.rotation = tfm.rotation;
                WheelCollider Wcol = empty.gameObject.AddComponent<WheelCollider>();
                Wcol.radius = Scol.radius;//wheelコライダーの半径をスフィアコライダーの半径に
                Wcol.suspensionDistance = 0.1f;//サスペンションの長さ
                Wcol.center = new Vector3(0, 0.05f, 0);//初期位置の調整
                Destroy(Scol);
                Taiyas.Add(tfm);
                Wcols.Add(Wcol);
            }
        }
        //機体重量を未設定なら
        if (MASS == 0)
        {
            MASS = 100f;
        }
        RBD.mass = MASS;

        //最大出力を未設定なら
        if (maxPower == 0)
        {
            maxPower = 360.0f;
        }
        //
        OldPos = TFM.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (isCanControlle)
        {
            //カメラ切り替え
            if (MyCam != null)
            {
                if (Input.GetKeyDown(KeyCode.C))
                {
                    FPS = !FPS;
                    MyCam.SendMessage("TargetChange", FPS ? Pilot : TFM);
                }
            }
            //機体操縦
            Roll = Input.GetAxis("Horizontal");
            Pitch = Input.GetAxis("Vertical");
            //方向舵
            Rudder.localRotation = Quaternion.Lerp(Rudder.localRotation, Quaternion.Euler(Vector3.up * -90f * Roll), 0.5f);
            Vector3 RudderAng = Rudder.localEulerAngles;
            if (RudderAng.y < -180f)
            {
                RudderAng.y += 360;
            }
            else if (RudderAng.y > 180f)
            {
                RudderAng.y -= 360;
            }
            RudderAng.y = Mathf.Clamp(RudderAng.y, -45f, 45f);
            Rudder.localEulerAngles = RudderAng;

            RudderL.localRotation = Quaternion.Lerp(RudderL.localRotation, Quaternion.Euler(Vector3.up * -90f * Roll), 0.5f);
            Vector3 RudderAngL = RudderL.localEulerAngles;
            if (RudderAngL.y < -180f)
            {
                RudderAngL.y += 360;
            }
            else if (RudderAngL.y > 180f)
            {
                RudderAngL.y -= 360;
            }
            RudderAngL.y = Mathf.Clamp(RudderAngL.y, -45f, 45f);
            RudderL.localEulerAngles = RudderAngL;
            //昇降舵
            Elevator.localRotation = Quaternion.Lerp(Elevator.localRotation, Quaternion.Euler(Vector3.right * 90f * -Pitch), 0.5f);
            Vector3 ElvAng = Elevator.localEulerAngles;
            if (ElvAng.x < -180f)
            {
                ElvAng.x += 360f;
            }
            else if (ElvAng.x > 180f)
            {
                ElvAng.x -= 360;
            }
            ElvAng.x = Mathf.Clamp(ElvAng.x, -45f, 45f);
            Elevator.localEulerAngles = ElvAng;

            ElevatorL.localRotation = Quaternion.Lerp(ElevatorL.localRotation, Quaternion.Euler(Vector3.right * 90f * -Pitch), 0.5f);
            Vector3 ElvAngL = ElevatorL.localEulerAngles;
            if (ElvAngL.x < -180f)
            {
                ElvAngL.x += 360f;
            }
            else if (ElvAngL.x > 180f)
            {
                ElvAngL.x -= 360;
            }
            ElvAngL.x = Mathf.Clamp(ElvAngL.x, -45f, 45f);
            ElevatorL.localEulerAngles = ElvAngL;
            //アクセル(六段階)
            if (Input.GetKeyDown(KeyCode.F))
            {
                Accel++;
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                Accel--;
            }
        }
        
        Accel = Mathf.Clamp(Accel, 0, 6);
        //エンジン出力
        if (Accel == 0 && Power > 0)
        {
            //アクセル0なら出力を下げていく
            Power -= (maxPower / 20) * Time.deltaTime;
        }
        else
        {
            if (Power + (maxPower / 6) * Time.deltaTime < (maxPower / 6) * Accel)
            {
                Power += (maxPower / 6) * Time.deltaTime;
            }
            else if (Power - (maxPower / 6) * Time.deltaTime > (maxPower / 6) * Accel)
            {
                Power = (maxPower / 6) * Time.deltaTime;
            }
            else
            {
                Power = (maxPower / 6) * Accel;
            }
            Power = Mathf.Clamp(Power, 0, maxPower);
           
        }
        Propella.Rotate(Vector3.forward * Power * 30f * Time.deltaTime, Space.Self);
        Propella2.Rotate(Vector3.forward * Power * 30f * Time.deltaTime, Space.Self);

        switch (Accel) 
        {
            case 0:
                jetParticles[0].transform.DOScale(new Vector3(0,0,0), 1.0f);
                jetParticles[1].transform.DOScale(new Vector3(0,0,0), 1.0f);
                break;
            case 1:
                jetParticles[0].transform.DOScale(new Vector3(7.0f, 7.0f, 1.0f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(7.0f, 7.0f, 1.0f), 2.0f);
                break;
            case 2:
                jetParticles[0].transform.DOScale(new Vector3(7.0f, 7.0f, 1.5f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(7.0f, 7.0f, 1.5f), 2.0f);
                break;
            case 3:
                jetParticles[0].transform.DOScale(new Vector3(7.0f, 7.0f, 2.0f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(7.0f, 7.0f, 2.0f), 2.0f);
                break;
            case 4:
                jetParticles[0].transform.DOScale(new Vector3(7.1f, 7.1f, 2.5f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(7.1f, 7.1f, 2.5f), 2.0f);
                break;
            case 5:
                jetParticles[0].transform.DOScale(new Vector3(7.3f, 7.3f, 5.0f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(7.3f, 7.3f, 5.0f), 2.0f);
                break;
            case 6:
                jetParticles[0].transform.DOScale(new Vector3(8.5f, 8.5f, 10.0f), 2.0f);
                jetParticles[1].transform.DOScale(new Vector3(8.5f, 8.5f, 10.0f), 2.0f);
                break;
        }

    }

    private void FixedUpdate()
    {
        //機体姿勢
        Vector3 BodyAngle = TFM.localEulerAngles;
        if (!isGround)
        {
            //飛行中ならピッチ角とロール角を変化
            BodyAngle.x = Pitch * 30.0f;
            BodyAngle.z = Roll * -30.0f;
        }
        //揚力
        LiftForce = Vector3.up * (Power / maxPower) * 12f;
        //滑空力
        //接地中はPower/10で前進、推進飛行中はPower/5で前進、滑空中は重力加速度*2で前進
        GlidForce = isGround ? TFM.forward * Power / 10 : Power > 0 ? TFM.forward * Power / 5 : TFM.forward * 9.81f * 2f;
        //推進力
        RBD.AddForce(GlidForce + LiftForce, ForceMode.Acceleration);
        //フレーム当たりの移動距離
        float Velo = (OldPos - TFM.position).magnitude / Time.deltaTime;
        if (Velo > 1.0f)
        {
            //一定量以上移動しているなら方向転換可能
            BodyAngle.y += Roll * 30f;
        }
        //機体の姿勢変化を適用
        TFM.localRotation = Quaternion.Lerp(TFM.localRotation, Quaternion.Euler(BodyAngle), 0.025f);
        //OldPosを更新
        OldPos = TFM.position;
        //
        //WheelColliderの角度にタイヤモデルを追随
        int t = 0;
        foreach (WheelCollider Wcol in Wcols)
        {
            isGround = Wcol.isGrounded;
            Transform taiya = Taiyas[t];
            Quaternion ang;
            Vector3 pos;
            Wcol.GetWorldPose(out pos, out ang);

            taiya.position = pos;
            taiya.rotation = ang;
            t++;
        }
    }

    //
    public void CamSet(Transform tfm)
    {
        //カメラからカメラピボットのTransformを受信
        MyCamPivot = tfm;
        foreach (Camera cam in MyCamPivot.GetComponentsInChildren<Camera>())
        {
            //カメラピボット内のメインカメラを検索、MyCamとして受信
            MyCam = cam.transform;
            break;
        }
    }
}

