using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

public class SocketClient
{
    private Socket socketClient;
    private Thread thread;
    private byte[] data = new byte[1024];
    
    // 儲存解析後的變數
    public bool isTriggered;
    public float x, y, z, w;
    // public float y, p, r;
    // public float potValue; // 儲存可變電阻的值

    public SocketClient(string hostIP, int port) {
        thread = new Thread(() => {
            while (true) {
                try {
                    socketClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    socketClient.Connect(new IPEndPoint(IPAddress.Parse(hostIP), port));
                    Debug.Log("Socket 連線成功！");

                    string dataBuffer = ""; // 用來暫存接收到的字串片段

                    while (true) {
                        // 移除原本 < 100 的錯誤限制，改為 == 0
                        if (socketClient.Available == 0) {
                            Thread.Sleep(1);
                            continue;
                        }

                        int length = socketClient.Receive(data);
                        string chunk = Encoding.UTF8.GetString(data, 0, length);
                        dataBuffer += chunk;

                        // 只要有換行符號 (\n)，就切出一行完整的資料
                        int newLineIndex;
                        while ((newLineIndex = dataBuffer.IndexOf('\n')) >= 0) {
                            
                            string completeMessage = dataBuffer.Substring(0, newLineIndex).Trim();
                            dataBuffer = dataBuffer.Substring(newLineIndex + 1);

                            if (!string.IsNullOrEmpty(completeMessage)) {
                                // 以逗號切割字串： 1,-0.06,0.02,-0.12,0.99
                                string[] parsed = completeMessage.Split(',');

                                if (parsed.Length >= 5) {
                                    try {
                                        // 將切割好的字串轉換為對應的數值
                                        isTriggered = (parsed[0] == "1");
                                        x = float.Parse(parsed[1]);
                                        y = float.Parse(parsed[2]);
                                        z = float.Parse(parsed[3]);
                                        w = float.Parse(parsed[4]);
                                    } catch (Exception e) {
                                        Debug.LogWarning("數值解析錯誤: " + e.Message);
                                    }
                                }
                            }
                        }
                    }
                } catch (Exception ex) {
                    if (socketClient != null) {
                        socketClient.Close();
                    }
                    Debug.Log("連線中斷: " + ex.Message);
                    Thread.Sleep(1000); // 失敗後等待 1 秒再重試
                }
            }
        });
        thread.IsBackground = true;
        thread.Start();
    }

    public void Close() {
        if (thread != null && thread.IsAlive) {
            thread.Abort();
        }
        if (socketClient != null) {
            socketClient.Close();
        }
    }
}

// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Net;
// using System.Net.Sockets;
// using System.Threading;
// using System.Threading.Tasks;
// using UnityEngine;

// public class SocketClient
// {
//     private Socket socketClient;
//     private Thread thread;
//     private byte[] data = new byte[1024];
//     public bool isTriggered;
//     public float x, y, z, w;

//     public SocketClient(string hostIP, int port) {
//         thread = new Thread(() => {
//             // while the status is "Disconnect", this loop will keep trying to connect.
//             while (true) {
//                 try {
//                     socketClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
//                     socketClient.Connect(new IPEndPoint(IPAddress.Parse(hostIP), port));
//                     // while the connection
//                     while (true) {
//                         /*********************************************************
//                          * TODO: you need to modify receive function by yourself *
//                          *********************************************************/
//                         if (socketClient.Available < 100) {
//                             Thread.Sleep(1);
//                             continue;
//                         }
//                         int length = socketClient.Receive(data);
//                         string message = Encoding.UTF8.GetString(data, 0, length);
//                         Debug.Log("Recieve message: " + message);
//                         // */
//                     }
//                 } catch (Exception ex) {
//                     if (socketClient != null) {
//                         socketClient.Close();
//                     }
//                     Debug.Log(ex.Message);
//                 }
//             }
//         });
//         thread.IsBackground = true;
//         thread.Start();
//     }

//     public void Close() {
//         thread.Abort();
//         if (socketClient != null) {
//             socketClient.Close();
//         }
//     }
// }
