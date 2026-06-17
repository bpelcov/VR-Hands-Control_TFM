using UnityEngine;
using UnityEngine.Events;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class ReceiverUdpQuest : MonoBehaviour
{
    private UdpClient udpClient;  // UDP Client
    private Thread receiveThread;  // Listen continously to port
    private const int PORT = 5005;  // Port to listen

    private int current_gesture = 0;  // Rest
    private int last_gesture_sent = -1;

    [System.Serializable]
    // Event that transports an integer
    public class IntEvent : UnityEvent<int> { }

    [Header("Change of gest event")]
    // List of tasks to be performed when gesture changes
    public IntEvent OnGestureChange;

    void Start()
    {
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    // RECEIVE DATA ---------
    private void ReceiveData()
    {
        try
        {
            udpClient = new UdpClient(PORT); // Listen port
            IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0); // Accept messages of any IP

            while (true)
            {
                byte[] data = udpClient.Receive(ref anyIP); // Wait until receiving
                string textRaw = Encoding.UTF8.GetString(data); // Convert byte to text

                // Delete possible spaces, line breaks and invisible characters
                string textClean = textRaw.Trim(); 
                
                // Convert text to int
                if (int.TryParse(textClean, out int numGesto))
                {
                    current_gesture = numGesto;
                }
            }

        }
        catch (Exception e) { Debug.LogError("[UDP Error] " + e.Message); }
    }

    void Update()
    {
        // If there has been a change of gesture
        if (current_gesture != last_gesture_sent)
        {
            last_gesture_sent = current_gesture; // Update last gesture
            
            // Notify to connected script giving the gesture number
            OnGestureChange.Invoke(current_gesture);
            
            Debug.Log($"[UDP Network] Transition to current gest: {current_gesture}");
        }
    }

    // Close independent functioning resources
    void OnDestroy()
    {
        if (receiveThread != null && receiveThread.IsAlive) receiveThread.Abort();
        udpClient?.Close();
    }

}
