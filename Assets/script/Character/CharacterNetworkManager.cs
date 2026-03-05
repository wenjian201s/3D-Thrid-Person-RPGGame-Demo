using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace  SG
{
    public class CharacterNetworkManager : NetworkBehaviour// 角色网络管理
    {
        
        [Header("Position")]
        public NetworkVariable<Vector3> networkPosition = new NetworkVariable<Vector3>(Vector3.zero,NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner); //如果该角色是玩家本人可以读写位置 如果不是玩家本人只能读取位置
        public NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>(Quaternion.identity,NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner); //如果该角色是玩家本人可以读写位置 如果不是玩家本人只能读取位置

        public Vector3 networkPositionVelocity;//网络位置速度
        public float networkPositionSmoothTime=0.1f;//网络位置平滑时间
        
        public float networkRotationSmoothTime=0.1f;//网络旋转平滑时间

        [Header("Animation")] public NetworkVariable<float> animationHorizontalValueParamater =
            new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [Header("Animation")] public NetworkVariable<float> animationVireicalValueParamater =
            new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        [Header("Animation")] public NetworkVariable<float> animationMoveamount =
            new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    }

}