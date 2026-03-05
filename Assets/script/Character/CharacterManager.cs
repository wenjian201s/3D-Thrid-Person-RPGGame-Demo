 using System;
 using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering;

namespace  SG
{
 public class CharacterManager : NetworkBehaviour //角色管理 角色管理器是玩家和角色的公共变量
 {
     
     [HideInInspector]  public CharacterController _characterController;  //获取挂载脚本自身的角色控制器
    [HideInInspector] public Animator animator;
     
    [HideInInspector]  public CharacterNetworkManager _characterNetworkManager;
    
    [Header("Flages")]
    public bool isPerfromingAction=false;//是否忙在执行动作
     protected virtual void Awake()
     {
         DontDestroyOnLoad(this);//切换场景不销毁挂载这脚本的对象 
         _characterController = GetComponent<CharacterController>();
         _characterNetworkManager=GetComponent<CharacterNetworkManager>();
         animator = GetComponent<Animator>();
     }

     protected virtual void Update()
     {
         if (IsOwner) //判断是否是拥有者
         {
             _characterNetworkManager.networkPosition.Value=transform.position; //是网络拥有者将玩家位置传递给当前角色 将位置分配给网络位置
             _characterNetworkManager.networkRotation.Value=transform.rotation;
             
         }
         else
         {
             transform.position =  //位置
                 Vector3.SmoothDamp(transform.position, _characterNetworkManager.networkPosition.Value,ref _characterNetworkManager.networkPositionVelocity,
                    _characterNetworkManager.networkPositionSmoothTime );//如果角色是其他控制 获取游戏对象将位置传递给连接端角色
             transform.rotation = //旋转
                 Quaternion.Slerp(transform.rotation, _characterNetworkManager.networkRotation.Value, _characterNetworkManager.networkRotationSmoothTime
              );//如果角色是其他控制 获取游戏对象将旋转传递给连接端角色
             
         }
         
         
     }

     protected virtual void LateUpdate()
     {
         
     }
 }
}

