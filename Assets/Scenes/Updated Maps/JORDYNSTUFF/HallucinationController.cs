
using UnityEngine;
using UnityEngine.Rendering;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;

public class HallucinationController : MonoBehaviour
{
    public Volume hallucinationVolume;

    public bool isHallucinating = false;

    [Range(0f, 1f)]
    public float intensity = 0.5f;

    [Range(0f, 1f)]
    public float animationSpeed = 0.5f;

    private UdpClient oscClient;

    void Start()
    {
        oscClient = new UdpClient();
        oscClient.Connect("127.0.0.1", 9000);

        SendOSC("/hallucination", isHallucinating ? 1f : 0f);
        SendOSC("/intensity", intensity);
        SendOSC("/speed", animationSpeed);
    }

    public void NormalMode()
    {
        isHallucinating = false;
        SendOSC("/hallucination", 0f);
    }

    public void HallucinationMode()
    {
        isHallucinating = true;
        SendOSC("/hallucination", 1f);
    }

    public void SetIntensity(float value)
    {
        intensity = value;
        SendOSC("/intensity", value);
    }

    public void SetSpeed(float value)
    {
        animationSpeed = value;
        SendOSC("/speed", value);
    }

    void Update()
    {
        if (hallucinationVolume != null)
        {
            hallucinationVolume.weight =
                isHallucinating ? intensity : 0f;
        }
    }

    void SendOSC(string address, float value)
    {
        if (oscClient == null) return;

        List<byte> packet = new List<byte>();

        AddOSCString(packet, address);
        AddOSCString(packet, ",f");

        byte[] bytes = System.BitConverter.GetBytes(value);

        if (System.BitConverter.IsLittleEndian)
            System.Array.Reverse(bytes);

        packet.AddRange(bytes);

        oscClient.Send(packet.ToArray(), packet.Count);
    }

    void AddOSCString(List<byte> packet, string value)
    {
        packet.AddRange(Encoding.UTF8.GetBytes(value));
        packet.Add(0);

        while (packet.Count % 4 != 0)
            packet.Add(0);
    }

    void OnDestroy()
    {
        oscClient?.Close();
    }
}
