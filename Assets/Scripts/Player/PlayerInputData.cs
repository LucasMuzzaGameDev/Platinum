using Unity.Netcode;
using UnityEngine;

public struct PlayerInputData : INetworkSerializable
{
    public Vector3 Move;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Move);
    }
}