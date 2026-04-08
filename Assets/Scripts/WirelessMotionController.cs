using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

public class WirelessMotionController : MonoBehaviour
{

    const string hostIP = "192.168.128.1";
    const int port = 80;

    private SocketClient socketClient;
    private Quaternion _quaternion;
    public bool isTriggered;
    public float yaw;

    // ==========================================
    // Camera Zoom 相關變數
    // ==========================================
    [Header("Camera Zoom Settings")]
    public Camera mainCamera;
    public float potValue;
    public float maxPotValue = 1f; // ESP32 通常是 4095，Arduino Uno 通常是 1023
    public float minFOV = 30f;
    public float maxFOV = 90f;


    private void Awake() {
        socketClient = new SocketClient(hostIP, port);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       isTriggered = socketClient.isTriggered;
       _quaternion = new Quaternion(socketClient.x, socketClient.z, socketClient.y, socketClient.w);
    //    yaw = _quaternion.eulerAngles.z;
        float rawYaw = _quaternion.eulerAngles.x; 
        // float rawYaw = socketClient.r;
       
       // ★ 關鍵修正：把 180 度的偏差值扣掉，讓平放時變成 0
        //rawYaw -= 180f;

       // 確保角度永遠落在 -180 到 +180 之間（正規化）
       if (rawYaw > 180f) 
       {
           rawYaw -= 360f;
       }
       else if (rawYaw < -180f)
       {
           rawYaw += 360f;
       }
       
       yaw = -rawYaw;
       potValue = socketClient.x;

       if (mainCamera != null) 
       {
           // 計算電阻值對應的 FOV
           float normalizedPot = Mathf.Clamp(potValue, 0f, 1f);
           float targetFOV = Mathf.Lerp(minFOV, maxFOV, normalizedPot);
           
           // 平滑縮放攝影機視角
           mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * 5f);
       }
    }

    void OnDestroy () {
        socketClient.Close();
    }
}
